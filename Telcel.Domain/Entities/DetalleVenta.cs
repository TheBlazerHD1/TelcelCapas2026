namespace Telcel.Domain.Entities
{
    public class DetalleVenta
    {
        public int ID_Detalle { get; set; }
        public int ID_Venta { get; set; }
        public int ID_ProductoCB { get; set; }
        public decimal Precio_Venta { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
    }
}
