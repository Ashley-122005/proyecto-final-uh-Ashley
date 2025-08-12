using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace proyecto_final_uh_Ashley.Capadevista
{
    public partial class menu : System.Web.UI.Page
    {
               
    

    protected void btnEquipo_Click(object sender, EventArgs e)
    {
        Response.Redirect("Equipo.aspx");
    }

    protected void btnReparaciones_Click(object sender, EventArgs e)
    {
        Response.Redirect("Reparaciones.aspx");
    }

    protected void btnTecnico_Click(object sender, EventArgs e)
    {
        Response.Redirect("Tecnico.aspx");
    }

    protected void btnUsuario_Click(object sender, EventArgs e)
    {
        Response.Redirect("Usuario.aspx");
    }

    protected void btnCerrarSesion_Click(object sender, EventArgs e)
    {
        Response.Redirect("Login.aspx");
    }

    }
}
