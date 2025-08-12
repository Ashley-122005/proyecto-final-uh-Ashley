using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace proyecto_final_uh_Ashley.Capadedatos
{
    public class ClsAsignacion
    {
        public int AsignacionID { get; set; }
        public int ReparacionID { get; set; }
        public int TecnicoID { get; set; }
        public DateTime FechaAsignacion { get; set; }

    }
}