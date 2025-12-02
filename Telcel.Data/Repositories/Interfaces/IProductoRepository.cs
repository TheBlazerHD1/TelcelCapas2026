using System;
using System.Collections.Generic;
using System.Text;
using Telcel.Domain.DTOs;
using Telcel.Domain.Entities;

namespace Telcel.Data.Repositories.Interfaces
{
    public interface IProductoRepository
    {
        // Métodos de consulta
        Task<IEnumerable<Producto>> ObtenerTodosAsync();
        Task<Producto?> ObtenerPorIdAsync(string id);
        Task<ProductoDetallado?> BuscarPorCodigoAsync(string codigo, int idAlmacen);
        Task<IEnumerable<ProductoDetallado>> ObtenerProductosDetalladosAsync(int idAlmacen);
        Task<IEnumerable<ProductoDetallado>> ObtenerProductosStockBajoAsync(int idAlmacen = 1);
        // Métodos de validación
        Task<bool> ExisteIdProductoAsync(string idProducto);

        // Métodos CRUD
        Task<string> CrearAsync(Producto producto);
        Task<bool> ActualizarAsync(Producto producto, string usuario);
        Task<bool> ActivarProductoAsync(string id, string usuario);
        Task<bool> DesactivarProductoAsync(string id, string usuario);

        // Métodos de inventario
        Task AumentarStockAsync(int idAlmacen, string idProducto, int cantidad);
    }
}
