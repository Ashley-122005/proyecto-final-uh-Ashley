<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="menu.aspx.cs" Inherits="proyecto_final_uh_Ashley.Capadevista.menu" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
  <meta charset="utf-8" />
  <title>Menu</title>
  <link href="/css/StyleSheet1.css" rel="stylesheet" />
</head>
<body>
   <form id="form1" runat="server">

  <header class="topbar">
    <div class="topbar-left"><div class="logo-mini">Sys</div><h3 class="app-name">Sistema</h3></div>
    <div class="topbar-right">
      <span id="lbluser">Bienvenido</span>
      <asp:Button ID="btnCerrar" runat="server" Text="Cerrar sesión" CssClass="btn small ghost" OnClick="btnCerrar_Click" />
    </div>
  </header>

  <div class="dashboard">
    <aside class="sidebar">
      <nav class="nav">
        <a class="nav-item" href="Usuarios.aspx">Usuarios</a>
        <a class="nav-item" href="Equipos.aspx">Equipos</a>
        <a class="nav-item" href="Tecnicos.aspx">Técnicos</a>
        <a class="nav-item" href="Reparaciones.aspx">Reparaciones</a>
        <a class="nav-item" href="Asignaciones.aspx">Asignaciones</a>
        <a class="nav-item" href="DetallesReparacion.aspx">Detalles</a>
      </nav>
    </aside>

    <main class="content">
      <h2>Panel principal</h2>
      <p>Usa el menú lateral para acceder a los CRUD.</p>
    </main>
  </div>
 </form>
</body>
</html>
