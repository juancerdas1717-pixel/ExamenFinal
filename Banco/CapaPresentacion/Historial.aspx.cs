
using System;
using System.Data;
using Banco.CapaLogica;

namespace Banco.CapaPresentacion
{
    public partial class Historial : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarHistorial();
            }
        }

        private void CargarHistorial()
        {
            try
            {
                // Recuperar el usuario de la sesion
                if (Session["Examen_IdUsuario"] == null)
                {
                    lblMensaje.Text =
                        "No se encontro un usuario activo.";

                    gvHistorial.Visible = false;
                    return;
                }

                int idusuario =
                    Convert.ToInt32(Session["Examen_IdUsuario"]);

                // Consultar el historial mediante la capa logica
                DataTable historial =
                    Examen_Logica.ObtenerHistorial(idusuario);

                // Comprobar si existen examenes registrados
                if (historial == null || historial.Rows.Count == 0)
                {
                    lblMensaje.Text =
                        "Todavia no tienes examenes registrados.";

                    gvHistorial.Visible = false;
                    return;
                }

                // Mostrar los resultados en la tabla
                lblMensaje.Text = "";

                gvHistorial.DataSource = historial;
                gvHistorial.DataBind();
            }
            catch (Exception)
            {
                lblMensaje.Text =
                    "No fue posible cargar el historial de examenes.";

                gvHistorial.Visible = false;
            }
        }

        protected void btnNuevoExamen_Click(object sender, EventArgs e)
        {
            if (Session["Examen_IdUsuario"] != null)
            {
                int idusuario =
                    Convert.ToInt32(Session["Examen_IdUsuario"]);

                Response.Redirect(
                    "Preguntas.aspx?idusuario=" + idusuario);
            }
            else
            {
                lblMensaje.Text =
                    "No se encontro un usuario activo.";
            }
        }
    }
}
