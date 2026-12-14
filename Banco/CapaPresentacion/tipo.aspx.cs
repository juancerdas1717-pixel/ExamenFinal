
using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Banco.CapaLogica;

namespace Banco.CapaPresentacion
{
    public partial class Tipo : System.Web.UI.Page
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
                CargarTipos();
            }
        }

        private void CargarTipos()
        {
            gvTipos.DataSource = Examen_Logica.ObtenerTipos();
            gvTipos.DataBind();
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

                if (ViewState["IdTipoEditar"] == null)
                {
                    Examen_Logica.InsertarTipo(descripcion);
                    lblMensaje.Text = "Tipo registrado correctamente.";
                }
                else
                {
                    int idtipo = Convert.ToInt32(ViewState["IdTipoEditar"]);

                    Examen_Logica.ActualizarTipo(idtipo, descripcion);

                    lblMensaje.Text = "Tipo actualizado correctamente.";
                }

                LimpiarFormulario();
                CargarTipos();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error: " + ex.Message;
            }
        }

        protected void gvTipos_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int indice = Convert.ToInt32(e.CommandArgument);

                int idtipo = Convert.ToInt32(
                    gvTipos.DataKeys[indice].Values["idtipo"]);

                if (e.CommandName == "EditarTipo")
                {
                    txtDescripcion.Text =
                        gvTipos.DataKeys[indice].Values["descripcion"].ToString();

                    ViewState["IdTipoEditar"] = idtipo;

                    lblMensaje.Text = "Editando el tipo seleccionado.";
                    btnGuardar.Text = "Actualizar tipo";
                }
                else if (e.CommandName == "EliminarTipo")
                {
                    Examen_Logica.EliminarTipo(idtipo);

                    lblMensaje.Text = "Tipo eliminado correctamente.";

                    LimpiarFormulario();
                    CargarTipos();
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
            ViewState["IdTipoEditar"] = null;
            btnGuardar.Text = "Guardar tipo";
        }
    }
}
