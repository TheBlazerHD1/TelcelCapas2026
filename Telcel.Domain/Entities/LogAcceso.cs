using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.Entities
{
    public class LogAcceso
    {
        public int ID_Log { get; set; }
        public int ID_Emp { get; set; }
        public string Nombre_Usuario { get; set; }
        public string Accion { get; set; }
        public string IP { get; set; }
        public bool Exitoso { get; set; }
        public DateTime Fecha { get; set; }
    }
}
