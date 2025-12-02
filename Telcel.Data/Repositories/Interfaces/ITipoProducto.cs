using System;
using System.Collections.Generic;
using System.Text;
using Telcel.Domain.Entities;

namespace Telcel.Data.Repositories.Interfaces
{
    public interface ITipoProducto
    {

        Task<IEnumerable<string>> ObtenerTiposProductoAsync();
        Task<TipoProducto?> ObtenerPorIdAsync(int id);


        Task<int> CrearTipoProductoAsync(TipoProducto tipoProducto);
        Task<bool> ActualizarTipo(TipoProducto tipo);
        Task<bool> DesactivarTipo(int id);
        Task<bool> ActivarTipo(int id);

    }
}
