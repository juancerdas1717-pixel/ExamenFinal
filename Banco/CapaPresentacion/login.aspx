<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="Banco.CapaPresentacion.login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Iniciar Sesión</title>
    <style>
        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            font-family: "Segoe UI", Arial, sans-serif;
            background: linear-gradient(160deg, #e8f6ff 0%, #cbeaff 55%, #ffffff 100%);
            color: #12355b;
        }

        .login-card {
            width: 100%;
            max-width: 380px;
            background-color: #ffffff;
            border: 1px solid #bfe3ff;
            border-top: 5px solid #2998e8;
            border-radius: 14px;
            padding: 32px 28px;
            box-shadow: 0 14px 35px rgba(24, 119, 194, 0.14);
        }

        .login-title {
            margin: 0 0 6px 0;
            font-size: 24px;
            font-weight: 700;
            color: #0f4c81;
            text-align: center;
        }

        .login-subtitle {
            margin: 0 0 24px 0;
            font-size: 14px;
            color: #4a789c;
            text-align: center;
        }

        .campo {
            margin-bottom: 16px;
        }

        .campo label {
            display: block;
            margin-bottom: 6px;
            font-size: 13px;
            font-weight: 600;
            color: #1b4f7a;
        }

        .input-control {
            width: 100%;
            padding: 11px 13px;
            font-size: 14px;
            color: #12355b;
            background-color: #f4faff;
            border: 1.5px solid #b5defc;
            border-radius: 8px;
            outline: none;
            transition: border-color 0.2s, box-shadow 0.2s, background-color 0.2s;
        }

        .input-control:focus {
            background-color: #ffffff;
            border-color: #1e88e5;
            box-shadow: 0 0 0 3px rgba(30, 136, 229, 0.18);
        }

        .btn-ingresar {
            width: 100%;
            padding: 12px;
            margin-top: 6px;
            font-size: 15px;
            font-weight: 600;
            color: #ffffff;
            background: linear-gradient(90deg, #1e88e5 0%, #38a3f1 100%);
            border: none;
            border-radius: 8px;
            cursor: pointer;
            box-shadow: 0 6px 16px rgba(30, 136, 229, 0.28);
            transition: transform 0.15s, filter 0.2s;
        }

        .btn-ingresar:hover {
            filter: brightness(1.05);
            transform: translateY(-1px);
        }

        .mensaje-error {
            display: block;
            margin-top: 14px;
            font-size: 13px;
            font-weight: 600;
            color: #c62828;
            text-align: center;
            min-height: 18px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-card">
            <h2 class="login-title">Bienvenido</h2>
            <p class="login-subtitle">Ingresa con tu usuario para continuar</p>

            <div class="campo">
                <label for="txtUsuario">Usuario</label>
                <asp:TextBox ID="txtUsuario" runat="server" CssClass="input-control" placeholder="Escribe tu usuario"></asp:TextBox>
            </div>

            <div class="campo">
                <label for="txtPassword">Contraseña</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="input-control" placeholder="Escribe tu contraseña"></asp:TextBox>
            </div>

            <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="btn-ingresar" OnClick="btnIngresar_Click" />

            <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje-error"></asp:Label>
        </div>
    </form>
</body>
</html>