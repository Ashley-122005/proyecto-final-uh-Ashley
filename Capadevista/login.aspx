<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="proyecto_final_uh_Ashley.Capadevista.login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Login</title>
    <link href="estilo.css" rel="stylesheet" />
</head>
<body>

 <form id="form1" runat="server">

 <div class="page-login">
      <div class="login-card">
        <h2>Iniciar sesión</h2>
        <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje"></asp:Label>
        <asp:TextBox ID="txtUsuario" runat="server" CssClass="input" Placeholder="Usuario"></asp:TextBox>
        <asp:TextBox ID="txtContrasena" runat="server" CssClass="input" TextMode="Password" Placeholder="Contraseña"></asp:TextBox>
        <asp:Button ID="btnIngresar" runat="server" Text="Entrar" CssClass="btn primary" OnClick="btnIngresar_Click" />
      </div>
    </div>
 </form>
</body>
</html>
    
