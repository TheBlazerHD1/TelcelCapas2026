using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.Entities
{
    public class Sucursal
    {
        public int ID_Sucursal { get; set; }
        public string Razon_Social { get; set; }
        public string RFC { get; set; }
        public string Calle { get; set; }
        public string Num { get; set; }
        public string Colonia { get; set; }
        public string Municipio { get; set; }
        public string Estado { get; set; }
        public string CP { get; set; }
        public bool Activo { get; set; }
    }
}
