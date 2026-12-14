
<%@ Page Title="Historial general" Language="C#" MasterPageFile="~/CapaPresentacion/Principal.master" AutoEventWireup="true" CodeBehind="HistorialGeneral.aspx.cs" Inherits="Banco.CapaPresentacion.HistorialGeneral" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Estilosmain.css" rel="stylesheet" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <main class="contenedor">

        <h2 class="subtitulo">Historial general de exámenes</h2>

        <section class="tarjeta-tabla">

            <p class="etiqueta-nota">
                Aquí puedes consultar los intentos y calificaciones de todos los usuarios.
            </p>

            <asp:Label ID="lblMensaje" runat="server"
                CssClass="mensaje-vacio">
            </asp:Label>

            <asp:GridView ID="gvHistorialGeneral" runat="server"
                AutoGenerateColumns="False"
                CssClass="tabla"
                EmptyDataText="No hay intentos registrados.">

                <Columns>

                    <asp:BoundField DataField="idintento"
                        HeaderText="N.º de intento" />

                    <asp:BoundField DataField="idusuario"
                        HeaderText="ID usuario" />

                    <asp:BoundField DataField="correo"
                        HeaderText="Correo del usuario" />

                    <asp:BoundField DataField="fechaInicio"
                        HeaderText="Fecha de inicio"
                        DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                    <asp:BoundField DataField="fechaFin"
                        HeaderText="Fecha de finalización"
                        DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                    <asp:BoundField DataField="totalPreguntas"
                        HeaderText="Preguntas" />

                    <asp:BoundField DataField="aciertos"
                        HeaderText="Aciertos" />

                    <asp:BoundField DataField="nota"
                        HeaderText="Calificación"
                        DataFormatString="{0:0.00}" />

                    <asp:BoundField DataField="estado"
                        HeaderText="Estado" />

                </Columns>

            </asp:GridView>

        </section>

    </main>

</asp:Content>
