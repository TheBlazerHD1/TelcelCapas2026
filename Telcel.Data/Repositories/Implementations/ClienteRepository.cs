using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Telcel.Data.Repositories.Interfaces;
using Telcel.Domain.DTOs;
using Telcel.Domain.Entities;

namespace Telcel.Data.Repositories.Implementations
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly string _connectionString;
        private readonly ILogger<ClienteRepository> _logger;

        public ClienteRepository(string connectionString, ILogger<ClienteRepository> logger)  
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        #region CRUD

        public async Task<int> CrearAsync(Cliente cliente)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_InsertarCliente", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                command.Parameters.AddWithValue("@Ap_P", cliente.Ap_P ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Ap_M", cliente.Ap_M ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@RFC", cliente.RFC ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@CURP", cliente.CURP ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Calle", cliente.Calle ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Num", cliente.Num ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Colonia", cliente.Colonia ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Municipio", cliente.Municipio ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Estado", cliente.Estado ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@CP", cliente.CP ?? (object)DBNull.Value);

                await connection.OpenAsync();
                int nuevoId = (int)await command.ExecuteScalarAsync();

                return nuevoId;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al crear Cliente");
                throw;
            }
        }

        public async Task<bool> ActualizarAsync(Cliente cliente)  
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_ActualizarCliente", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@ID_C", cliente.ID_C);
                command.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                command.Parameters.AddWithValue("@Ap_P", cliente.Ap_P ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Ap_M", cliente.Ap_M ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@RFC", cliente.RFC ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@CURP", cliente.CURP ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Calle", cliente.Calle ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Num", cliente.Num ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Colonia", cliente.Colonia ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Municipio", cliente.Municipio ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Estado", cliente.Estado ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@CP", cliente.CP ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@UsuarioModificacion", cliente.UsuarioModificacion ?? (object)DBNull.Value);

                await connection.OpenAsync();
                int filas = await command.ExecuteNonQueryAsync();

                return filas > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al actualizar Cliente {ClienteId}", cliente.ID_C);
                throw;
            }
        }

        public async Task<bool> DesactivarAsync(int id)  
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_EliminarCliente", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@ID_C", id);

                await connection.OpenAsync();
                int filas = await command.ExecuteNonQueryAsync();

                return filas > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al desactivar Cliente {ClienteId}", id);
                throw;
            }
        }

        public async Task<bool> ActivarAsync(int id)  
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_ReActivarCliente", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@ID_C", id);

                await connection.OpenAsync();
                int filas = await command.ExecuteNonQueryAsync();

                return filas > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al reactivar Cliente {ClienteId}", id);
                throw;
            }
        }

        #endregion

        #region Consultas

        public async Task<IEnumerable<Cliente>> ObtenerTodosAsync()
        {
            try
            {
                var clientes = new List<Cliente>();

                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"
                    SELECT ID_C, Nombre, Ap_P, Ap_M, RFC, CURP, Calle, Num, 
                           Colonia, Municipio, Estado, CP, Fecha_Registro, 
                           Activo, FechaModificacion, UsuarioModificacion
                    FROM Cliente
                    WHERE Activo = 1
                    ORDER BY Nombre", connection);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    clientes.Add(MapearCliente(reader));
                }

                return clientes;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al obtener clientes");
                throw;
            }
        }

        public async Task<Cliente?> ObtenerPorIdAsync(int id)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"
                    SELECT ID_C, Nombre, Ap_P, Ap_M, RFC, CURP, Calle, Num, 
                           Colonia, Municipio, Estado, CP, Fecha_Registro, 
                           Activo, FechaModificacion, UsuarioModificacion
                    FROM Cliente
                    WHERE ID_C = @ID", connection);

                command.Parameters.AddWithValue("@ID", id);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapearCliente(reader);
                }

                return null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al obtener cliente {ClienteId}", id);
                throw;
            }
        }

        public async Task<ClienteDto?> ObtenerClienteDetalladoAsync(int id)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"
                    SELECT 
                        C.ID_C,
                        CONCAT(C.Nombre, ' ', ISNULL(C.Ap_P, ''), ' ', ISNULL(C.Ap_M, '')) AS NombreCompleto,
                        COUNT(V.ID_Venta) AS TotalCompras,
                        ISNULL(SUM(V.Total), 0) AS MontoTotal,
                        MAX(V.Fecha) AS UltimaCompra
                    FROM Cliente C
                    LEFT JOIN Ventas V ON C.ID_C = V.ID_C AND V.Estado = 'Completada'
                    WHERE C.ID_C = @ID
                    GROUP BY C.ID_C, C.Nombre, C.Ap_P, C.Ap_M", connection);

                command.Parameters.AddWithValue("@ID", id);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    var cliente = MapearClienteDto(reader);

                    // Cerrar el reader antes de hacer otras consultas
                    await reader.CloseAsync();

                    // Obtener teléfonos y correos
                    cliente.Telefonos = await ObtenerTelefonosAsync(id);
                    cliente.Correos = await ObtenerCorreosAsync(id);

                    return cliente;
                }

                return null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al obtener cliente detallado {ClienteId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<ClienteDto>> ObtenerClientesConComprasAsync()
        {
            try
            {
                var clientes = new List<ClienteDto>();

                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"
                    SELECT 
                        C.ID_C,
                        CONCAT(C.Nombre, ' ', ISNULL(C.Ap_P, ''), ' ', ISNULL(C.Ap_M, '')) AS NombreCompleto,
                        COUNT(V.ID_Venta) AS TotalCompras,
                        ISNULL(SUM(V.Total), 0) AS MontoTotal,
                        MAX(V.Fecha) AS UltimaCompra
                    FROM Cliente C
                    INNER JOIN Ventas V ON C.ID_C = V.ID_C
                    WHERE C.Activo = 1 AND V.Estado = 'Completada'
                    GROUP BY C.ID_C, C.Nombre, C.Ap_P, C.Ap_M
                    HAVING COUNT(V.ID_Venta) > 0
                    ORDER BY TotalCompras DESC", connection);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    clientes.Add(MapearClienteDto(reader));
                }

                return clientes;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al obtener clientes con compras");
                throw;
            }
        }

        #endregion

        #region Búsquedas y Validaciones

        public async Task<Cliente?> BuscarPorRFCAsync(string rfc)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"
                    SELECT ID_C, Nombre, Ap_P, Ap_M, RFC, CURP, Calle, Num, 
                           Colonia, Municipio, Estado, CP, Fecha_Registro, 
                           Activo, FechaModificacion, UsuarioModificacion
                    FROM Cliente
                    WHERE RFC = @RFC AND Activo = 1", connection);

                command.Parameters.Add("@RFC", SqlDbType.NVarChar, 13).Value = rfc;

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapearCliente(reader);
                }

                return null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al buscar cliente por RFC {RFC}", rfc);
                throw;
            }
        }

        public async Task<Cliente?> BuscarPorCURPAsync(string curp)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"
                    SELECT ID_C, Nombre, Ap_P, Ap_M, RFC, CURP, Calle, Num, 
                           Colonia, Municipio, Estado, CP, Fecha_Registro, 
                           Activo, FechaModificacion, UsuarioModificacion
                    FROM Cliente
                    WHERE CURP = @CURP AND Activo = 1", connection);

                command.Parameters.Add("@CURP", SqlDbType.NVarChar, 18).Value = curp;

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapearCliente(reader);
                }

                return null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al buscar cliente por CURP {CURP}", curp);
                throw;
            }
        }

        public async Task<bool> ExisteRFCAsync(string rfc)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"
                    SELECT COUNT(1)
                    FROM Cliente
                    WHERE RFC = @RFC AND Activo = 1", connection);

                command.Parameters.Add("@RFC", SqlDbType.NVarChar, 13).Value = rfc;

                await connection.OpenAsync();
                int existe = (int)await command.ExecuteScalarAsync();

                return existe > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al validar existencia de RFC {RFC}", rfc);
                throw;
            }
        }

        public async Task<bool> ExisteCURPAsync(string curp)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"
                    SELECT COUNT(1)
                    FROM Cliente
                    WHERE CURP = @CURP AND Activo = 1", connection);

                command.Parameters.Add("@CURP", SqlDbType.NVarChar, 18).Value = curp;

                await connection.OpenAsync();
                int existe = (int)await command.ExecuteScalarAsync();

                return existe > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al validar existencia de CURP {CURP}", curp);
                throw;
            }
        }

        #endregion

        #region Teléfonos y Correos

        public async Task<bool> AgregarTelefonoAsync(int idCliente, string telefono)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_InsertarTelefonoCliente", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@ID_C", idCliente);
                command.Parameters.AddWithValue("@Telefono", telefono);

                await connection.OpenAsync();
                int filas = await command.ExecuteNonQueryAsync();

                return filas > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al agregar teléfono {Telefono} al cliente {ClienteId}", telefono, idCliente);
                throw;
            }
        }

        public async Task<bool> AgregarCorreoAsync(int idCliente, string correo)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_InsertarCorreoCliente", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@ID_C", idCliente);
                command.Parameters.AddWithValue("@Correo", correo);

                await connection.OpenAsync();
                int filas = await command.ExecuteNonQueryAsync();

                return filas > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al agregar correo {Correo} al cliente {ClienteId}", correo, idCliente);
                throw;
            }
        }

        public async Task<List<string>> ObtenerTelefonosAsync(int idCliente)
        {
            try
            {
                var telefonos = new List<string>();

                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"
                    SELECT Telefono
                    FROM Clientes_Telefonos
                    WHERE ID_C = @ID_C", connection);

                command.Parameters.AddWithValue("@ID_C", idCliente);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    telefonos.Add(reader.GetString(0));
                }

                return telefonos;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al obtener teléfonos del cliente {ClienteId}", idCliente);
                throw;
            }
        }

        public async Task<List<string>> ObtenerCorreosAsync(int idCliente)
        {
            try
            {
                var correos = new List<string>();

                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand(@"
                    SELECT Correo
                    FROM Clientes_Correo
                    WHERE ID_C = @ID_C", connection);

                command.Parameters.AddWithValue("@ID_C", idCliente);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    correos.Add(reader.GetString(0));
                }

                return correos;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error al obtener correos del cliente {ClienteId}", idCliente);
                throw;
            }
        }

        #endregion

        #region Mapeo

        private Cliente MapearCliente(SqlDataReader reader)
        {
            return new Cliente
            {
                ID_C = reader.GetInt32(reader.GetOrdinal("ID_C")),
                Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                Ap_P = reader.IsDBNull(reader.GetOrdinal("Ap_P"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Ap_P")),
                Ap_M = reader.IsDBNull(reader.GetOrdinal("Ap_M"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Ap_M")),
                RFC = reader.IsDBNull(reader.GetOrdinal("RFC"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("RFC")),
                CURP = reader.IsDBNull(reader.GetOrdinal("CURP"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("CURP")),
                Calle = reader.IsDBNull(reader.GetOrdinal("Calle"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Calle")),
                Num = reader.IsDBNull(reader.GetOrdinal("Num"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Num")),
                Colonia = reader.IsDBNull(reader.GetOrdinal("Colonia"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Colonia")),
                Municipio = reader.IsDBNull(reader.GetOrdinal("Municipio"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Municipio")),
                Estado = reader.IsDBNull(reader.GetOrdinal("Estado"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Estado")),
                CP = reader.IsDBNull(reader.GetOrdinal("CP"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("CP")),
                Fecha_Registro = reader.GetDateTime(reader.GetOrdinal("Fecha_Registro")),
                Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
                FechaModificacion = reader.IsDBNull(reader.GetOrdinal("FechaModificacion"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("FechaModificacion")),
                UsuarioModificacion = reader.IsDBNull(reader.GetOrdinal("UsuarioModificacion"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("UsuarioModificacion"))
            };
        }

        private ClienteDto MapearClienteDto(SqlDataReader reader)
        {
            return new ClienteDto
            {
                ID_C = reader.GetInt32(reader.GetOrdinal("ID_C")),
                NombreCompleto = reader.GetString(reader.GetOrdinal("NombreCompleto")),
                TotalCompras = reader.GetInt32(reader.GetOrdinal("TotalCompras")),
                MontoTotal = reader.GetDecimal(reader.GetOrdinal("MontoTotal")),
                UltimaCompra = reader.IsDBNull(reader.GetOrdinal("UltimaCompra"))
                    ? DateTime.MinValue
                    : reader.GetDateTime(reader.GetOrdinal("UltimaCompra")),
                Telefonos = new List<string>(),
                Correos = new List<string>()
            };
        }

        #endregion
    }
}