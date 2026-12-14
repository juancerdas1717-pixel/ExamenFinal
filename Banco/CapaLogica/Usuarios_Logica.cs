
using Banco.CapaDatos;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Banco.CapaLogica
{
    public class Usuarios_Logica
    {
        public static DataTable ObtenerUsuario(string correo, string clave)

        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conexion = new SqlConnection(connectionString))
            {
                string consulta = @"
                    SELECT
                        u.idusuario,
                        u.correo,
                        p.nombre,
                        u.idrol,
                        r.descripcion AS rol
                    FROM usuario u
                    INNER JOIN persona p
                        ON u.idpersona = p.idpersona
                    LEFT JOIN roles r
                        ON u.idrol = r.idrol
                    WHERE u.correo = @correo
                    AND u.clave = @clave";

                using (SqlCommand comando = new SqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@correo", correo);
                    comando.Parameters.AddWithValue("@clave", clave);

                    using (SqlDataAdapter adaptador =
                        new SqlDataAdapter(comando))
                    {
                        DataTable resultado = new DataTable();
                        adaptador.Fill(resultado);

                        return resultado;
                    }
                }
            }
        }

public static int validausuario(string correo, string clave)
        {
            DataTable usuario = ObtenerUsuario(correo, clave);

            if (usuario.Rows.Count > 0)
            {
                cls_usuarios.SetNombre(usuario.Rows[0]["nombre"].ToString());
                return 1;
            }

            return 0;
        }

    }
}
        
    

