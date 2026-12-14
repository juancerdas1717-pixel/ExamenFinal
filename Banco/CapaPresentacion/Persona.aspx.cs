
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Banco.CapaLogica;

namespace Banco.CapaPresentacion
{
    public partial class Persona : System.Web.UI.Page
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
                CargarPersonas();
            }
        }

        // Cargar los tipos disponibles
        private void CargarTipos()
        {
            ddlTipo.Items.Clear();
            ddlTipo.Items.Add(new ListItem("Sin tipo", ""));

            DataTable datos = Examen_Logica.ObtenerTipos();

            foreach (DataRow fila in datos.Rows)
            {
                ddlTipo.Items.Add(new ListItem(
                    fila["descripcion"].ToString(),
                    fila["idtipo"].ToString()
                ));
            }
        }

        // Cargar las personas registradas
        private void CargarPersonas()
        {
            gvPersonas.DataSource = Examen_Logica.ObtenerPersonas();
            gvPersonas.DataBind();
        }

        // Guardar o actualizar una persona
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text.Trim();
                string tipoEmpleado = txtTipoEmpleado.Text.Trim();

                int? idtipo = null;

                if (!string.IsNullOrEmpty(ddlTipo.SelectedValue))
                {
                    idtipo = Convert.ToInt32(ddlTipo.SelectedValue);
                }

                if (string.IsNullOrEmpty(hfIdPersona.Value))
                {
                    Examen_Logica.InsertarPersona(
                        nombre,
                        tipoEmpleado,
                        idtipo
                    );

                    lblMensaje.Text = "Persona registrada correctamente.";
                }
                else
                {
                    int idpersona = Convert.ToInt32(hfIdPersona.Value);

                    Examen_Logica.ActualizarPersona(
                        idpersona,
                        nombre,
                        tipoEmpleado,
                        idtipo
                    );

                    lblMensaje.Text = "Persona actualizada correctamente.";
                }

                LimpiarFormulario();
                CargarPersonas();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        // Seleccionar una persona para editar o eliminar
        protected void gvPersonas_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            try
            {
                int indice = Convert.ToInt32(e.CommandArgument);
                int idpersona = Convert.ToInt32(
                    gvPersonas.DataKeys[indice].Value
                );

                if (e.CommandName == "EditarPersona")
                {
                    DataTable personas = Examen_Logica.ObtenerPersonas();

                    foreach (DataRow fila in personas.Rows)
                    {
                        if (Convert.ToInt32(fila["idpersona"]) == idpersona)
                        {
                            hfIdPersona.Value = idpersona.ToString();
                            txtNombre.Text = fila["nombre"].ToString();
                            txtTipoEmpleado.Text = fila["tipoEmpleado"] == DBNull.Value
                                ? "" : fila["tipoEmpleado"].ToString();

                            ddlTipo.SelectedValue = fila["idtipo"] == DBNull.Value
                                ? "" : fila["idtipo"].ToString();

                            btnGuardar.Text = "Actualizar";
                            lblMensaje.Text = "Editando persona seleccionada.";
                            break;
                        }
                    }
                }
                else if (e.CommandName == "EliminarPersona")
                {
                    Examen_Logica.EliminarPersona(idpersona);

                    lblMensaje.Text = "Persona eliminada correctamente.";

                    LimpiarFormulario();
                    CargarPersonas();
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        // Limpiar los campos
        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            lblMensaje.Text = "";
        }

        private void LimpiarFormulario()
        {
            hfIdPersona.Value = "";
            txtNombre.Text = "";
            txtTipoEmpleado.Text = "";
            ddlTipo.SelectedIndex = 0;
            btnGuardar.Text = "Guardar";
        }
    }
}
