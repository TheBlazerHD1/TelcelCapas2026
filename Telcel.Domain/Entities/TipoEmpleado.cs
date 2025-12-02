using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.Entities
{
    public class TipoEmpleado
    {
        public int ID_TipoEmp { get; set; }
        public string Nombre_Tipo { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }
    }
}
