using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Data;
using Telcel.Data.Repositories.Interfaces;
using Telcel.Domain.Entities;
using Telcel.Domain.DTOs;

namespace Telcel.Data.Repositories.Implementations
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly string _connectionString;
        private readonly ILogger<ProductoRepository> _logger;

        public ProductoRepository(string connectionString, ILogger<ProductoRepository> logger)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        #region Consultas
        /// Obtiene todos los productos activos
        public async Task<IEnumerable<Producto>> ObtenerTodosAsync(){
            try
            {
                var productos = new List<Producto>();

                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"
                    SELECT ID_ProductoCB, T_Producto, Precio_Compra, Precio_Venta, 
                           Descripcion, Stock_Min, Stock_Max, ID_Proveedor, 
                           Fecha_Registro, Activo, Fecha_Modificacion, Usuario_Modificacion
                    FROM Producto 
                    WHERE Activo = 1 
                    ORDER BY Descripcion", connection);

                command.CommandType = CommandType.Text;

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    productos.Add(MapearProducto(reader));
                }

                return productos;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al obtener todos los productos");
                throw;
            }
        }
        /// Obtiene un producto por su ID
        public async Task<Producto?> ObtenerPorIdAsync(string id){
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"
                    SELECT ID_ProductoCB, T_Producto, Precio_Compra, Precio_Venta, 
                           Descripcion, Stock_Min, Stock_Max, ID_Proveedor, 
                           Fecha_Registro, Activo, Fecha_Modificacion, Usuario_Modificacion
                    FROM Producto 
                    WHERE ID_ProductoCB = @ID AND Activo = 1", connection);

                command.Parameters.Add("@ID", SqlDbType.NVarChar, 50).Value = id;

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                    return MapearProducto(reader);

                return null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al obtener producto {ProductoId}", id);
                throw;
            }
        }
        /// Busca un producto o celular por código 
        public async Task<ProductoDetallado?> BuscarPorCodigoAsync(string codigo, int idAlmacen){
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("SP_Busqueda", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@Codigo", SqlDbType.NVarChar, 50).Value = codigo;
                command.Parameters.Add("@IdAlmacen", SqlDbType.Int).Value = idAlmacen;

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new ProductoDetallado
                    {
                        ID_ProductoCB = reader.GetString(reader.GetOrdinal("ID_Producto")),
                        Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                        TipoProducto = reader.GetString(reader.GetOrdinal("Tipo_Producto")),
                        NombreProveedor = reader.GetString(reader.GetOrdinal("Proveedor")),
                        StockActual = reader.GetInt32(reader.GetOrdinal("Stock_Actual")),
                        Stock_Max = reader.GetInt32(reader.GetOrdinal("Stock_Maximo")),
                        Precio_Compra = reader.GetDecimal(reader.GetOrdinal("Precio_Compra")),
                        Precio_Venta = reader.GetDecimal(reader.GetOrdinal("Precio_Venta")),
                        EstadoStock = "NORMAL"
                    };
                }

                return null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al buscar producto/celular {Codigo}", codigo);
                throw;
            }
        }
        /// Obtiene productos con información completa 
        public async Task<IEnumerable<ProductoDetallado>> ObtenerProductosDetalladosAsync(int idAlmacen){
            try
            {
                var productos = new List<ProductoDetallado>();

                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_ObtenerProductosConStock", connection);
                command.CommandType = CommandType.StoredProcedure; 

                command.Parameters.Add("@IdAlmacen", SqlDbType.Int).Value = idAlmacen;

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    productos.Add(MapearProductoDetallado(reader));
                }

                return productos;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al obtener productos detallados");
                throw;
            }
        }
        /// Obtiene productos con stock bajo
        public async Task<IEnumerable<ProductoDetallado>> ObtenerProductosStockBajoAsync(int idAlmacen){
            try
            {
                var productos = new List<ProductoDetallado>();

                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"
                    SELECT 
                        P.ID_ProductoCB,
                        P.Descripcion,
                        P.Precio_Compra,
                        P.Precio_Venta,
                        P.Stock_Min,
                        P.Stock_Max,
                        TP.Nombre_Tipo AS TipoProducto,
                        PR.Razon_Social AS NombreProveedor,
                        ISNULL(IP.Cantidad, 0) AS StockActual,
                        P.Fecha_Registro,
                        'BAJO' AS EstadoStock
                    FROM Producto P
                    INNER JOIN Tipo_Producto TP ON P.T_Producto = TP.ID_Tipo
                    INNER JOIN Proveedores PR ON P.ID_Proveedor = PR.ID_Proveedor
                    LEFT JOIN Inventario_Producto IP ON P.ID_ProductoCB = IP.ID_ProductoCB 
                          AND IP.ID_Almacen = @IdAlmacen
                    WHERE P.Activo = 1 
                      AND ISNULL(IP.Cantidad, 0) <= P.Stock_Min
                    ORDER BY StockActual ASC", connection);

                command.Parameters.Add("@IdAlmacen", SqlDbType.Int).Value = idAlmacen;

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    productos.Add(MapearProductoDetallado(reader));
                }

                return productos;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al obtener productos con stock bajo");
                throw;
            }
        }
        /// Verifica si existe un producto por su ID
        public async Task<bool> ExisteIdProductoAsync(string idProducto)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(
                    "SELECT COUNT(*) FROM Producto WHERE ID_ProductoCB = @ID", connection);

                command.Parameters.Add("@ID", SqlDbType.NVarChar, 50).Value = idProducto;

                await connection.OpenAsync();
                int count = (int)await command.ExecuteScalarAsync();

                return count > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al verificar existencia del producto {ProductoId}", idProducto);
                throw;
            }
        }
        #endregion

        #region CRUD
        /// Crea un nuevo producto usando sp_InsertarProducto existente
        public async Task<string> CrearAsync(Producto producto){
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_InsertarProducto", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@ID_ProductoCB", SqlDbType.NVarChar, 50).Value = producto.ID_ProductoCB;
                command.Parameters.Add("@T_Producto", SqlDbType.Int).Value = producto.T_Producto;
                command.Parameters.Add("@Precio_Compra", SqlDbType.Decimal).Value = producto.Precio_Compra;
                command.Parameters.Add("@Precio_Venta", SqlDbType.Decimal).Value = producto.Precio_Venta;
                command.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 255).Value = producto.Descripcion;
                command.Parameters.Add("@Stock_Min", SqlDbType.Int).Value = producto.Stock_Min;
                command.Parameters.Add("@Stock_Max", SqlDbType.Int).Value = producto.Stock_Max;
                command.Parameters.Add("@ID_Proveedor", SqlDbType.Int).Value = producto.ID_Proveedor;

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();

                return producto.ID_ProductoCB;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al crear producto {ProductoId}", producto.ID_ProductoCB);
                throw;
            }
        }
        /// Actualiza un producto existente
        public async Task<bool> ActualizarAsync(Producto producto, string usuario)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_ActualizarProducto", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@ID_ProductoCB", SqlDbType.NVarChar, 50).Value = producto.ID_ProductoCB;
                command.Parameters.Add("@T_Producto", SqlDbType.Int).Value = producto.T_Producto;
                command.Parameters.Add("@Precio_Compra", SqlDbType.Decimal).Value = producto.Precio_Compra;
                command.Parameters.Add("@Precio_Venta", SqlDbType.Decimal).Value = producto.Precio_Venta;
                command.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 255).Value = producto.Descripcion;
                command.Parameters.Add("@Stock_Min", SqlDbType.Int).Value = producto.Stock_Min;
                command.Parameters.Add("@Stock_Max", SqlDbType.Int).Value = producto.Stock_Max;
                command.Parameters.Add("@ID_Proveedor", SqlDbType.Int).Value = producto.ID_Proveedor;
                command.Parameters.Add("@Usuario_Modificacion", SqlDbType.NVarChar, 50).Value = usuario;

                await connection.OpenAsync();
                int filas = await command.ExecuteNonQueryAsync();

                return filas > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al actualizar producto {ProductoId}", producto.ID_ProductoCB);
                throw;
            }
        }
        //Reactiva un producto desactivado
        public async Task<bool> ActivarProductoAsync(string id,string usuario){
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_ReactivarProducto", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@ID_ProductoCB", SqlDbType.NVarChar, 50).Value = id;
                command.Parameters.Add("@Usuario_Modificacion", SqlDbType.NVarChar, 50).Value = usuario;

                await connection.OpenAsync();
                int filas = await command.ExecuteNonQueryAsync();

                return filas > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al Reactivar producto {ProductoId}", id);
                throw;
            }
        }
        /// Elimina (desactiva) un producto
        public async Task<bool> DesactivarProductoAsync(string id,string usuario){
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_SoftDeleteProducto", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@ID_ProductoCB", SqlDbType.NVarChar, 50).Value = id;
                command.Parameters.Add("@Usuario_Modificacion", SqlDbType.NVarChar, 50).Value = usuario;

                await connection.OpenAsync();
                int filas = await command.ExecuteNonQueryAsync();

                return filas > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al desactvivar producto {ProductoId}", id);
                throw;
            }
        }
        /// Aumenta el stock de un producto en un almacén usando AgregarStockProducto existente
        public async Task AumentarStockAsync(int idAlmacen, string idProducto, int cantidad){
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("AgregarStockProducto", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@ID_Almacen", SqlDbType.Int).Value = idAlmacen;
                command.Parameters.Add("@ID_ProductoCB", SqlDbType.NVarChar, 50).Value = idProducto;
                command.Parameters.Add("@Cantidad", SqlDbType.Int).Value = cantidad;

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al aumentar stock del producto {ProductoId}", idProducto);
                throw;
            }
        }
        #endregion

        #region Mapeos
        /// Mapea un SqlDataReader a un objeto Producto
        private Producto MapearProducto(SqlDataReader reader){
            return new Producto
            {
                ID_ProductoCB = reader.GetString(reader.GetOrdinal("ID_ProductoCB")),
                T_Producto = reader.GetInt32(reader.GetOrdinal("T_Producto")),
                Precio_Compra = reader.GetDecimal(reader.GetOrdinal("Precio_Compra")),
                Precio_Venta = reader.GetDecimal(reader.GetOrdinal("Precio_Venta")),
                Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                Stock_Min = reader.GetInt32(reader.GetOrdinal("Stock_Min")),
                Stock_Max = reader.GetInt32(reader.GetOrdinal("Stock_Max")),
                ID_Proveedor = reader.GetInt32(reader.GetOrdinal("ID_Proveedor")),
                Fecha_Registro = reader.GetDateTime(reader.GetOrdinal("Fecha_Registro")),
                Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
                Fecha_Modificacion = reader.IsDBNull(reader.GetOrdinal("Fecha_Modificacion"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("Fecha_Modificacion")),
                Usuario_Modificacion = reader.IsDBNull(reader.GetOrdinal("Usuario_Modificacion"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Usuario_Modificacion"))
            };
        }
        /// Mapea un SqlDataReader a un objeto ProductoDetallado
        private ProductoDetallado MapearProductoDetallado(SqlDataReader reader){
            return new ProductoDetallado
            {
                ID_ProductoCB = reader.GetString(reader.GetOrdinal("ID_ProductoCB")),
                Descripcion = reader.GetString(reader.GetOrdinal("Descripcion")),
                Precio_Compra = reader.GetDecimal(reader.GetOrdinal("Precio_Compra")),
                Precio_Venta = reader.GetDecimal(reader.GetOrdinal("Precio_Venta")),
                Stock_Min = reader.GetInt32(reader.GetOrdinal("Stock_Min")),
                Stock_Max = reader.GetInt32(reader.GetOrdinal("Stock_Max")),
                TipoProducto = reader.GetString(reader.GetOrdinal("TipoProducto")),
                NombreProveedor = reader.GetString(reader.GetOrdinal("NombreProveedor")),
                StockActual = reader.GetInt32(reader.GetOrdinal("StockActual")),
                Fecha_Registro = reader.GetDateTime(reader.GetOrdinal("Fecha_Registro")),
                EstadoStock = reader.GetString(reader.GetOrdinal("EstadoStock"))
            };
        }
        #endregion

    }
}