<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Usuario.aspx.cs" Inherits="proyecto_final_uh_Ashley.Capadevista.Usuario" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
  <link href="/css/estilo.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        
            <div>
            <h2>Agregar Usuario</h2>
            Nombre:<asp:TextBox ID="txtNombre" runat="server"></asp:TextBox><br />
            Correo:<asp:TextBox ID="txtCorreo" runat="server"></asp:TextBox><br />
            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" /><br /><br />

            <h3>Lista de Usuarios</h3>
            <asp:BulletedList ID="blUsuarios" runat="server"></asp:BulletedList>
        </div>
    </form>
</body>
</html>
        
