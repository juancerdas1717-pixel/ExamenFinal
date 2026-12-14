
using System;
using System.Configuration;
using System.Data;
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
                using (SqlCommand cmd = new SqlCommand(
                    "sp_Usuario_ObtenerPorCorreo", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(
                        "@correo", SqlDbType.VarChar, 255).Value = usuario;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            lblMensaje.Text =
                                "Usuario o contraseña incorrectos.";
                            return;
                        }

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
                            esValida = password == claveGuardada;
                        }

                        if (!esValida)
                        {
                            lblMensaje.Text =
                                "Usuario o contraseña incorrectos.";
                            return;
                        }

                        int idUsuario = Convert.ToInt32(
                            reader["idusuario"]);

                        string nombre =
                            reader["nombre"].ToString();

                        int idRol = Convert.ToInt32(
                            reader["idrol"]);

                        // Si la contraseña era antigua, actualizarla a PBKDF2.
                        if (!claveGuardada.StartsWith("PBKDF2$"))
                        {
                            string nuevoHash =
                                Seguridad.CrearHash(password);

                            reader.Close();

                            using (SqlConnection conexionActualizar =
                                new SqlConnection(cadena))
                            using (SqlCommand comandoActualizar =
                                new SqlCommand(
                                    "sp_Usuario_ActualizarClave",
                                    conexionActualizar))
                            {
                                comandoActualizar.CommandType =
                                    CommandType.StoredProcedure;

                                comandoActualizar.Parameters.Add(
                                    "@idusuario",
                                    SqlDbType.Int).Value = idUsuario;

                                comandoActualizar.Parameters.Add(
                                    "@clave",
                                    SqlDbType.VarChar,
                                    200).Value = nuevoHash;

                                conexionActualizar.Open();
                                comandoActualizar.ExecuteNonQuery();
                            }
                        }

                        Session["Examen_IdUsuario"] = idUsuario;
                        Session["NombreUsuario"] = nombre;
                        Session["Examen_IdRol"] = idRol;

                        Response.Redirect(
                            "~/CapaPresentacion/Inicio.aspx");
                    }
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text =
                    "Error al validar: " + ex.Message;
            }
        }
    }
}
