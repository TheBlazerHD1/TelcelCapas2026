using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.DTOs
{
    public class VentaDetallada
    {
        public int ID_Venta { get; set; }
        public string Folio { get; set; }
        public DateTime Fecha { get; set; }
        public string NombreCliente { get; set; }     
        public string Sucursal { get; set; }          
        public string NombreEmpleado { get; set; }    
        public decimal Subtotal { get; set; }
        public decimal IVA { get; set; }
        public decimal Total { get; set; }
        public int CantidadProductos { get; set; }
    }
}
