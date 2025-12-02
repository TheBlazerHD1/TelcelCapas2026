using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.DTOs
{
    public class ProductoDetallado
    {
        public string ID_ProductoCB { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio_Compra { get; set; }
        public decimal Precio_Venta { get; set; }
        public int Stock_Min { get; set; }
        public int Stock_Max { get; set; }
        public string TipoProducto { get; set; }      
        public string NombreProveedor { get; set; }   
        public int StockActual { get; set; }         
        public string EstadoStock { get; set; }       // BAJO/NORMAL/ALTO
        public DateTime Fecha_Registro { get; set; }
    }
}
