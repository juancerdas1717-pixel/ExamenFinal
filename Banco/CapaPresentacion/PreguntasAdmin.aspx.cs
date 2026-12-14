
using System;
using System.Data;
using Banco.CapaLogica;

namespace Banco.CapaPresentacion
{
    public partial class PreguntasAdmin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Verificar que exista una sesión iniciada
            if (Session["Examen_IdUsuario"] == null)
            {
                Response.Redirect("~/CapaPresentacion/login.aspx");
                return;
            }

            // Verificar que el usuario sea administrador
            if (Session["Examen_IdRol"] == null ||
                Convert.ToInt32(Session["Examen_IdRol"]) != 1)
            {
                Response.Redirect("~/CapaPresentacion/Inicio.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarPreguntas();
                gvRespuestas.DataSource = null;
                gvRespuestas.DataBind();
            }
        }

        // Cargar todas las preguntas
        private void CargarPreguntas()
        {
            gvPreguntas.DataSource = Examen_Logica.ObtenerTodasLasPreguntas();
            gvPreguntas.DataBind();
        }

        // Cargar las respuestas de una pregunta
        private void CargarRespuestas(int idpregunta)
        {
            gvRespuestas.DataSource =
                Examen_Logica.ObtenerRespuestasPorPregunta(idpregunta);

            gvRespuestas.DataBind();
        }

        // Seleccionar una pregunta para administrar sus respuestas
        protected void gvPreguntas_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idpregunta = Convert.ToInt32(
                gvPreguntas.SelectedDataKey.Value
            );

            ViewState["IdPreguntaSeleccionada"] = idpregunta;

            string descripcion = gvPreguntas.SelectedRow.Cells[1].Text;

            lblPreguntaSeleccionada.Text = "Pregunta seleccionada: " + descripcion;

            CargarRespuestas(idpregunta);

