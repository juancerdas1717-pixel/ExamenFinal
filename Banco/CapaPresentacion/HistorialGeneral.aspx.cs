


using System;
using System.Data;
using Banco.CapaLogica;

namespace Banco.CapaPresentacion
{
    public partial class HistorialGeneral : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Examen_IdUsuario"] == null)
            {
                Response.Redirect("~/CapaPresentacion/login.aspx");
                return;
            }

            if (Session["Examen_IdRol"] == null ||
                Convert.ToInt32(Session["Examen_IdRol"]) != 1)
            {
                Response.Redirect("~/CapaPresentacion/Inicio.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CargarHistorial();
            }
        }

        private void CargarHistorial()
        {
            try
            {
                DataTable historial =
                    Examen_Logica.ObtenerHistorialTodos();

                if (historial == null || historial.Rows.Count == 0)
                {
                    lblMensaje.Text = "No hay intentos registrados.";
                    gvHistorialGeneral.Visible = false;
                    return;
                }

                lblMensaje.Text = "";
                gvHistorialGeneral.Visible = true;
                gvHistorialGeneral.DataSource = historial;
                gvHistorialGeneral.DataBind();
            }
            catch (Exception)
            {
                lblMensaje.Text =
                    "No fue posible cargar el historial general.";

                gvHistorialGeneral.Visible = false;
            }
        }
    }
}

