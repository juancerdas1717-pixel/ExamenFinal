<%@ Page Title="Administrar Personas" Language="C#"
    MasterPageFile="~/CapaPresentacion/Principal.master"
    AutoEventWireup="true"
    CodeBehind="Persona.aspx.cs"
    Inherits="Banco.CapaPresentacion.Persona" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="contenedor-principal">

        <h2>Administración de Personas</h2>

        <asp:Label ID="lblMensaje" runat="server"></asp:Label>

        <div class="formulario">

            <asp:HiddenField ID="hfIdPersona" runat="server" />

            <div>
                <label>Nombre:</label>
                <asp:TextBox ID="txtNombre" runat="server" MaxLength="100"></asp:TextBox>
            </div>

            <div>
                <label>Tipo de empleado:</label>
                <asp:TextBox ID="txtTipoEmpleado" runat="server" MaxLength="20"></asp:TextBox>
            </div>

            <div>
                <label>Tipo:</label>
                <asp:DropDownList ID="ddlTipo" runat="server"></asp:DropDownList>
            </div>

            <br />

            <asp:Button ID="btnGuardar" runat="server"
                Text="Guardar"
                OnClick="btnGuardar_Click" />

            <asp:Button ID="btnCancelar" runat="server"
                Text="Cancelar"
                OnClick="btnCancelar_Click" />

        </div>

        <hr />

        <h3>Personas registradas</h3>

        <asp:GridView ID="gvPersonas" runat="server"
            AutoGenerateColumns="False"
            DataKeyNames="idpersona"
            OnRowCommand="gvPersonas_RowCommand"
            EmptyDataText="No hay personas registradas.">

            <Columns>
                <asp:BoundField DataField="idpersona" HeaderText="ID" />
                <asp:BoundField DataField="nombre" HeaderText="Nombre" />
                <asp:BoundField DataField="tipoEmpleado" HeaderText="Tipo de empleado" />
                <asp:BoundField DataField="descripcionTipo" HeaderText="Tipo" />

                <asp:ButtonField Text="Editar"
                    CommandName="EditarPersona"
                    ButtonType="Button" />

                <asp:ButtonField Text="Eliminar"
                    CommandName="EliminarPersona"
                    ButtonType="Button" />
            </Columns>

        </asp:GridView>

    </div>

</asp:Content>
