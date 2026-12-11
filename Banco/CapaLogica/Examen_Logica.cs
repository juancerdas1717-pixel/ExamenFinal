
using System;
using System.Collections.Generic;
using System.Data;
using Banco.CapaDatos;

namespace Banco.CapaLogica
{
    public class Examen_Logica
    {
        private static Examen_Datos datos = new Examen_Datos();

        // 1. Obtener las preguntas del examen
        public static List<Cls_Preguntas> ObtenerPreguntas()
        {
            return datos.ObtenerPreguntas();
        }

        // 2. Obtener las respuestas de una pregunta
        public static List<Cls_Respuetas> ObtenerRespuestas(
            int idpregunta)
        {
            if (idpregunta <= 0)
                throw new Exception("El identificador de pregunta no es válido.");

            return datos.ObtenerRespuestas(idpregunta);
        }

        // 3. Iniciar un examen
        public static DataTable IniciarIntento(int idusuario)
        {
            if (idusuario <= 0)
                throw new Exception("El usuario no es válido.");

            return datos.IniciarIntento(idusuario);
        }

        // 4. Guardar una respuesta seleccionada
        public static void GuardarRespuesta(
            int idintento,
            int idusuario,
            int idpregunta,
            int idrespuesta)
        {
            if (idintento <= 0)
                throw new Exception("El intento no es válido.");

            if (idusuario <= 0)
                throw new Exception("El usuario no es válido.");

            if (idpregunta <= 0 || idrespuesta <= 0)
                throw new Exception("Debe seleccionar una respuesta válida.");

            datos.GuardarRespuesta(
                idintento,
                idusuario,
                idpregunta,
                idrespuesta
            );
        }

        // 5. Finalizar el examen
        public static DataTable FinalizarIntento(
            int idintento,
            int idusuario)
        {
            if (idintento <= 0 || idusuario <= 0)
                throw new Exception("Los datos del examen no son válidos.");

            return datos.FinalizarIntento(idintento, idusuario);
        }

        // 6. Consultar historial de un usuario
        public static DataTable ObtenerHistorial(int idusuario)
        {
            if (idusuario <= 0)
                throw new Exception("El usuario no es válido.");

            return datos.ObtenerHistorial(idusuario);
        }

        // 7. Consultar resultado detallado
        public static DataTable ObtenerResultado(
            int idintento,
            int idusuario)
        {
            if (idintento <= 0 || idusuario <= 0)
                throw new Exception("Los datos de consulta no son válidos.");

            return datos.ObtenerResultado(idintento, idusuario);
        }

        // 8. Consultar historial general
        public static DataTable ObtenerHistorialTodos()
        {
            return datos.ObtenerHistorialTodos();
        }
    }
}
