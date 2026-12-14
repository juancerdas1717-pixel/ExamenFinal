

using System;

namespace Banco.CapaPresentacion
{
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Examen_IdUsuario"] == null)
            {
                Response.Redirect("~/CapaPresentacion/login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblnombre.Text = "Bienvenido, " +
                    Convert.ToString(Session["NombreUsuario"]);
            }
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("~/CapaPresentacion/login.aspx");
        }
    }
}
