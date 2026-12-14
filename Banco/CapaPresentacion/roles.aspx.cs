
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Banco.CapaLogica;

namespace Banco.CapaPresentacion
{
    public partial class Roles : System.Web.UI.Page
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
                CargarRoles();
            }
        }

        private void CargarRoles()
        {
            gvRoles.DataSource = Examen_Logica.ObtenerRoles();
            gvRoles.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string descripcion = txtDescripcion.Text.Trim();

                if (string.IsNullOrWhiteSpace(descripcion))
                {
                    lblMensaje.Text = "Debe ingresar una descripción.";
                    return;
                }

                if (ViewState["IdRolEditar"] == null)
                {
                    Examen_Logica.InsertarRol(descripcion);
                    lblMensaje.Text = "Rol registrado correctamente.";
                }
                else
                {
                    int idrol = Convert.ToInt32(ViewState["IdRolEditar"]);

                    Examen_Logica.ActualizarRol(idrol, descripcion);

                    lblMensaje.Text = "Rol actualizado correctamente.";
                }

                LimpiarFormulario();
                CargarRoles();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
            }
        }

        protected void gvRoles_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int indice = Convert.ToInt32(e.CommandArgument);

                int idrol = Convert.ToInt32(
                    gvRoles.DataKeys[indice].Values["idrol"]);

                if (e.CommandName == "EditarRol")
                {
                    txtDescripcion.Text =
                        gvRoles.DataKeys[indice].Values["descripcion"].ToString();

                    ViewState["IdRolEditar"] = idrol;

                    lblMensaje.Text = "Editando el rol seleccionado.";
                    btnGuardar.Text = "Actualizar rol";
                }
                else if (e.CommandName == "EliminarRol")
                {
                    Examen_Logica.EliminarRol(idrol);

                    lblMensaje.Text = "Rol eliminado correctamente.";

                    LimpiarFormulario();
                    CargarRoles();
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "No se pudo completar la operación: " + ex.Message;
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Text = "";
        }

        private void LimpiarFormulario()
        {
            txtDescripcion.Text = "";
            ViewState["IdRolEditar"] = null;
            btnGuardar.Text = "Guardar rol";
        }
    }
}
