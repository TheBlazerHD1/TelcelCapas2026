using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.Entities
{
    public class Venta
    {
        public int ID_Venta { get; set; }
        public string Folio { get; set; }
        public DateTime? Fecha { get; set; }
        public decimal Subtotal { get; set; }
        public decimal IVA { get; set; }
        public int ID_C { get; set; }
        public int ID_Emp { get; set; }
        public int ID_Sucursal { get; set; }
        public string Estado { get; set; }
        public decimal Total { get; set; }
    }
}
