
<%@ Page Title="Administrar Preguntas" Language="C#"
    MasterPageFile="~/CapaPresentacion/Principal.master"
    AutoEventWireup="true"
    CodeBehind="PreguntasAdmin.aspx.cs"
    Inherits="Banco.CapaPresentacion.PreguntasAdmin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../css/PreguntasAdmin.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="contenedor-principal">

        <h2>Administración de Preguntas y Respuestas</h2>

        <div class="panel-administracion">

            <div class="seccion-preguntas">

                <h3>Preguntas</h3>

                <asp:Label ID="lblPregunta" runat="server"
                    Text="Descripción de la pregunta:" />

                <asp:TextBox ID="txtPregunta" runat="server"
                    MaxLength="50" />

                <div class="botones">
                    <asp:Button ID="btnGuardarPregunta" runat="server"
                        Text="Guardar pregunta"
                        OnClick="btnGuardarPregunta_Click" />

                    <asp:Button ID="btnCancelarPregunta" runat="server"
                        Text="Cancelar"
                        OnClick="btnCancelarPregunta_Click"
                        CausesValidation="false" />
                </div>

                <asp:Label ID="lblMensajePregunta" runat="server" />

                <asp:GridView ID="gvPreguntas" runat="server"
                    AutoGenerateColumns="False"
                    DataKeyNames="idpregunta"
                    OnSelectedIndexChanged="gvPreguntas_SelectedIndexChanged"
                    OnRowCommand="gvPreguntas_RowCommand">

                    <Columns>
                        <asp:BoundField DataField="idpregunta"
                            HeaderText="ID" />

                        <asp:BoundField DataField="descripcion"
                            HeaderText="Pregunta" />

                        <asp:CommandField ShowSelectButton="True"
                            SelectText="Seleccionar" />

                        <asp:ButtonField ButtonType="Button"
                            Text="Editar"
                            CommandName="EditarPregunta" />

                        <asp:ButtonField ButtonType="Button"
                            Text="Eliminar"
                            CommandName="EliminarPregunta" />
                    </Columns>

                </asp:GridView>

            </div>

            <div class="seccion-respuestas">

                <h3>Respuestas</h3>

                <asp:Label ID="lblPreguntaSeleccionada" runat="server"
                    Text="Seleccione una pregunta." />

                <br />

                <asp:Label ID="lblRespuesta" runat="server"
                    Text="Descripción de la respuesta:" />

                <asp:TextBox ID="txtRespuesta" runat="server"
                    MaxLength="50" />

                <br />

                <asp:CheckBox ID="chkCorrecta" runat="server"
                    Text="Es la respuesta correcta" />

                <div class="botones">
                    <asp:Button ID="btnGuardarRespuesta" runat="server"
                        Text="Guardar respuesta"
                        OnClick="btnGuardarRespuesta_Click" />

                    <asp:Button ID="btnCancelarRespuesta" runat="server"
                        Text="Cancelar"
                        OnClick="btnCancelarRespuesta_Click"
                        CausesValidation="false" />
                </div>

                <asp:Label ID="lblMensajeRespuesta" runat="server" />

                <asp:GridView ID="gvRespuestas" runat="server"
                    AutoGenerateColumns="False"
                    DataKeyNames="idrespuesta"
                    OnRowCommand="gvRespuestas_RowCommand">

                    <Columns>
                        <asp:BoundField DataField="idrespuesta"
                            HeaderText="ID" />

                        <asp:BoundField DataField="descripcion"
                            HeaderText="Respuesta" />

                        <asp:CheckBoxField DataField="correta"
                            HeaderText="Correcta" />

                        <asp:ButtonField ButtonType="Button"
                            Text="Editar"
                            CommandName="EditarRespuesta" />

                        <asp:ButtonField ButtonType="Button"
                            Text="Eliminar"
                            CommandName="EliminarRespuesta" />
                    </Columns>

                </asp:GridView>

            </div>

        </div>

    </div>

</asp:Content>
