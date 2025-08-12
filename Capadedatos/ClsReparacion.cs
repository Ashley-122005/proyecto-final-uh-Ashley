using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace proyecto_final_uh_Ashley.Capadedatos
{
    public class ClsReparacion
    {
        public int ReparacionID { get; set; }
        public int EquipoID { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public string Estado { get; set; }

    }
}