            LimpiarFormularioRespuesta();
        }

        // Limpiar el formulario de respuestas
        private void LimpiarFormularioRespuesta()
        {
            txtRespuesta.Text = "";
            chkCorrecta.Checked = false;

            ViewState["IdRespuestaEditar"] = null;
        }

        protected void btnGuardarPregunta_Click(object sender, EventArgs e)
        {
            try
            {
                string descripcion = txtPregunta.Text.Trim();

                if (string.IsNullOrWhiteSpace(descripcion))
                {
                    lblMensajePregunta.Text = "Ingrese una descripción.";
                    return;
                }

                if (ViewState["IdPreguntaEditar"] == null)
                {
                    Examen_Logica.InsertarPregunta(descripcion);
                    lblMensajePregunta.Text = "Pregunta registrada correctamente.";
                }
                else
                {
                    int id = Convert.ToInt32(ViewState["IdPreguntaEditar"]);

                    Examen_Logica.ActualizarPregunta(id, descripcion);

                    lblMensajePregunta.Text = "Pregunta actualizada correctamente.";
                }

                LimpiarFormularioPregunta();
                CargarPreguntas();

                if (ViewState["IdPreguntaSeleccionada"] != null)
                {
                    int idSeleccionado =
                        Convert.ToInt32(ViewState["IdPreguntaSeleccionada"]);

                    CargarRespuestas(idSeleccionado);
                }
            }
            catch (Exception ex)
            {
                lblMensajePregunta.Text = ex.Message;
            }
        }

        private void LimpiarFormularioPregunta()
        {
            txtPregunta.Text = "";
            ViewState["IdPreguntaEditar"] = null;
        }

        protected void btnCancelarPregunta_Click(object sender, EventArgs e)
        {
            LimpiarFormularioPregunta();
            lblMensajePregunta.Text = "";
        }



        protected void gvPreguntas_RowCommand(object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName != "EditarPregunta" &&
                e.CommandName != "EliminarPregunta")
                return;

            int indice = Convert.ToInt32(e.CommandArgument);

            if (indice < 0 || indice >= gvPreguntas.Rows.Count)
                return;

            int idpregunta = Convert.ToInt32(
                gvPreguntas.DataKeys[indice].Value
            );

            if (e.CommandName == "EditarPregunta")
            {
                DataTable tabla = Examen_Logica.ObtenerTodasLasPreguntas();

                foreach (DataRow registro in tabla.Rows)
                {
                    if (Convert.ToInt32(registro["idpregunta"]) == idpregunta)
                    {
                        txtPregunta.Text = registro["descripcion"].ToString();
                        ViewState["IdPreguntaEditar"] = idpregunta;
                        lblMensajePregunta.Text = "Editando pregunta.";
                        break;
                    }
                }
            }
            else if (e.CommandName == "EliminarPregunta")
            {
                try
                {
                    Examen_Logica.EliminarPregunta(idpregunta);

                    if (ViewState["IdPreguntaSeleccionada"] != null &&
                        Convert.ToInt32(ViewState["IdPreguntaSeleccionada"]) == idpregunta)
                    {
                        ViewState["IdPreguntaSeleccionada"] = null;
                        gvRespuestas.DataSource = null;
                        gvRespuestas.DataBind();
                        lblPreguntaSeleccionada.Text = "Seleccione una pregunta.";
                    }

                    LimpiarFormularioPregunta();
                    CargarPreguntas();

                    lblMensajePregunta.Text = "Pregunta eliminada correctamente.";
                }
                catch (Exception ex)
                {
                    lblMensajePregunta.Text = ex.Message;
                }
            }
        }


        protected void btnGuardarRespuesta_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["IdPreguntaSeleccionada"] == null)
                {
                    lblMensajeRespuesta.Text = "Primero seleccione una pregunta.";
                    return;
                }

                string descripcion = txtRespuesta.Text.Trim();

                if (string.IsNullOrWhiteSpace(descripcion))
                {
                    lblMensajeRespuesta.Text = "Ingrese una descripción para la respuesta.";
                    return;
                }

                int idpregunta = Convert.ToInt32(
                    ViewState["IdPreguntaSeleccionada"]
                );

                if (ViewState["IdRespuestaEditar"] == null)
                {
                    Examen_Logica.InsertarRespuesta(
                        descripcion, idpregunta, chkCorrecta.Checked
                    );

                    lblMensajeRespuesta.Text = "Respuesta registrada correctamente.";
                }
                else
                {
                    int idrespuesta = Convert.ToInt32(
                        ViewState["IdRespuestaEditar"]
                    );

                    Examen_Logica.ActualizarRespuesta(
                        idrespuesta, descripcion, chkCorrecta.Checked
                    );

                    lblMensajeRespuesta.Text = "Respuesta actualizada correctamente.";
                }

                LimpiarFormularioRespuesta();
                CargarRespuestas(idpregunta);
            }
            catch (Exception ex)
            {
                lblMensajeRespuesta.Text = ex.Message;
            }
        }

        protected void btnCancelarRespuesta_Click(object sender, EventArgs e)
        {
            LimpiarFormularioRespuesta();
            lblMensajeRespuesta.Text = "";
        }

        protected void gvRespuestas_RowCommand(object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int indice = Convert.ToInt32(e.CommandArgument);

            if (indice < 0 || indice >= gvRespuestas.Rows.Count)
                return;

            int idrespuesta = Convert.ToInt32(
                gvRespuestas.DataKeys[indice].Value
            );

            int idpregunta = Convert.ToInt32(
                ViewState["IdPreguntaSeleccionada"]
            );

            if (e.CommandName == "EditarRespuesta")
            {
                DataTable tabla =
                    Examen_Logica.ObtenerRespuestasPorPregunta(idpregunta);

                foreach (DataRow fila in tabla.Rows)
                {
                    if (Convert.ToInt32(fila["idrespuesta"]) == idrespuesta)
                    {
                        txtRespuesta.Text = fila["descripcion"].ToString();

                        chkCorrecta.Checked =
                            fila["correta"] != DBNull.Value &&
                            Convert.ToBoolean(fila["correta"]);

                        ViewState["IdRespuestaEditar"] = idrespuesta;

                        lblMensajeRespuesta.Text = "Editando respuesta.";
                        break;
                    }
                }
            }
            else if (e.CommandName == "EliminarRespuesta")
            {
                try
                {
                    Examen_Logica.EliminarRespuesta(idrespuesta);

                    LimpiarFormularioRespuesta();
                    CargarRespuestas(idpregunta);

                    lblMensajeRespuesta.Text =
                        "Respuesta eliminada correctamente.";
                }
                catch (Exception ex)
                {
                    lblMensajeRespuesta.Text = ex.Message;
                }
            }
        }
    }
    }
