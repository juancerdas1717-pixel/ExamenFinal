
using Banco.CapaLogica;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Banco.CapaDatos
{
    public class Examen_Datos
    {
        // Obtener la conexion configurada en Web.config
        private SqlConnection ObtenerConexion()
        {
            string cadena = ConfigurationManager
                .ConnectionStrings["conexion"].ConnectionString;

            return new SqlConnection(cadena);
        }

        // 1. Obtener todas las preguntas
        public List<Cls_Preguntas> ObtenerPreguntas()
        {
            List<Cls_Preguntas> lista = new List<Cls_Preguntas>();

            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Preguntas_ListarActivas", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                conexion.Open();

                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Cls_Preguntas pregunta = new Cls_Preguntas();

                        pregunta.id = Convert.ToInt32(
                            reader["idpregunta"]);

                        pregunta.Descripcion = reader["descripcion"].ToString();

                        lista.Add(pregunta);
                    }
                }
            }

            return lista;
        }

        // 2. Obtener las respuestas de una pregunta
        public List<Cls_Respuetas> ObtenerRespuestas(int idpregunta)
        {
            List<Cls_Respuetas> lista = new List<Cls_Respuetas>();

            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Respuestas_PorPregunta", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idpregunta", SqlDbType.Int)
                    .Value = idpregunta;

                conexion.Open();

                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Cls_Respuetas respuesta = new Cls_Respuetas();

                        respuesta.id = Convert.ToInt32(
                            reader["idrespuesta"]);

                        respuesta.Descripcion =
                            reader["descripcion"].ToString();

                        respuesta.codigopregunta = idpregunta;

                        lista.Add(respuesta);
                    }
                }
            }

            return lista;
        }

        // 3. Iniciar un nuevo intento de examen
        public DataTable IniciarIntento(int idusuario)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Intento_Iniciar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idusuario", SqlDbType.Int)
                    .Value = idusuario;

                using (SqlDataAdapter adaptador =
                    new SqlDataAdapter(comando))
                {
                    DataTable resultado = new DataTable();

                    adaptador.Fill(resultado);

                    return resultado;
                }
            }
        }

        // 4. Guardar o actualizar la respuesta seleccionada
        public void GuardarRespuesta(
            int idintento,
            int idusuario,
            int idpregunta,
            int idrespuesta)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Intento_GuardarRespuesta", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idintento", SqlDbType.Int)
                    .Value = idintento;

                comando.Parameters.Add("@idusuario", SqlDbType.Int)
                    .Value = idusuario;

                comando.Parameters.Add("@idpregunta", SqlDbType.Int)
                    .Value = idpregunta;

                comando.Parameters.Add("@idrespuesta", SqlDbType.Int)
                    .Value = idrespuesta;

                conexion.Open();

                comando.ExecuteNonQuery();
            }
        }

        // 5. Finalizar el examen y obtener la calificacion
        public DataTable FinalizarIntento(
            int idintento,
            int idusuario)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Intento_Finalizar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idintento", SqlDbType.Int)
                    .Value = idintento;

                comando.Parameters.Add("@idusuario", SqlDbType.Int)
                    .Value = idusuario;

                using (SqlDataAdapter adaptador =
                    new SqlDataAdapter(comando))
                {
                    DataTable resultado = new DataTable();

                    adaptador.Fill(resultado);

                    return resultado;
                }
            }
        }

        // 6. Consultar el historial de un usuario
        public DataTable ObtenerHistorial(int idusuario)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Intento_HistorialUsuario", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idusuario", SqlDbType.Int)
                    .Value = idusuario;

                using (SqlDataAdapter adaptador =
                    new SqlDataAdapter(comando))
                {
                    DataTable resultado = new DataTable();

                    adaptador.Fill(resultado);

                    return resultado;
                }
            }
        }

        // 7. Obtener el resultado detallado de un examen
        public DataTable ObtenerResultado(
            int idintento,
            int idusuario)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Intento_ObtenerResultado", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idintento", SqlDbType.Int)
                    .Value = idintento;

                comando.Parameters.Add("@idusuario", SqlDbType.Int)
                    .Value = idusuario;

                using (SqlDataAdapter adaptador =
                    new SqlDataAdapter(comando))
                {
                    DataTable resultado = new DataTable();

                    adaptador.Fill(resultado);

                    return resultado;
                }
            }
        }

        // 8. Consultar el historial general
        public DataTable ObtenerHistorialTodos()
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Intento_HistorialTodos", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter adaptador =
                    new SqlDataAdapter(comando))
                {
                    DataTable resultado = new DataTable();

                    adaptador.Fill(resultado);

                    return resultado;
                }
            }
        }


        // 9. Obtener todos los roles
        public DataTable ObtenerRoles()
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Roles_Listar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter adaptador =
                    new SqlDataAdapter(comando))
                {
                    DataTable resultado = new DataTable();
                    adaptador.Fill(resultado);
                    return resultado;
                }
            }
        }

        // 10. Insertar un nuevo rol
        public void InsertarRol(string descripcion)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Roles_Insertar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@descripcion", SqlDbType.VarChar, 100)
                    .Value = descripcion;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        // 11. Actualizar un rol
        public void ActualizarRol(int idrol, string descripcion)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Roles_Actualizar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idrol", SqlDbType.Int)
                    .Value = idrol;

                comando.Parameters.Add("@descripcion", SqlDbType.VarChar, 100)
                    .Value = descripcion;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        // 12. Eliminar un rol
        public void EliminarRol(int idrol)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Roles_Eliminar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idrol", SqlDbType.Int)
                    .Value = idrol;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }


        // 13. Obtener todos los tipos
        public DataTable ObtenerTipos()
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Tipo_Listar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter adaptador =
                    new SqlDataAdapter(comando))
                {
                    DataTable resultado = new DataTable();
                    adaptador.Fill(resultado);
                    return resultado;
                }
            }
        }

        // 14. Insertar un tipo
        public void InsertarTipo(string descripcion)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Tipo_Insertar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@descripcion", SqlDbType.VarChar, 100)
                    .Value = descripcion;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        // 15. Actualizar un tipo
        public void ActualizarTipo(int idtipo, string descripcion)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Tipo_Actualizar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idtipo", SqlDbType.Int)
                    .Value = idtipo;

                comando.Parameters.Add("@descripcion", SqlDbType.VarChar, 100)
                    .Value = descripcion;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        // 16. Eliminar un tipo
        public void EliminarTipo(int idtipo)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Tipo_Eliminar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idtipo", SqlDbType.Int)
                    .Value = idtipo;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }
        // 17. Obtener todas las personas
        public DataTable ObtenerPersonas()
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Persona_Listar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                using (SqlDataAdapter adaptador = new SqlDataAdapter(comando))
                {
                    DataTable resultado = new DataTable();
                    adaptador.Fill(resultado);
                    return resultado;
                }
            }
        }

        // 18. Insertar una persona
        public void InsertarPersona(
            string nombre,
            string tipoEmpleado,
            int? idtipo)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Persona_Insertar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@nombre", SqlDbType.VarChar, 100)
                    .Value = nombre;

                comando.Parameters.Add("@tipoEmpleado", SqlDbType.NVarChar, 20)
                    .Value = string.IsNullOrWhiteSpace(tipoEmpleado)
                    ? (object)DBNull.Value : tipoEmpleado;

                comando.Parameters.Add("@idtipo", SqlDbType.Int)
                    .Value = idtipo.HasValue
                    ? (object)idtipo.Value : DBNull.Value;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        // 19. Actualizar una persona
        public void ActualizarPersona(
            int idpersona,
            string nombre,
            string tipoEmpleado,
            int? idtipo)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Persona_Actualizar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idpersona", SqlDbType.Int)
                    .Value = idpersona;

                comando.Parameters.Add("@nombre", SqlDbType.VarChar, 100)
                    .Value = nombre;

                comando.Parameters.Add("@tipoEmpleado", SqlDbType.NVarChar, 20)
                    .Value = string.IsNullOrWhiteSpace(tipoEmpleado)
                    ? (object)DBNull.Value : tipoEmpleado;

                comando.Parameters.Add("@idtipo", SqlDbType.Int)
                    .Value = idtipo.HasValue
                    ? (object)idtipo.Value : DBNull.Value;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        // 20. Eliminar una persona
        public void EliminarPersona(int idpersona)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Persona_Eliminar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idpersona", SqlDbType.Int)
                    .Value = idpersona;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }


        public static DataTable ObtenerUsuarios()
        {
            using (SqlConnection conexion = new Examen_Datos().ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand("sp_Usuario_Listar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;

                    DataTable tabla = new DataTable();
                    SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                    adaptador.Fill(tabla);

                    return tabla;
                }
            }
        }


        public static void InsertarUsuario(string correo, string clave, int? idrol, int? idpersona)
        {
            string claveHash = Seguridad.CrearHash(clave);

            using (SqlConnection conexion = new Examen_Datos().ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand("sp_Usuario_Insertar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.Add("@correo", SqlDbType.VarChar, 50).Value = correo;
                    comando.Parameters.Add("@clave", SqlDbType.VarChar, 200).Value = claveHash;
                    comando.Parameters.Add("@idrol", SqlDbType.Int).Value =
                        idrol.HasValue ? (object)idrol.Value : DBNull.Value;
                    comando.Parameters.Add("@idpersona", SqlDbType.Int).Value =
                        idpersona.HasValue ? (object)idpersona.Value : DBNull.Value;

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        public static void ActualizarUsuario(int idusuario, string correo, string clave, int? idrol, int? idpersona)
        {
            string claveHash = Seguridad.CrearHash(clave);

            using (SqlConnection conexion = new Examen_Datos().ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand("sp_Usuario_Actualizar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.Add("@idusuario", SqlDbType.Int).Value = idusuario;
                    comando.Parameters.Add("@correo", SqlDbType.VarChar, 50).Value = correo;
                    comando.Parameters.Add("@clave", SqlDbType.VarChar, 200).Value = claveHash;
                    comando.Parameters.Add("@idrol", SqlDbType.Int).Value =
                        idrol.HasValue ? (object)idrol.Value : DBNull.Value;
                    comando.Parameters.Add("@idpersona", SqlDbType.Int).Value =
                        idpersona.HasValue ? (object)idpersona.Value : DBNull.Value;

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }


        public static void EliminarUsuario(int idusuario)
        {
            using (SqlConnection conexion = new Examen_Datos().ObtenerConexion())
            {
                using (SqlCommand comando = new SqlCommand("sp_Usuario_Eliminar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;

                    comando.Parameters.Add("@idusuario", SqlDbType.Int).Value = idusuario;

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }

        // 21. Obtener todas las preguntas para administración
        public DataTable ObtenerTodasLasPreguntas()
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Preguntas_ListarTodas", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                DataTable resultado = new DataTable();
                SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                adaptador.Fill(resultado);

                return resultado;
            }
        }

        // 22. Insertar una pregunta
        public void InsertarPregunta(string descripcion)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Preguntas_Insertar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@descripcion", SqlDbType.VarChar, 50)
                    .Value = descripcion;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        // 23. Actualizar una pregunta
        public void ActualizarPregunta(int idpregunta, string descripcion)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Preguntas_Actualizar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idpregunta", SqlDbType.Int)
                    .Value = idpregunta;

                comando.Parameters.Add("@descripcion", SqlDbType.VarChar, 50)
                    .Value = descripcion;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        // 24. Eliminar una pregunta
        public void EliminarPregunta(int idpregunta)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Preguntas_Eliminar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idpregunta", SqlDbType.Int)
                    .Value = idpregunta;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        // 25. Obtener respuestas de una pregunta para administración
        public DataTable ObtenerRespuestasPorPregunta(int idpregunta)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
               "sp_Respuestas_ListarPorPreguntaAdmin", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idpregunta", SqlDbType.Int)
                    .Value = idpregunta;

                DataTable resultado = new DataTable();
                SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                adaptador.Fill(resultado);

                return resultado;
            }
        }

        // 26. Insertar una respuesta
        public void InsertarRespuesta(
            string descripcion, int idpregunta, bool correta)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Respuestas_Insertar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@descripcion", SqlDbType.VarChar, 50)
                    .Value = descripcion;

                comando.Parameters.Add("@idpregunta", SqlDbType.Int)
                    .Value = idpregunta;

                comando.Parameters.Add("@correta", SqlDbType.Bit)
                    .Value = correta;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        // 27. Actualizar una respuesta
        public void ActualizarRespuesta(
            int idrespuesta, string descripcion, bool correta)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Respuestas_Actualizar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idrespuesta", SqlDbType.Int)
                    .Value = idrespuesta;

                comando.Parameters.Add("@descripcion", SqlDbType.VarChar, 50)
                    .Value = descripcion;

                comando.Parameters.Add("@correta", SqlDbType.Bit)
                    .Value = correta;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

        // 28. Eliminar una respuesta
        public void EliminarRespuesta(int idrespuesta)
        {
            using (SqlConnection conexion = ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(
                "sp_Respuestas_Eliminar", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@idrespuesta", SqlDbType.Int)
                    .Value = idrespuesta;

                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }
    }
    }
