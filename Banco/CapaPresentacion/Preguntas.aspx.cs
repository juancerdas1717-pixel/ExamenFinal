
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
                int idusuario;

                // Por ahora utilizamos el usuario 9 para las pruebas.
                if (!int.TryParse(Request.QueryString["idusuario"], out idusuario))
                {
                    lblpregunta.Text = "Usuario no válido. Utilice ?idusuario=9";
                    return;
                }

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
                lblpregunta.Text = "Error al iniciar el examen: " + ex.Message;
            }
        }

        private void MostrarPreguntaActual()
        {
            try
            {
                List<Cls_Preguntas> preguntas =
                    Examen_Logica.ObtenerPreguntas();

                int indice = Convert.ToInt32(Session["Examen_Indice"]);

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

                if (respuestas.Count > 4)
                {
                    lblpregunta.Text =
                        "Esta pregunta tiene más de cuatro respuestas. Debemos ampliar la interfaz.";
                    return;
                }

                if (respuestas.Count == 0)
                {
                    lblpregunta.Text += " (Esta pregunta no tiene respuestas registradas).";
                }

                RadioButton[] botones =
                {
                    RadioButton1,
                    RadioButton2,
                    RadioButton3,
                    RadioButton4
                };

                int[] idsOpciones = new int[4];

                for (int i = 0; i < botones.Length; i++)
                {
                    botones[i].Checked = false;
                    botones[i].Visible = false;
                    botones[i].Text = "";

                    if (i < respuestas.Count)
                    {
                        botones[i].Visible = true;
                        botones[i].Text = respuestas[i].Descripcion;
                        idsOpciones[i] = respuestas[i].id;
                    }
                }

                Session["Examen_OpcionesActuales"] = idsOpciones;

                Dictionary<int, int> respuestasGuardadas =
                    (Dictionary<int, int>)Session["Examen_Respuestas"];

                if (respuestasGuardadas.ContainsKey(pregunta.id))
                {
                    int respuestaSeleccionada =
                        respuestasGuardadas[pregunta.id];

                    for (int i = 0; i < idsOpciones.Length; i++)
                    {
                        if (idsOpciones[i] == respuestaSeleccionada)
                        {
                            botones[i].Checked = true;
                            break;
                        }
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
            RadioButton[] botones =
            {
                RadioButton1,
                RadioButton2,
                RadioButton3,
                RadioButton4
            };

            int[] idsOpciones =
                (int[])Session["Examen_OpcionesActuales"];

            int idrespuesta = 0;

            for (int i = 0; i < botones.Length; i++)
            {
                if (botones[i].Checked)
                {
                    idrespuesta = idsOpciones[i];
                    break;
                }
            }

            // Si no seleccionó respuesta, no guardamos nada.
            if (idrespuesta == 0)
                return;

            List<Cls_Preguntas> preguntas =
                Examen_Logica.ObtenerPreguntas();

            int indice = Convert.ToInt32(Session["Examen_Indice"]);

            int idpregunta = preguntas[indice].id;

            int idintento =
                Convert.ToInt32(Session["Examen_IdIntento"]);

            int idusuario =
                Convert.ToInt32(Session["Examen_IdUsuario"]);

            Examen_Logica.GuardarRespuesta(
                idintento,
                idusuario,
                idpregunta,
                idrespuesta
            );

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

                int indice = Convert.ToInt32(Session["Examen_Indice"]);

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
                        Examen_Logica.FinalizarIntento(idintento, idusuario);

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

                int indice = Convert.ToInt32(Session["Examen_Indice"]);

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
