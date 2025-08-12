<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Tecnico.aspx.cs" Inherits="proyecto_final_uh_Ashley.Capadevista.Tecnico" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
     <link href="/css/StyleSheet1" rel="stylesheet" />

</head>
<body>
    <form id="form1" runat="server">
            <div>
            <h2>Agregar Técnico</h2>
            Nombre:<asp:TextBox ID="txtNombre" runat="server"></asp:TextBox><br />
            Especialidad:<asp:TextBox ID="txtEspecialidad" runat="server"></asp:TextBox><br />
            <asp:Button ID="btnAgregar" runat="server" Text="Agregar" OnClick="btnAgregar_Click" /><br /><br />

            <h3>Lista de Técnicos</h3>
            <asp:BulletedList ID="blTecnicos" runat="server"></asp:BulletedList>
        </div>
    </form>
</body>
</html>
        
