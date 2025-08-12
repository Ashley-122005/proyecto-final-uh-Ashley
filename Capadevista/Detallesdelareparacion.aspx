<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Detallesdelareparacion.aspx.cs" Inherits="proyecto_final_uh_Ashley.Capadevista.Detallesdelareparacion" %>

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
            <h2>Agregar Detalle Reparación</h2>
            Id Reparación:<asp:TextBox ID="txtIdReparacion" runat="server"></asp:TextBox><br />
            Detalle:<asp:TextBox ID="txtDetalle" runat="server"></asp:TextBox><br />
            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" /><br /><br />

            <h3>Lista de Detalles</h3>
            <asp:BulletedList ID="blDetalles" runat="server"></asp:BulletedList>
        </div>
    </form>
</body>
</html>
        
