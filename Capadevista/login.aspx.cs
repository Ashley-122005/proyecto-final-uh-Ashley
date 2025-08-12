using proyecto_final_uh_Ashley.Capadedatos;
using proyecto_final_uh_Ashley.DALL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static proyecto_final_uh_Ashley.BALL.ClsBALL;

namespace proyecto_final_uh_Ashley.Capadevista
{
    public partial class login : System.Web.UI.Page
    {

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "admin" && txtContrasena.Text == "1234")
                Response.Redirect("Menu.aspx");
            else
                lblMensaje.Text = "Usuario o contraseña incorrectos.";
        }

    }
}

    