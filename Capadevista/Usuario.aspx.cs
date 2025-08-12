using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace proyecto_final_uh_Ashley.Capadevista
{
    public partial class Usuario : System.Web.UI.Page
    {
        private string Nombre;
        private string Correo;

        public class Usuariob
        {
            public string Nombre { get; set; }
            public string Correo { get; set; }
        }

        private List<Usuario> Usuarios
        {
            get
            {
                if (ViewState["Usuarios"] == null)
                    ViewState["Usuarios"] = new List<Usuario>();
                return (List<Usuario>)ViewState["Usuarios"];
            }
            set
            {
                ViewState["Usuarios"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            var lista = Usuarios;
            lista.Add(new Usuario
            {
                Nombre = txtNombre.Text.Trim(),
                Correo = txtCorreo.Text.Trim()
            });
            Usuarios = lista;

            

            txtNombre.Text = "";
            txtCorreo.Text = "";
        }

        
    }
}
    