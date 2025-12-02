using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.DTOs
{
    public class MovimientoAccesorioDto
    {
        public int ID_Lote { get; set; }
        public string ID_ProductoCB { get; set; }
        public string Descripcion { get; set; }
        public int CantidadEnviada { get; set; }
        public int CantidadRegistrada { get; set; }
        public int Pendientes { get; set; }
        public DateTime FechaEnvio { get; set; }
        public string Estado { get; set; }
        public string AlmacenOrigen { get; set; }
        public string AlmacenDestino { get; set; }
    }
}
