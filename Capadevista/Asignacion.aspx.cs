using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace proyecto_final_uh_Ashley.Capadevista
{
    public partial class Asignacion : System.Web.UI.Page
    {
     
        public class AsignacionB
        {
            public string IdTecnico { get; set; }
            public string IdReparacion { get; set; }
        }

        private List<Asignacion> Asignaciones
        {
            get
            {
                if (ViewState["Asignaciones"] == null)
                    ViewState["Asignaciones"] = new List<Asignacion>();
                return (List<Asignacion>)ViewState["Asignaciones"];
            }
            set
            {
                ViewState["Asignaciones"] = value;
            }
        }

        public string IdReparacion { get; private set; }
        public string IdTecnico { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            
                
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            var lista = Asignaciones;
            lista.Add(new Asignacion
            {
                IdTecnico = txtIdTecnico.Text.Trim(),
                IdReparacion = txtIdReparacion.Text.Trim()
            });
            Asignaciones = lista;

            
        }

        

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("Menu.aspx");
        }
    }


}
    