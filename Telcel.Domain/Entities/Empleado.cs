using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.Entities
{
    public class Empleado
    {
        public int ID_Emp { get; set; }
        public string NombreEmp { get; set; }
        public string NombreUsuario { get; set; }
        public string Password { get; set; }
        public string RFC { get; set; }
        public int ID_Sucursal { get; set; }
        public int ID_TipoEmpleado { get; set; }
        public DateTime? Fecha_Contratacion { get; set; }
        public DateTime? Ultimo_Acceso  { get; set; }
        public bool Activo { get; set; }  
        public DateTime? Fecha_Modificacion{ get; set; }
        public string Usuario_Modificacion { get; set; }
    }
}
