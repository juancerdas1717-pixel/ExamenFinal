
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

        // 9. Obtener todos los roles
        public static DataTable ObtenerRoles()
        {
            return datos.ObtenerRoles();
        }

        // 10. Insertar un rol
        public static void InsertarRol(string descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new Exception("Debe ingresar una descripción para el rol.");

            datos.InsertarRol(descripcion.Trim());
        }

        // 11. Actualizar un rol
        public static void ActualizarRol(int idrol, string descripcion)
        {
            if (idrol <= 0)
                throw new Exception("El identificador del rol no es válido.");

            if (string.IsNullOrWhiteSpace(descripcion))
                throw new Exception("Debe ingresar una descripción para el rol.");

            datos.ActualizarRol(idrol, descripcion.Trim());
        }

        // 12. Eliminar un rol
        public static void EliminarRol(int idrol)
        {
            if (idrol <= 0)
                throw new Exception("El identificador del rol no es válido.");

            datos.EliminarRol(idrol);
        }

        public static string ObtenerEstadoAprobacion(decimal nota)
        {
            const decimal NOTA_MINIMA_APROBACION = 70;

            if (nota >= NOTA_MINIMA_APROBACION)
            {
                return "Aprobado";
            }
            else
            {
                return "Reprobado";
            }
        }


        // 13. Obtener todos los tipos
        public static DataTable ObtenerTipos()
        {
            return datos.ObtenerTipos();
        }

        // 14. Insertar un tipo
        public static void InsertarTipo(string descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new Exception("Debe ingresar una descripción para el tipo.");

            datos.InsertarTipo(descripcion.Trim());
        }

        // 15. Actualizar un tipo
        public static void ActualizarTipo(int idtipo, string descripcion)
        {
            if (idtipo <= 0)
                throw new Exception("El identificador del tipo no es válido.");

            if (string.IsNullOrWhiteSpace(descripcion))
                throw new Exception("Debe ingresar una descripción para el tipo.");

            datos.ActualizarTipo(idtipo, descripcion.Trim());
        }

        // 16. Eliminar un tipo
        public static void EliminarTipo(int idtipo)
        {
            if (idtipo <= 0)
                throw new Exception("El identificador del tipo no es válido.");

            datos.EliminarTipo(idtipo);
        }

        // 17. Obtener todas las personas
        public static DataTable ObtenerPersonas()
        {
            return datos.ObtenerPersonas();
        }

        // 18. Insertar una persona
        public static void InsertarPersona(
            string nombre,
            string tipoEmpleado,
            int? idtipo)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new Exception("Debe ingresar el nombre de la persona.");

            if (nombre.Trim().Length > 100)
                throw new Exception("El nombre no puede superar los 100 caracteres.");

            if (!string.IsNullOrWhiteSpace(tipoEmpleado) &&
                tipoEmpleado.Trim().Length > 20)
                throw new Exception("El tipo de empleado no puede superar los 20 caracteres.");

            datos.InsertarPersona(
                nombre.Trim(),
                string.IsNullOrWhiteSpace(tipoEmpleado) ? null : tipoEmpleado.Trim(),
                idtipo
            );
        }

        // 19. Actualizar una persona
        public static void ActualizarPersona(
            int idpersona,
            string nombre,
            string tipoEmpleado,
            int? idtipo)
        {
            if (idpersona <= 0)
                throw new Exception("El identificador de la persona no es válido.");

            if (string.IsNullOrWhiteSpace(nombre))
                throw new Exception("Debe ingresar el nombre de la persona.");

            if (nombre.Trim().Length > 100)
                throw new Exception("El nombre no puede superar los 100 caracteres.");

            if (!string.IsNullOrWhiteSpace(tipoEmpleado) &&
                tipoEmpleado.Trim().Length > 20)
                throw new Exception("El tipo de empleado no puede superar los 20 caracteres.");

            datos.ActualizarPersona(
                idpersona,
                nombre.Trim(),
                string.IsNullOrWhiteSpace(tipoEmpleado) ? null : tipoEmpleado.Trim(),
                idtipo
            );
        }

        // 20. Eliminar una persona
        public static void EliminarPersona(int idpersona)
        {
            if (idpersona <= 0)
                throw new Exception("El identificador de la persona no es válido.");

            datos.EliminarPersona(idpersona);
        }

        public static DataTable ObtenerUsuarios()
        {
            return Examen_Datos.ObtenerUsuarios();
        }

        public static void InsertarUsuario(string correo, string clave, int? idrol, int? idpersona)
        {
            if (string.IsNullOrWhiteSpace(correo))
                throw new Exception("El correo es obligatorio.");

            if (correo.Length > 50)
                throw new Exception("El correo no puede superar los 50 caracteres.");

            if (string.IsNullOrWhiteSpace(clave))
                throw new Exception("La contraseña es obligatoria.");

            if (clave.Length > 50)
                throw new Exception("La contraseña no puede superar los 50 caracteres.");

            Examen_Datos.InsertarUsuario(correo.Trim(), clave, idrol, idpersona);
        }

        public static void ActualizarUsuario(int idusuario, string correo, string clave, int? idrol, int? idpersona)
        {
            if (idusuario <= 0)
                throw new Exception("El usuario seleccionado no es válido.");

            if (string.IsNullOrWhiteSpace(correo))
                throw new Exception("El correo es obligatorio.");

            if (correo.Length > 50)
                throw new Exception("El correo no puede superar los 50 caracteres.");

            if (string.IsNullOrWhiteSpace(clave))
                throw new Exception("La contraseña es obligatoria.");

            if (clave.Length > 50)
                throw new Exception("La contraseña no puede superar los 50 caracteres.");

            Examen_Datos.ActualizarUsuario(idusuario, correo.Trim(), clave, idrol, idpersona);
        }

        public static void EliminarUsuario(int idusuario)
        {
            if (idusuario <= 0)
                throw new Exception("El usuario seleccionado no es válido.");

            Examen_Datos.EliminarUsuario(idusuario);
        }

        // 21. Obtener todas las preguntas para administración
        public static DataTable ObtenerTodasLasPreguntas()
        {
            return datos.ObtenerTodasLasPreguntas();
        }

        // 22. Insertar una pregunta
        public static void InsertarPregunta(string descripcion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new Exception("Debe ingresar una pregunta.");

            if (descripcion.Trim().Length > 50)
                throw new Exception("La pregunta no puede superar los 50 caracteres.");

            datos.InsertarPregunta(descripcion.Trim());
        }

        // 23. Actualizar una pregunta
        public static void ActualizarPregunta(
            int idpregunta, string descripcion)
        {
            if (idpregunta <= 0)
                throw new Exception("La pregunta seleccionada no es válida.");

            if (string.IsNullOrWhiteSpace(descripcion))
                throw new Exception("Debe ingresar una pregunta.");

            if (descripcion.Trim().Length > 50)
                throw new Exception("La pregunta no puede superar los 50 caracteres.");

            datos.ActualizarPregunta(idpregunta, descripcion.Trim());
        }

        // 24. Eliminar una pregunta
        public static void EliminarPregunta(int idpregunta)
        {
            if (idpregunta <= 0)
                throw new Exception("La pregunta seleccionada no es válida.");

            datos.EliminarPregunta(idpregunta);
        }

        // 25. Obtener respuestas por pregunta
        public static DataTable ObtenerRespuestasPorPregunta(int idpregunta)
        {
            if (idpregunta <= 0)
                throw new Exception("Debe seleccionar una pregunta válida.");

            return datos.ObtenerRespuestasPorPregunta(idpregunta);
        }

        // 26. Insertar una respuesta
        public static void InsertarRespuesta(
            string descripcion, int idpregunta, bool correta)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new Exception("Debe ingresar una respuesta.");

            if (descripcion.Trim().Length > 50)
                throw new Exception("La respuesta no puede superar los 50 caracteres.");

            if (idpregunta <= 0)
                throw new Exception("Debe seleccionar una pregunta válida.");

            datos.InsertarRespuesta(
                descripcion.Trim(), idpregunta, correta);
        }

        // 27. Actualizar una respuesta
        public static void ActualizarRespuesta(
            int idrespuesta, string descripcion, bool correta)
        {
            if (idrespuesta <= 0)
                throw new Exception("La respuesta seleccionada no es válida.");

            if (string.IsNullOrWhiteSpace(descripcion))
                throw new Exception("Debe ingresar una respuesta.");

            if (descripcion.Trim().Length > 50)
                throw new Exception("La respuesta no puede superar los 50 caracteres.");

            datos.ActualizarRespuesta(
                idrespuesta, descripcion.Trim(), correta);
        }

        // 28. Eliminar una respuesta
        public static void EliminarRespuesta(int idrespuesta)
        {
            if (idrespuesta <= 0)
                throw new Exception("La respuesta seleccionada no es válida.");

            datos.EliminarRespuesta(idrespuesta);
        }

    }
}
