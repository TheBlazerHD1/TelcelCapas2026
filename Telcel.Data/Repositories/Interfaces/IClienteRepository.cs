using Telcel.Domain.DTOs;
using Telcel.Domain.Entities;

namespace Telcel.Data.Repositories.Interfaces
{
    public interface IClienteRepository
    {
        // Consultas
        Task<IEnumerable<Cliente>> ObtenerTodosAsync();
        Task<Cliente?> ObtenerPorIdAsync(int id);
        Task<ClienteDto?> ObtenerClienteDetalladoAsync(int id);
        Task<IEnumerable<ClienteDto>> ObtenerClientesConComprasAsync();

        // Búsquedas
        Task<Cliente?> BuscarPorRFCAsync(string rfc);
        Task<Cliente?> BuscarPorCURPAsync(string curp);

        // Validaciones
        Task<bool> ExisteRFCAsync(string rfc);
        Task<bool> ExisteCURPAsync(string curp);

        // CRUD
        Task<int> CrearAsync(Cliente cliente);
        Task<bool> ActualizarAsync(Cliente cliente);
        Task<bool> DesactivarAsync(int id);
        Task<bool> ActivarAsync(int id);

        // Teléfonos y correos
        Task<bool> AgregarTelefonoAsync(int idCliente, string telefono);
        Task<bool> AgregarCorreoAsync(int idCliente, string correo);
        Task<List<string>> ObtenerTelefonosAsync(int idCliente);
        Task<List<string>> ObtenerCorreosAsync(int idCliente);
    }
}
