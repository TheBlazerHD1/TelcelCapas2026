using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.DTOs
{
    public class ProductoVentaDto
    {
        public string ID_ProductoCB { get; set; }
        public string Descripcion { get; set; }
        public decimal PrecioVenta { get; set; }
        public int StockDisponible { get; set; }
        public string Tipo { get; set; }  // "Celular" o "Accesorio"
    }
}
