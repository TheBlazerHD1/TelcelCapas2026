using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.Entities
{
    public class Proveedor
    {
        public int ID_Proveedor { get; set; }
        public string Razon_Social { get; set; }
        public string Calle { get; set; }
        public string Num { get; set; }
        public string Colonia { get; set; }
        public string Municipio { get; set; }
        public string Estado { get; set; }
        public string CP { get; set; }
        public DateTime? Fecha_Registro { get; set; }
        public bool Activo { get; set; }
    }
}
