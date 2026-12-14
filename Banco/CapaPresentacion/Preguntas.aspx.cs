

using Banco.CapaDatos;
using Banco.CapaLogica;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;

namespace Banco.CapaPresentacion
{
    public partial class Preguntas : System.Web.UI.Page
    {
        // Se ejecuta antes de cargar los datos enviados por el navegador.
        // Es importante para recuperar correctamente la opcion seleccionada.
        protected void Page_Init(object sender, EventArgs e)
        {
            if (IsPostBack &&
                Session["Examen_IdIntento"] != null &&
                Session["Examen_Indice"] != null)
            {
                PrepararOpcionesPostback();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                IniciarExamen();
            }
        }

        private void IniciarExamen()
        {
            try
            {
                if (Session["Examen_IdUsuario"] == null)
                {
                    Response.Redirect("~/CapaPresentacion/login.aspx");
                    return;
                }

                int idusuario = Convert.ToInt32(Session["Examen_IdUsuario"]);

                DataTable intento = Examen_Logica.IniciarIntento(idusuario);

                if (intento.Rows.Count == 0)
                {
                    lblpregunta.Text = "No fue posible iniciar el examen.";
                    return;
                }

                Session["Examen_IdUsuario"] = idusuario;

                Session["Examen_IdIntento"] =
                    Convert.ToInt32(intento.Rows[0]["idintento"]);

                Session["Examen_Indice"] = 0;

                Session["Examen_Respuestas"] =
                    new Dictionary<int, int>();

                MostrarPreguntaActual();
            }
            catch (Exception ex)
            {
                lblpregunta.Text =
                    "Error al iniciar el examen: " + ex.Message;
            }
        }

        // Carga las opciones antes de que WebForms procese
        // la respuesta seleccionada en una solicitud posterior.
        private void PrepararOpcionesPostback()
        {
            try
            {
                List<Cls_Preguntas> preguntas =
                    Examen_Logica.ObtenerPreguntas();

                int indice =
                    Convert.ToInt32(Session["Examen_Indice"]);

                if (indice < 0 || indice >= preguntas.Count)
                    return;

                int idpregunta = preguntas[indice].id;

                List<Cls_Respuetas> respuestas =
                    Examen_Logica.ObtenerRespuestas(idpregunta);

                rblRespuestas.Items.Clear();

                foreach (Cls_Respuetas respuesta in respuestas)
                {
                    rblRespuestas.Items.Add(
                        new ListItem(
                            respuesta.Descripcion,
                            respuesta.id.ToString()
                        )
                    );
                }
            }
            catch (Exception ex)
            {
                lblpregunta.Text =
                    "Error al preparar las respuestas: " + ex.Message;
            }
        }

        private void MostrarPreguntaActual()
        {
            try
            {
                List<Cls_Preguntas> preguntas =
                    Examen_Logica.ObtenerPreguntas();

                int indice =
                    Convert.ToInt32(Session["Examen_Indice"]);

                if (preguntas.Count == 0)
                {
                    lblpregunta.Text = "No hay preguntas registradas.";
                    return;
                }

                if (indice < 0 || indice >= preguntas.Count)
                    return;

                Cls_Preguntas pregunta = preguntas[indice];

                lblpregunta.Text = pregunta.Descripcion;

                List<Cls_Respuetas> respuestas =
                    Examen_Logica.ObtenerRespuestas(pregunta.id);

                // Limpiar las opciones de la pregunta anterior.
                rblRespuestas.Items.Clear();

                // Cargar todas las respuestas disponibles.
                foreach (Cls_Respuetas respuesta in respuestas)
                {
                    rblRespuestas.Items.Add(
                        new ListItem(
                            respuesta.Descripcion,
                            respuesta.id.ToString()
                        )
                    );
                }

                if (respuestas.Count == 0)
                {
                    lblpregunta.Text +=
                        " (Esta pregunta no tiene respuestas registradas).";
                }

                // Recuperar la respuesta que el usuario habia seleccionado.
                Dictionary<int, int> respuestasGuardadas =
                    (Dictionary<int, int>)Session["Examen_Respuestas"];

                if (respuestasGuardadas.ContainsKey(pregunta.id))
                {
                    string idrespuesta =
                        respuestasGuardadas[pregunta.id].ToString();

                    ListItem opcion =
                        rblRespuestas.Items.FindByValue(idrespuesta);

                    if (opcion != null)
                    {
                        opcion.Selected = true;
                    }
                }

                btnAnterior.Enabled = indice > 0;

                if (indice == preguntas.Count - 1)
                    btnsiguiente.Text = "Finalizar Examen";
                else
                    btnsiguiente.Text = "Siguiente";
            }
            catch (Exception ex)
            {
                lblpregunta.Text =
                    "Error al mostrar la pregunta: " + ex.Message;
            }
        }

        private void GuardarRespuestaActual()
        {
            // Obtener la opcion seleccionada.
            if (string.IsNullOrEmpty(rblRespuestas.SelectedValue))
                return;

            int idrespuesta =
                Convert.ToInt32(rblRespuestas.SelectedValue);

            List<Cls_Preguntas> preguntas =
                Examen_Logica.ObtenerPreguntas();

            int indice =
                Convert.ToInt32(Session["Examen_Indice"]);

            int idpregunta = preguntas[indice].id;

            int idintento =
                Convert.ToInt32(Session["Examen_IdIntento"]);

            int idusuario =
                Convert.ToInt32(Session["Examen_IdUsuario"]);

            // Guardar la respuesta mediante la capa logica.
            Examen_Logica.GuardarRespuesta(
                idintento,
                idusuario,
                idpregunta,
                idrespuesta
            );

            // Actualizar las respuestas guardadas en la sesion.
            Dictionary<int, int> respuestasGuardadas =
                (Dictionary<int, int>)Session["Examen_Respuestas"];

            respuestasGuardadas[idpregunta] = idrespuesta;
        }

        protected void btnsiguiente_Click(object sender, EventArgs e)
        {
            try
            {
                GuardarRespuestaActual();

                List<Cls_Preguntas> preguntas =
                    Examen_Logica.ObtenerPreguntas();

                int indice =
                    Convert.ToInt32(Session["Examen_Indice"]);

                if (indice < preguntas.Count - 1)
                {
                    Session["Examen_Indice"] = indice + 1;

                    MostrarPreguntaActual();
                }
                else
                {
                    int idintento =
                        Convert.ToInt32(Session["Examen_IdIntento"]);

                    int idusuario =
                        Convert.ToInt32(Session["Examen_IdUsuario"]);

                    DataTable resultado =
                        Examen_Logica.FinalizarIntento(
                            idintento,
                            idusuario
                        );

                    Session["Examen_Resultado"] = resultado;

                    Response.Redirect("Notafinal.aspx", false);

                    Context.ApplicationInstance.CompleteRequest();
                }
            }
            catch (Exception ex)
            {
                lblpregunta.Text =
                    "Error al avanzar: " + ex.Message;
            }
        }

        protected void btnAnterior_Click(object sender, EventArgs e)
        {
            try
            {
                GuardarRespuestaActual();

                int indice =
                    Convert.ToInt32(Session["Examen_Indice"]);

                if (indice > 0)
                {
                    Session["Examen_Indice"] = indice - 1;

                    MostrarPreguntaActual();
                }
            }
            catch (Exception ex)
            {
                lblpregunta.Text =
                    "Error al regresar: " + ex.Message;
            }
        }
    }
}
