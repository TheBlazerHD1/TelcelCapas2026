using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.DTOs
{
    public class CelularDetallado
    {
        public string Codigo_Barras { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Capacidad { get; set; }
        public string Color { get; set; }
        public decimal Precio_Compra { get; set; }
        public decimal Precio_Venta { get; set; }
        public int StockActual { get; set; }          
        public string NombreAlmacen { get; set; }     
        public string EstadoStock { get; set; }
    }
}
