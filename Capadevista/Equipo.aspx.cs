using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;



namespace proyecto_final_uh_Ashley.Capadevista
{
    public partial class Equipo : System.Web.UI.Page
    {
    
 
    
            private object txtNombre;

            public class Equipob
        {
            public string Nombre { get; set; }
            public string Tipo { get; set; }
        }

        private List<Equipo> Equipos
        {
            get
            {
                if (ViewState["Equipos"] == null)
                    ViewState["Equipos"] = new List<Equipo>();
                return (List<Equipo>)ViewState["Equipos"];
            }
            set
            {
                ViewState["Equipos"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            var lista = Equipos;
            lista.Add(new Equipo
            {
                
            });
            Equipos = lista;

        }

      

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("Menu.aspx");
        }
    }
}

