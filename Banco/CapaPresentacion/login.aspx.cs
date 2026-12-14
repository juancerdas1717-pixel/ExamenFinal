

using System;
using System.Configuration;
using System.Data.SqlClient;
using Banco.CapaLogica;

namespace Banco.CapaPresentacion
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(usuario) ||
                string.IsNullOrEmpty(password))
            {
                lblMensaje.Text = "Escribe tu usuario y contraseña.";
                return;
            }

            string cadena = ConfigurationManager
                .ConnectionStrings["conexion"].ConnectionString;

            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    string sql = @"
                        SELECT
                            u.idusuario,
                            u.correo,
                            u.clave,
                            p.nombre,
                            u.idrol
                        FROM usuario u
                        INNER JOIN persona p
                            ON u.idpersona = p.idpersona
                        WHERE u.correo = @correo";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@correo", usuario);

                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string claveGuardada =
                                    reader["clave"].ToString();

                                bool esValida;

                                if (claveGuardada.StartsWith("PBKDF2$"))
                                {
                                    esValida = Seguridad.VerificarPassword(
                                        password, claveGuardada);
                                }
                                else
                                {
                                    esValida =
                                        password == claveGuardada;
                                }

                                if (esValida)
                                {
                                    Session["Examen_IdUsuario"] =
                                        Convert.ToInt32(reader["idusuario"]);

                                    Session["NombreUsuario"] =
                                        reader["nombre"].ToString();

                                    Session["Examen_IdRol"] =
                                        Convert.ToInt32(reader["idrol"]);

                                    Response.Redirect(
                                        "~/CapaPresentacion/Inicio.aspx");
                                }
                                else
                                {
                                    lblMensaje.Text =
                                        "Usuario o contraseña incorrectos.";
                                }
                            }
                            else
                            {
                                lblMensaje.Text =
                                    "Usuario o contraseña incorrectos.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error al validar: " + ex.Message;
            }
        }
    }
}
