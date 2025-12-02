using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.DTOs
{
    public class HistorialMovimientoDto
    {
        public DateTime Fecha { get; set; }
        public string TipoMovimiento { get; set; }    // Entrada/Salida/Transferencia
        public string Producto { get; set; }
        public int Cantidad { get; set; }
        public string AlmacenOrigen { get; set; }
        public string AlmacenDestino { get; set; }
        public string Usuario { get; set; }
    }
}
