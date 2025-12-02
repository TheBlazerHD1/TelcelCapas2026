using System;
using System.Collections.Generic;
using System.Text;

namespace Telcel.Domain.Enums
{
    public enum EstadoVenta
    {
        Pendiente,
        Completada,
        Cancelada
    }

    public enum EstadoMovimiento
    {
        Pendiente,
        EnTransito,
        Recibido,
        Cancelado
    }

    public enum TipoEmpleado
    {
        Administrador = 1,
        Gerente = 2,
        Vendedor = 3
    }

    public enum EstadoStock
    {
        Bajo,
        Normal,
        Alto,
        SinStock
    }

   

    public enum MetodoPago
    {
        Efectivo,
        TarjetaDebito,
        TarjetaCredito,
        Transferencia
    }
}
