using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.Entities
{
    public class MovimientoLoteCelular
    {
        public int ID_Lote { get; set; }
        public string Codigo_Barras { get; set; }
        public int Cantidad { get; set; }
        public int ID_Almacen_Origen { get; set; }
        public int ID_Almacen_Destino { get; set; }
        public DateTime? Fecha_Envio { get; set; }
        public DateTime? Fecha_Recepcion { get; set; }
        public string Estado { get; set; }
        public int? ID_Usuraio_Envio { get; set; }
        public int? ID_Usuario_Recepcion { get; set; }
        public string Observaciones { get; set; }
    }
}
