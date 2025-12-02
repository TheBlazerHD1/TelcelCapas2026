using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.DTOs
{
    public class DetalleVentaDto
    {
        public int ID_Detalle { get; set; }
        public string Producto { get; set; }
        public string Tipo { get; set; }              // "Celular" o "Accesorio"
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public string IMEI { get; set; }              // Solo para celulares
    }
}
