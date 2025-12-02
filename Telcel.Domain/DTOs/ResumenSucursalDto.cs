using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.DTOs
{
    public class ResumenSucursalDto
    {
        public string Sucursal { get; set; }
        public int TotalVentas { get; set; }
        public decimal MontoTotal { get; set; }
        public int ProductosVendidos { get; set; }
        public decimal PromedioVenta { get; set; }
    }
}
