using System;
using System.Collections.Generic;
using System.Text;
using Telcel.Domain.DTOs;
using Telcel.Domain.Entities;

namespace Telcel.Data.Repositories.Interfaces
{
    public interface IAutenticacionRepository
    {
        Task<EmpleadoDto> ValidarCredencialesAsync(string usuario, string passHash);
        Task RegistrarAccesoAsync(LogAcceso logAcceso);
        Task<int> ObtenerIdEmpleadoAsync(string usuario);
    }
}
