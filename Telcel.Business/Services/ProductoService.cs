using Microsoft.Extensions.Logging;
using Telcel.Data.Repositories.Implementations;
using Telcel.Data.Repositories.Interfaces;
using Telcel.Domain.DTOs;
using Telcel.Domain.Entities;

namespace Telcel.Business.Services
{
    public class ProductoService
    {
        private readonly IProductoRepository _repository;
        private readonly ILogger<ProductoService> _logger;

        public ProductoService(IProductoRepository repository, ILogger<ProductoService> logger)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<(bool Exito, string Mensaje, string id)> CrearProductoAsync(Producto producto)
        {
            if (string.IsNullOrEmpty(producto.ID_ProductoCB))
                return (false, "Ingrese el Codigo de Barras del Producto ", "");
            if (string.IsNullOrEmpty(producto.Descripcion))
                return (false, "Ingrese la Descripcion del Producto ", "");
            if (producto.T_Producto < 0)
                return (false, "El Tipo de Producto Valido ", "");
            if (producto.ID_Proveedor < 0)
                return (false, "Seleccione un Proveedor válido ", "");
            if (producto.Precio_Compra < 0)
                return (false, "El Precio de Compra debe ser mayor a 0 ", "");
            if (producto.Precio_Venta < 0)
                return (false, "El Precio de Venta debe ser mayor a 0 ", "");
            if (producto.Precio_Venta <= producto.Precio_Compra)
                return (false, "El Precio de Venta debe ser mayor al Precio de Compra", "");
            if (producto.Stock_Max < 0)
                return (false, "El Stock Maximo debe ser mayor a 0 ", "");
            if (producto.Stock_Min < 0)
                return (false, "El Stock Minimo debe ser mayor a 0 ", "");
            if (producto.Stock_Max <= producto.Stock_Min)
                return (false, "El Stock Máximo debe ser mayor al Stock Mínimo", "");

            producto.Fecha_Registro = DateTime.UtcNow;
            producto.Activo = true;

            try
            {
                // Verificar duplicados
                bool existe = await _repository.ExisteIdProductoAsync(producto.ID_ProductoCB);
                if (existe)
                    return (false, "Ya existe un producto con ese Código de Barras", "");

                await _repository.CrearAsync(producto);

                return (true, "Producto creado exitosamente", producto.ID_ProductoCB);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear producto {ProductoId}", producto.ID_ProductoCB);
                return (false, $"Error al crear el producto: {ex.Message}", "");
            }
        }
        public async Task<(bool Exito, string Mensaje)> ActualizarAsync(Producto producto)
        {
            if (string.IsNullOrEmpty(producto.ID_ProductoCB))
                return (false, "Ingrese el Codigo de Barras del Producto ");
            if (string.IsNullOrEmpty(producto.Descripcion))
                return (false, "Ingrese la Descripcion del Producto ");
            if (producto.T_Producto < 0)
                return (false, "El Tipo de Producto Valido ");
            if (producto.ID_Proveedor < 0)
                return (false, "Seleccione un Proveedor válido ");
            if (producto.Precio_Compra < 0)
                return (false, "El Precio de Compra debe ser mayor a 0 ");
            if (producto.Precio_Venta < 0)
                return (false, "El Precio de Venta debe ser mayor a 0 ");
            if (producto.Precio_Venta <= producto.Precio_Compra)
                return (false, "El Precio de Venta debe ser mayor al Precio de Compra");
            if (producto.Stock_Max < 0)
                return (false, "El Stock Maximo debe ser mayor a 0 ");
            if (producto.Stock_Min < 0)
                return (false, "El Stock Minimo debe ser mayor a 0 ");
            if (producto.Stock_Max <= producto.Stock_Min)
                return (false, "El Stock Máximo debe ser mayor al Stock Mínimo");


            using var usuario = AutenticacionRepository.ObtenerUsuarioActual();
            try
            {
                bool existe = await _repository.ExisteIdProductoAsync(producto.ID_ProductoCB);
                if (!existe)
                    return (false, "No existe un producto con ese Código de Barras");

                producto.Fecha_Modificacion = DateTime.UtcNow;

                bool resultado = await _repository.ActualizarAsync(producto,usuario);

                if (resultado)
                {
                    _logger.LogInformation(@"Producto {ProductoId} actualizado exitosamente", producto.ID_ProductoCB);
                    return (true, "Producto actualizado exitosamente");
                }

                return (false, "No se pudo actualizar el producto");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar producto {ProductoId}", producto.ID_ProductoCB);
                return (false, $"Error al actualizar el producto: {ex.Message}");
            }
        }
        public async Task<(bool Exito, string Mensaje, string id)> EliminarAsync(Producto producto)
        {
            try
            {
                bool existe = await _repository.ExisteIdProductoAsync(producto.ID_ProductoCB);

                if (!existe)
                    return (false, "Este Código de Barras no existe", "");

                bool resultado = await _repository.DesactivarProductoAsync(producto.ID_ProductoCB);

                if (!resultado)
                    return (false, "No se pudo eliminar el producto", "");

                return (true, "Producto eliminado correctamente", producto.ID_ProductoCB);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar producto {ProductoId}", producto.ID_ProductoCB);
                return (false, $"Error al borrar el producto: {ex.Message}", "");
            }
        }

    }
}
