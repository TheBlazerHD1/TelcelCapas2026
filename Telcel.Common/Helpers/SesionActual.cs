using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Common.Helpers
{
    public class SesionActual
    {
        public static int IdEmpleado { get; set; }
        public static string NombreUsuario { get; set; }
        public static string TipoEmpleado { get; set; }
        public static DateTime FechaLogin { get; set; }
        public static string IP { get; set; }

        public static bool EstaAutenticado => !string.IsNullOrEmpty(NombreUsuario);


        public static void IniciarSesion(int idEmpleado, string nombreUsuario, string tipoEmpleado, string ip)
        {
            IdEmpleado = idEmpleado;
            NombreUsuario = nombreUsuario;
            TipoEmpleado = tipoEmpleado;
            FechaLogin = DateTime.Now;
            IP = ip;
        }

        public static void CerrarSesion()
        {
            IdEmpleado = 0;
            NombreUsuario = null;
            TipoEmpleado = null;
            FechaLogin = DateTime.MinValue;
            IP = null;
        }
    }
}
