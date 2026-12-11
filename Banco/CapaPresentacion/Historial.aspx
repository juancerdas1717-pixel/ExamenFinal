
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Historial.aspx.cs" Inherits="Banco.CapaPresentacion.Historial" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Historial de exámenes</title>

    <link href="Estilosmain.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">

        <header class="encabezado">
            <h1>Sistema de Evaluación</h1>
        </header>

        <main class="contenedor">

            <h2 class="subtitulo">Historial de exámenes</h2>

            <section class="tarjeta-tabla">

                <p class="etiqueta-nota">
                    Aquí puedes consultar tus intentos y calificaciones anteriores.
                </p>

                <asp:Label
                    ID="lblMensaje"
                    runat="server"
                    CssClass="mensaje-vacio">
                </asp:Label>

                <asp:GridView
                    ID="gvHistorial"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="tabla"
                    EmptyDataText="Todavía no tienes exámenes registrados.">

                    <Columns>

                        <asp:BoundField
                            DataField="idintento"
                            HeaderText="N.º de intento" />

                        <asp:BoundField
                            DataField="fechaInicio"
                            HeaderText="Fecha de inicio"
                            DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                        <asp:BoundField
                            DataField="fechaFin"
                            HeaderText="Fecha de finalización"
                            DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                        <asp:BoundField
                            DataField="totalPreguntas"
                            HeaderText="Preguntas" />

                        <asp:BoundField
                            DataField="aciertos"
                            HeaderText="Aciertos" />

                        <asp:BoundField
                            DataField="nota"
                            HeaderText="Calificación"
                            DataFormatString="{0:0.00}" />

                        <asp:TemplateField HeaderText="Estado">
                            <ItemTemplate>
                                <span class="estado estado-finalizado">
                                    <%# Eval("estado") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </section>

            <div class="acciones">

                <asp:Button
                    ID="btnNuevoExamen"
                    runat="server"
                    Text="Realizar otro examen"
                    CssClass="boton"
                    OnClick="btnNuevoExamen_Click" />

                <asp:HyperLink
                    ID="lnkResultado"
                    runat="server"
                    NavigateUrl="Notafinal.aspx"
                    CssClass="boton boton-secundario">
                    Volver al resultado
                </asp:HyperLink>

            </div>

        </main>

    </form>
</body>
</html>
