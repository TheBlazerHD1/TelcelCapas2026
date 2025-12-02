using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.Entities
{
    public class Producto
    {
        public string ID_ProductoCB { get; set; }
        public int T_Producto { get; set; }
        public decimal Precio_Compra { get; set; }
        public decimal Precio_Venta { get; set; }
        public string Descripcion { get; set; }
        public int Stock_Min { get; set; }
        public int Stock_Max { get; set; }
        public int ID_Proveedor { get; set; }
        public DateTime? Fecha_Registro { get; set; }
        public bool Activo { get; set; }
        public DateTime? Fecha_Modificacion { get; set; }
        public string Usuario_Modificacion { get; set; }
    }
}
