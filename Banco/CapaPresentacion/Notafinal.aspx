

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Notafinal.aspx.cs" Inherits="Banco.CapaPresentacion.Notafinal" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Resultado del examen</title>
<link href="Estilosmain.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">

        <header class="encabezado">
            <h1>Sistema de Evaluación</h1>
        </header>

        <main class="contenedor">

            <h2 class="subtitulo">Resultado del examen</h2>

            <section class="tarjeta-nota">
                <span class="etiqueta-nota">Tu calificación final</span>

                <asp:Label
                    ID="lblNotaFinal"
                    runat="server"
                    CssClass="nota">
                </asp:Label>
                <asp:Label
    ID="lblEstadoAprobacion"
    runat="server"
    CssClass="estado-aprobacion">
</asp:Label>
            </section>

            <h2 class="subtitulo">Detalle de respuestas</h2>

            <section class="tarjeta-tabla">

                <asp:GridView
                    ID="gvResultados"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="tabla"
                    EmptyDataText="No se encontraron respuestas.">

                    <Columns>

                        <asp:BoundField
                            DataField="preguntaTexto"
                            HeaderText="Pregunta" />

                        <asp:BoundField
                            DataField="respuestaSeleccionada"
                            HeaderText="Tu respuesta" />

                        <asp:BoundField
                            DataField="respuestaCorrecta"
                            HeaderText="Respuesta correcta" />

                        <asp:TemplateField HeaderText="Resultado">
                            <ItemTemplate>

                                <span class='<%# Convert.ToBoolean(Eval("esCorrecta")) ? "estado estado-correcto" : "estado estado-incorrecto" %>'>
                                    <%# Convert.ToBoolean(Eval("esCorrecta")) ? "Correcta" : "Incorrecta" %>
                                </span>

                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </section>
            <div class="acciones">

    <asp:HyperLink
        ID="lnkHistorial"
        runat="server"
        NavigateUrl="Historial.aspx"
        CssClass="boton">
        Consultar historial
    </asp:HyperLink>

</div>
        </main>

    </form>
</body>
</html>
