using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace proyecto_final_uh_Ashley.Capadevista
{
    public partial class Reparaciones : System.Web.UI.Page
    {
        public class Reparacion
        {
            public string Descripcion { get; set; }
            public string Estado { get; set; }
        }

        private List<Reparacion> GetReparaciones()
        {
            if (ViewState["Reparaciones"] == null)
                ViewState["Reparaciones"] = new List<Reparacion>();
            return (List<Reparacion>)ViewState["Reparaciones"];
        }

        private void SetReparaciones(List<Reparacion> value)
        {
            ViewState["Reparaciones"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            var lista = GetReparaciones();
            lista.Add(new Reparacion
            {
                Descripcion = txtDescripcion.Text.Trim(),
                Estado = txtEstado.Text.Trim()
            });
            SetReparaciones(lista);

           

            txtDescripcion.Text = "";
            txtEstado.Text = "";
        }

       

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("Menu.aspx");
        }
    }
}

    