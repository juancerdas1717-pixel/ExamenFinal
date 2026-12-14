
<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/CapaPresentacion/Principal.master" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="Banco.CapaPresentacion.Inicio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" type="text/css" href="../css/Inicio.css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section class="bienvenida">
        <h2>
            <asp:Label ID="lblnombre" runat="server"></asp:Label>
        </h2>
        <p>Selecciona una opción para continuar.</p>
    </section>

    <section class="tarjetas">

        <article class="tarjeta">
            <div class="icono">📝</div>
            <h3>Realizar examen</h3>
            <p>Inicia un nuevo intento y responde las preguntas disponibles.</p>

            <asp:HyperLink ID="lnkExamen" runat="server"
                NavigateUrl="~/CapaPresentacion/Preguntas.aspx"
                CssClass="btn-accion">
                Comenzar examen
            </asp:HyperLink>
        </article>

        <article class="tarjeta">
            <div class="icono">📋</div>
            <h3>Mi historial</h3>
            <p>Consulta tus intentos y resultados anteriores.</p>

            <asp:HyperLink ID="lnkHistorial" runat="server"
                NavigateUrl="~/CapaPresentacion/Historial.aspx"
                CssClass="btn-accion">
                Ver historial
            </asp:HyperLink>
        </article>

    </section>

    <footer>
        Sistema de Exámenes - Universidad Hispanoamericana
    </footer>

</asp:Content>
