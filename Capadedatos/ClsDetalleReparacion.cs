using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace proyecto_final_uh_Ashley.Capadedatos
{
    public class ClsDetalleReparacion
    {
        public int DetalleID { get; set; }
        public int ReparacionID { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

    }
}