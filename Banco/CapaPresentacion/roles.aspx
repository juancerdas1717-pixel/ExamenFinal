
<%@ Page Title="Administrar Roles" Language="C#" MasterPageFile="~/CapaPresentacion/Principal.master" AutoEventWireup="true" CodeBehind="Roles.aspx.cs" Inherits="Banco.CapaPresentacion.Roles" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../css/Estilosmain.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h2>Administración de Roles</h2>

    <div>
        <asp:Label ID="lblMensaje" runat="server"></asp:Label>
    </div>

    <div>
        <asp:Label ID="lblDescripcion" runat="server" Text="Descripción del rol:"></asp:Label>
        <asp:TextBox ID="txtDescripcion" runat="server" MaxLength="100"></asp:TextBox>

        <asp:Button ID="btnGuardar" runat="server"
            Text="Guardar rol"
            OnClick="btnGuardar_Click" />

        <asp:Button ID="btnCancelar" runat="server"
            Text="Cancelar"
            OnClick="btnCancelar_Click" />
    </div>

    <br />

    <asp:GridView ID="gvRoles" runat="server"
        AutoGenerateColumns="False"
        DataKeyNames="idrol,descripcion"
        OnRowCommand="gvRoles_RowCommand">

        <Columns>
            <asp:BoundField DataField="idrol" HeaderText="ID" />
            <asp:BoundField DataField="descripcion" HeaderText="Descripción" />

            <asp:ButtonField ButtonType="Button"
                Text="Editar"
                CommandName="EditarRol" />

            <asp:ButtonField ButtonType="Button"
                Text="Eliminar"
                CommandName="EliminarRol" />
        </Columns>

    </asp:GridView>

</asp:Content>
