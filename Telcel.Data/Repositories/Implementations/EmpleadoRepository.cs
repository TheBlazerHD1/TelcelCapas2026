using System;
using System.Collections.Generic;
using System.Text;
using Telcel.Data.Repositories.Interfaces;
using Telcel.Domain.DTOs;
using Telcel.Domain.Entities;

namespace Telcel.Data.Repositories.Implementations
{
    public class EmpleadoRepository : IEmpleadoRepository
    {
        public Task<bool> ActivarAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ActualizarAsync(Empleado empleado)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ActualizarPasswordAsync(int id, string nuevoPasswordHash)
        {
            throw new NotImplementedException();
        }

        public Task<int> CrearAsync(Empleado empleado)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DesactivarAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExisteRFCAsync(string rfc)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExisteUsuarioAsync(string nombreUsuario)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<EmpleadoDto>> ObtenerEmpleadosDetalladosAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Empleado?> ObtenerPorIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Empleado>> ObtenerTodosAsync()
        {
            throw new NotImplementedException();
        }

        public Task RegistrarAccesoAsync(int idEmpleado)
        {
            throw new NotImplementedException();
        }

        public Task<Empleado?> ValidarCredencialesAsync(string usuario, string passwordHash)
        {
            throw new NotImplementedException();
        }
    }
}
