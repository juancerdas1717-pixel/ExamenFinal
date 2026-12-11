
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
    }
}
