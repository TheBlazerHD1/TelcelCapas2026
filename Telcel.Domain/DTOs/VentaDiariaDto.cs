using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.DTOs
{
    public class VentaDiariaDto
    {
        public DateTime Fecha { get; set; }
        public int TotalVentas { get; set; }
        public decimal MontoTotal { get; set; }
        public int CelularesVendidos { get; set; }
        public int AccesoriosVendidos { get; set; }
        public string Sucursal { get; set; }
    }
}
