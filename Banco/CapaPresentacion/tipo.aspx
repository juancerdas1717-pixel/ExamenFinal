
<%@ Page Title="Administrar Tipos" Language="C#" MasterPageFile="~/CapaPresentacion/Principal.master" AutoEventWireup="true" CodeBehind="Tipo.aspx.cs" Inherits="Banco.CapaPresentacion.Tipo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../css/Estilosmain.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h2>Administración de Tipos</h2>

    <div>
        <asp:Label ID="lblMensaje" runat="server"></asp:Label>
    </div>

    <div>
        <asp:Label ID="lblDescripcion" runat="server"
            Text="Descripción del tipo:"></asp:Label>

        <asp:TextBox ID="txtDescripcion" runat="server"
            MaxLength="100"></asp:TextBox>

        <asp:Button ID="btnGuardar" runat="server"
            Text="Guardar tipo"
            OnClick="btnGuardar_Click" />

        <asp:Button ID="btnCancelar" runat="server"
            Text="Cancelar"
            OnClick="btnCancelar_Click" />
    </div>

    <br />

    <asp:GridView ID="gvTipos" runat="server"
        AutoGenerateColumns="False"
        DataKeyNames="idtipo,descripcion"
        OnRowCommand="gvTipos_RowCommand">

        <Columns>
            <asp:BoundField DataField="idtipo" HeaderText="ID" />
            <asp:BoundField DataField="descripcion" HeaderText="Descripción" />

            <asp:ButtonField ButtonType="Button"
                Text="Editar"
                CommandName="EditarTipo" />

            <asp:ButtonField ButtonType="Button"
                Text="Eliminar"
                CommandName="EliminarTipo" />
        </Columns>

    </asp:GridView>

</asp:Content>
