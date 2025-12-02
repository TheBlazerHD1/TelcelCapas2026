using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.Entities
{
    public class DetalleCelular
    {
        public int ID_Detalle { get; set; }
        public long IMEI { get; set; }
        public string Codigo_Barras { get; set; }
        public int ID_Venta { get; set; }
        public decimal Precio_Compra { get; set; }
        public decimal Precio_Venta { get; set; }
        public DateTime? Fecha_Venta { get; set; }

    }
}
