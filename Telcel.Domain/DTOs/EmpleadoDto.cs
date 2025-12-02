using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.DTOs
{
    public class EmpleadoDto
    {
        public int ID_Emp { get; set; }
        public string NombreEmp { get; set; }
        public string Nombre_Usuario { get; set; }
        public string RFC { get; set; }
        public string Sucursal { get; set; }          
        public string TipoEmpleado { get; set; }      
        public bool Activo { get; set; }
    }
}
