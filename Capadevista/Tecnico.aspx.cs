using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace proyecto_final_uh_Ashley.Capadevista
{
    public partial class Tecnico : System.Web.UI.Page
    {
        public class Tecnicob
        {
            public string Nombre { get; set; }
            public string Personalidad { get; set; }
        }

        private List<Tecnico> Tecnicos
        {
            get
            {
                if (ViewState["Tecnicos"] == null)
                    ViewState["Tecnicos"] = new List<Tecnico>();
                return (List<Tecnico>)ViewState["Tecnicos"];
            }
            set
            {
                ViewState["Tecnicos"] = value;
            }
        }

        public string Nombre { get; private set; }
        public string Especialidad { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
         
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            var lista = Tecnicos;
            lista.Add(new Tecnico
            {
                Nombre = txtNombre.Text.Trim(),
                Especialidad = txtEspecialidad.Text.Trim()
            });
            Tecnicos = lista;

            

            txtNombre.Text = "";
            txtEspecialidad.Text = "";
        }

        

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("Menu.aspx");
        }
    }
}

    