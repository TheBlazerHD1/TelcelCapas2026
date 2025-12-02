using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.Entities
{
    public class TipoProducto
    {
        public int ID_Tipo { get; set; }
        public string Nombre_tipo { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }
    }
}
