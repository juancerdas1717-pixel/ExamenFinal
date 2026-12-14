
<%@ Page Title="Administrar Usuarios" Language="C#"
    MasterPageFile="~/CapaPresentacion/Principal.master"
    AutoEventWireup="true"
    CodeBehind="Usuario.aspx.cs"
    Inherits="Banco.CapaPresentacion.Usuario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="contenedor-principal">

        <h2>Administración de Usuarios</h2>

        <asp:Label ID="lblMensaje" runat="server"></asp:Label>

        <div class="formulario">

            <asp:HiddenField ID="hfIdUsuario" runat="server" />

            <div>
                <label>Correo:</label>
                <asp:TextBox ID="txtCorreo" runat="server" MaxLength="50"></asp:TextBox>
            </div>

            <div>
                <label>Contraseña:</label>
                <asp:TextBox ID="txtClave" runat="server"
                    TextMode="Password" MaxLength="50"></asp:TextBox>
            </div>

            <div>
                <label>Rol:</label>
                <asp:DropDownList ID="ddlRol" runat="server"></asp:DropDownList>
            </div>

            <div>
                <label>Persona:</label>
                <asp:DropDownList ID="ddlPersona" runat="server"></asp:DropDownList>
            </div>

            <br />

            <asp:Button ID="btnGuardar" runat="server"
                Text="Guardar" OnClick="btnGuardar_Click" />

            <asp:Button ID="btnCancelar" runat="server"
                Text="Cancelar" OnClick="btnCancelar_Click" />

        </div>

        <hr />

        <h3>Usuarios registrados</h3>

        <asp:GridView ID="gvUsuarios" runat="server"
            AutoGenerateColumns="False"
            DataKeyNames="idusuario"
            OnRowCommand="gvUsuarios_RowCommand"
            EmptyDataText="No hay usuarios registrados.">

            <Columns>
                <asp:BoundField DataField="idusuario" HeaderText="ID" />
                <asp:BoundField DataField="correo" HeaderText="Correo" />
                <asp:BoundField DataField="descripcionRol" HeaderText="Rol" />
                <asp:BoundField DataField="nombrePersona" HeaderText="Persona" />

                <asp:ButtonField Text="Editar"
                    CommandName="EditarUsuario" ButtonType="Button" />

                <asp:ButtonField Text="Eliminar"
                    CommandName="EliminarUsuario" ButtonType="Button" />
            </Columns>

        </asp:GridView>

    </div>

</asp:Content>
