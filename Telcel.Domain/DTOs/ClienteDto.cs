using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.DTOs
{
    public class ClienteDto
    {
        public int ID_C { get; set; }
        public string? NombreCompleto { get; set; }
        public int TotalCompras { get; set; }
        public decimal MontoTotal { get; set; }
        public DateTime UltimaCompra { get; set; }

        public List<string>? Telefonos { get; set; } = new();
        public List<string>? Correos { get; set; } = new();
    }
}
