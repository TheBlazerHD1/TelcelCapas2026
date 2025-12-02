using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.Entities
{
    public class InventarioProducto
    {
        public int ID_Almacen { get; set; }
        public int ID_Producto { get; set; }
        public int Cantidad { get; set; }
        public DateTime? Ultima_Actualizacion { get; set; }
    }
}
