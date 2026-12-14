
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Banco.CapaLogica;

namespace Banco.CapaPresentacion
{
    public partial class Usuario : System.Web.UI.Page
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
                CargarPersonas();
                CargarUsuarios();
            }
        }

        private void CargarRoles()
        {
            ddlRol.Items.Clear();
            ddlRol.Items.Add(new ListItem("Seleccione un rol", ""));

            DataTable datos = Examen_Logica.ObtenerRoles();

            foreach (DataRow fila in datos.Rows)
            {
                ddlRol.Items.Add(new ListItem(
                    fila["descripcion"].ToString(),
                    fila["idrol"].ToString()
                ));
            }
        }

        private void CargarPersonas()
        {
            ddlPersona.Items.Clear();
            ddlPersona.Items.Add(new ListItem("Sin persona", ""));

            DataTable datos = Examen_Logica.ObtenerPersonas();

            foreach (DataRow fila in datos.Rows)
            {
                ddlPersona.Items.Add(new ListItem(
                    fila["nombre"].ToString(),
                    fila["idpersona"].ToString()
                ));
            }
        }

        private void CargarUsuarios()
        {
            gvUsuarios.DataSource = Examen_Logica.ObtenerUsuarios();
            gvUsuarios.DataBind();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string correo = txtCorreo.Text.Trim();
                string clave = txtClave.Text;

                int? idrol = string.IsNullOrEmpty(ddlRol.SelectedValue)
                    ? (int?)null
                    : Convert.ToInt32(ddlRol.SelectedValue);

                int? idpersona = string.IsNullOrEmpty(ddlPersona.SelectedValue)
                    ? (int?)null
                    : Convert.ToInt32(ddlPersona.SelectedValue);

                if (idrol == null)
                    throw new Exception("Debe seleccionar un rol.");

                if (string.IsNullOrEmpty(hfIdUsuario.Value))
                {
                    Examen_Logica.InsertarUsuario(
                        correo, clave, idrol, idpersona);

                    lblMensaje.Text = "Usuario registrado correctamente.";
                }
                else
                {
                    int idusuario = Convert.ToInt32(hfIdUsuario.Value);

                    if (string.IsNullOrWhiteSpace(clave))
                        throw new Exception("Ingrese la contraseña para actualizar el usuario.");

                    Examen_Logica.ActualizarUsuario(
                        idusuario, correo, clave, idrol, idpersona);

                    lblMensaje.Text = "Usuario actualizado correctamente.";
                }

                LimpiarFormulario();
                CargarUsuarios();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        protected void gvUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int indice = Convert.ToInt32(e.CommandArgument);
                int idusuario = Convert.ToInt32(
                    gvUsuarios.DataKeys[indice].Value);

                if (e.CommandName == "EditarUsuario")
                {
                    DataTable usuarios = Examen_Logica.ObtenerUsuarios();

                    foreach (DataRow fila in usuarios.Rows)
                    {
                        if (Convert.ToInt32(fila["idusuario"]) == idusuario)
                        {
                            hfIdUsuario.Value = idusuario.ToString();
                            txtCorreo.Text = fila["correo"].ToString();

                            txtClave.Text = "";

                            ddlRol.SelectedValue =
                                fila["idrol"] == DBNull.Value
                                ? ""
                                : fila["idrol"].ToString();

                            ddlPersona.SelectedValue =
                                fila["idpersona"] == DBNull.Value
                                ? ""
                                : fila["idpersona"].ToString();

                            btnGuardar.Text = "Actualizar";

                            lblMensaje.Text =
                                "Editando usuario seleccionado.";

                            break;
                        }
                    }
                }
                else if (e.CommandName == "EliminarUsuario")
                {
                    Examen_Logica.EliminarUsuario(idusuario);

                    lblMensaje.Text =
                        "Usuario eliminado correctamente.";

                    LimpiarFormulario();
                    CargarUsuarios();
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Text = "";
        }

        private void LimpiarFormulario()
        {
            hfIdUsuario.Value = "";
            txtCorreo.Text = "";
            txtClave.Text = "";
            ddlRol.SelectedIndex = 0;
            ddlPersona.SelectedIndex = 0;
            btnGuardar.Text = "Guardar";
        }
    }
}
