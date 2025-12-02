using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.Entities
{
    public class Cliente
    {
        public int ID_C { get; set; }

        public string Nombre { get; set; } = null!; // obligatorio

        public string? Ap_P { get; set; }
        public string? Ap_M { get; set; }
        public string? RFC { get; set; }
        public string? CURP { get; set; }
        public string? Calle { get; set; }
        public string? Num { get; set; }
        public string? Colonia { get; set; }
        public string? Municipio { get; set; }
        public string? Estado { get; set; }
        public string? CP { get; set; }

        public DateTime Fecha_Registro { get; set; }
        public bool Activo { get; set; }

        public DateTime? FechaModificacion { get; set; }
        public string? UsuarioModificacion { get; set; }


    }

}
