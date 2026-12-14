

using System;
using System.Data;
using Banco.CapaLogica;

namespace Banco.CapaPresentacion
{
    public partial class Notafinal : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MostrarNotaFinal();
            }
        }

        private void MostrarNotaFinal()
        {
            try
            {
                // Recuperar el resultado general del examen
                DataTable resultado =
                    Session["Examen_Resultado"] as DataTable;

                if (resultado == null || resultado.Rows.Count == 0)
                {
                    lblNotaFinal.Text = "No se encontró el resultado.";
                    return;
                }

                DataRow fila = resultado.Rows[0];

                decimal nota = Convert.ToDecimal(fila["nota"]);

                // Mostrar únicamente el número para evitar texto duplicado
                lblNotaFinal.Text = nota.ToString("0.00");
                string estado =
    Examen_Logica.ObtenerEstadoAprobacion(nota);

                lblEstadoAprobacion.Text = estado;

                if (estado == "Aprobado")
                {
                    lblEstadoAprobacion.CssClass =
                        "estado-aprobacion aprobado";
                }
                else
                {
                    lblEstadoAprobacion.CssClass =
                        "estado-aprobacion reprobado";
                }

                if (resultado.Columns.Contains("aciertos") &&
                    resultado.Columns.Contains("totalPreguntas"))
                {
                    int aciertos = Convert.ToInt32(fila["aciertos"]);
                    int total = Convert.ToInt32(fila["totalPreguntas"]);

                    lblNotaFinal.Text +=
                        " (" + aciertos + " de " + total + " correctas)";
                }

                // Recuperar los identificadores del intento y del usuario
                if (Session["Examen_IdIntento"] == null ||
                    Session["Examen_IdUsuario"] == null)
                {
                    lblNotaFinal.Text +=
                        "<br/>No se encontraron los datos del intento.";
                    return;
                }

                int idintento =
                    Convert.ToInt32(Session["Examen_IdIntento"]);

                int idusuario =
                    Convert.ToInt32(Session["Examen_IdUsuario"]);

                // Consultar el detalle mediante la capa lógica
                DataTable detalle =
                    Examen_Logica.ObtenerResultado(idintento, idusuario);

                gvResultados.DataSource = detalle;
                gvResultados.DataBind();
            }
            catch (Exception ex)
            {
                lblNotaFinal.Text =
                    "No fue posible mostrar el resultado: " + ex.Message;
            }
        }
    }
}
