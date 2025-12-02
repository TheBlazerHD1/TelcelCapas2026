using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.DTOs
{
    public class MovimientoCelularDto
    {
        public int ID_Lote { get; set; }
        public string Codigo_Barras { get; set; }
        public string Producto { get; set; }          // Marca + Modelo
        public int CantidadEnviada { get; set; }
        public int CantidadRegistrada { get; set; }
        public int Pendientes { get; set; }
        public DateTime FechaEnvio { get; set; }
        public string Estado { get; set; }            // Enviado/Recibido
        public string AlmacenOrigen { get; set; }
        public string AlmacenDestino { get; set; }
        public string EmpleadoEnvia { get; set; }
    }
}
