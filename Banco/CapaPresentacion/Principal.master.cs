
using System;

namespace Banco.CapaPresentacion
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Examen_IdUsuario"] == null)
            {
                Response.Redirect("~/CapaPresentacion/login.aspx");
                return;
            }

            int idrol = Convert.ToInt32(Session["Examen_IdRol"]);

            // El historial general solo está disponible para administradores.
            lnkHistorialGeneral.Visible = (idrol == 1);
            lnkRoles.Visible = (idrol == 1);
            lnkTipo.Visible = (idrol == 1);
            lnkPersona.Visible = (idrol == 1);
            lnkUsuario.Visible = (idrol == 1);
            lnkPreguntasAdmin.Visible = (idrol == 1);
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("~/CapaPresentacion/login.aspx");
        }
    }
}
