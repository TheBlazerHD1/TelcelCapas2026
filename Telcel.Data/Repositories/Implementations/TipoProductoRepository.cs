using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System.Data;
using Telcel.Data.Repositories.Interfaces;
using Telcel.Domain.Entities;

namespace Telcel.Data.Repositories.Implementations
{
    public class TipoProductoRepository : ITipoProducto
    {
        private readonly string _connectionString;
        private readonly ILogger<ProductoRepository> _logger;

        public TipoProductoRepository(string connectionString, ILogger<ProductoRepository> logger)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        //Crear un nuevo Tipo de Producto
        public async Task<int> CrearTipoProductoAsync(TipoProducto tipoProducto)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("" +
                    "insert into Tipo_Producto (Nombre_Tipo, Descripcion) " +
                    "values (@Nombre_Tipo, @Descripcion); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);", connection);

                command.Parameters.AddWithValue("@Nombre_Tipo", tipoProducto.Nombre_tipo);
                command.Parameters.AddWithValue("@Descripcion",
                    tipoProducto.Descripcion ?? (object)DBNull.Value);

                await connection.OpenAsync();
                int nuevoID = (int)await command.ExecuteScalarAsync();

                return nuevoID;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al Crear el tipo de producto");
                throw;
            }
        }
        //Actualizar tipo de producto
        public Task<bool> ActualizarTipo(TipoProducto tipo)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("" +
                    "UPDATE Tipo_Producto SET Nombre_Tipo = @Nombre_Tipo, Descripcion = @Descripcion " +
                    "WHERE ID_Tipo = @ID;", connection);

                command.Parameters.Add("@ID", SqlDbType.Int).Value = tipo.ID_Tipo;
                command.Parameters.Add("@Nombre_Tipo", SqlDbType.NVarChar, 100).Value = tipo.Nombre_tipo;
                command.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 250).Value =
                    (object?)tipo.Descripcion ?? DBNull.Value;

                connection.Open();
                int filasAfectadas = command.ExecuteNonQuery();

                return Task.FromResult(filasAfectadas > 0);

            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al actualizar el tipo de producto");
                throw;
            }

        }
        //Reactivar tipo de producto
        public async Task<bool> ActivarTipo(int id)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("" +
                    "UPDATE Tipo_Producto SET Activo = 1 WHERE ID_Tipo = @ID;", connection);

                command.Parameters.Add("@ID", SqlDbType.Int).Value = id;

                await connection.OpenAsync();
                int filasAfectadas = await command.ExecuteNonQueryAsync();
                return filasAfectadas > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al borrar el tipo de producto");
                throw;
            }
        }
        // Desactivar tipo de producto
        public async Task<bool> DesactivarTipo(int id)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("" +
                    "UPDATE Tipo_Producto SET Activo = 0 WHERE ID_Tipo = @ID;", connection);

                command.Parameters.Add("@ID", SqlDbType.Int).Value = id;

                await connection.OpenAsync();
                int filasAfectadas = await command.ExecuteNonQueryAsync();
                return filasAfectadas > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al desactivar el tipo de producto");
                throw;
            }
        }
        // Obtener tipo de producto por ID 
        public async Task<TipoProducto?> ObtenerPorIdAsync(int id)
        {
            try
            {
                using var conection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("select Nombre_Tipo from Tipo_Producto where Id_Tipo = @Id_Tipo", conection);
                command.Parameters.AddWithValue("@Id_Tipo", id);

                await conection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                    return MapearTipos(reader);

                return null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al obtener el tipo de producto");
                throw;
            }


        }
        // Obtener todos los nombres de tipos de productos (Uso en ComboBox)
        public async Task<IEnumerable<string>> ObtenerTiposProductoAsync()
        {
            try
            {
                var tipos = new List<string>();
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("select Nombre_Tipo from Tipo_Producto", connection);
                command.CommandType = System.Data.CommandType.Text;

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    tipos.Add(reader.GetString(0));
                }
                return tipos;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al obtener todos los tipos de productos");
                throw;
            }

        }
        private TipoProducto MapearTipos(SqlDataReader reader)
        {
            return new TipoProducto
            {
                ID_Tipo = reader.GetInt32(reader.GetOrdinal("ID_Tipo")),
                Nombre_tipo = reader.GetString(reader.GetOrdinal("Nombre_Tipo")),
                Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion"))
                ? null : reader.GetString(reader.GetOrdinal("Descripcion")),
                Activo = reader.GetBoolean(reader.GetOrdinal("Activo"))
            };
        }

    }
}
