using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.DTOs
{
    public class ProductoMasVendidoDto
    {
        public string Producto { get; set; }
        public string Tipo { get; set; }
        public int CantidadVendida { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal Ganancia { get; set; }
    }
}
