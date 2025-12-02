using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Telcel.Domain.DTOs;
using Telcel.Domain.Entities;

namespace Telcel.Data.Repositories.Interfaces
{
    public interface IEmpleadoRepository
    {
        // Consultas
        Task<IEnumerable<Empleado>> ObtenerTodosAsync();
        Task<Empleado?> ObtenerPorIdAsync(int id);
        Task<IEnumerable<EmpleadoDto>> ObtenerEmpleadosDetalladosAsync();

        // Autenticación
        Task<Empleado?> ValidarCredencialesAsync(string usuario, string passwordHash);
        Task<bool> ExisteUsuarioAsync(string nombreUsuario);

        // Validaciones
        Task<bool> ExisteRFCAsync(string rfc);

        // CRUD
        Task<int> CrearAsync(Empleado empleado);
        Task<bool> ActualizarAsync(Empleado empleado);
        Task<bool> DesactivarAsync(int id);
        Task<bool> ActivarAsync(int id);
        Task<bool> ActualizarPasswordAsync(int id, string nuevoPasswordHash);

        // Acceso
        Task RegistrarAccesoAsync(int idEmpleado);
    }
}