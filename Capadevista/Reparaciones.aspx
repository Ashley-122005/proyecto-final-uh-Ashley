<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reparaciones.aspx.cs" Inherits="proyecto_final_uh_Ashley.Capadevista.Reparaciones" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <link href="/css/StyleSheet1.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
            <div>
            <h2>Agregar Reparación</h2>
            Descripción:<asp:TextBox ID="txtDescripcion" runat="server"></asp:TextBox><br />
            Estado:<asp:TextBox ID="txtEstado" runat="server"></asp:TextBox><br />
            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" /><br /><br />

            <h3>Lista de Reparaciones</h3>
            <asp:BulletedList ID="blReparaciones" runat="server"></asp:BulletedList>
        </div>
    </form>
</body>
</html>
        
