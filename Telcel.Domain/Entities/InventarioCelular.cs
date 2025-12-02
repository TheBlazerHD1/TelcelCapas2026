using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.Entities
{
    public class InventarioCelular
    {
        public int ID_Almacen { get; set; }
        public string Codigo_Barras { get; set; }
        public int Cantidad { get; set; }
        public DateTime? Ultima_Actualizacion { get; set; }
    }
}
