using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace proyecto_final_uh_Ashley.Capadevista
{
    public partial class Detallesdelareparacion : System.Web.UI.Page
    {
       
        public class DetalleReparacion
        {
            public string IdReparacion { get; set; }
            public string Detalle { get; set; }
        }

        
        private List<DetalleReparacion> Detalles
        {
            get
            {
                if (ViewState["Detalles"] == null)
                    ViewState["Detalles"] = new List<DetalleReparacion>();
                return (List<DetalleReparacion>)ViewState["Detalles"];
            }
            set
            {
                ViewState["Detalles"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            var lista = Detalles;
            lista.Add(new DetalleReparacion
            {
                IdReparacion = txtIdReparacion.Text.Trim(),
                Detalle = txtDetalle.Text.Trim()
            });
            Detalles = lista;

           
        }

       

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("Menu.aspx");
        }
    }

}

    