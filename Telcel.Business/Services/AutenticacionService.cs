using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Telcel.Common;
using Telcel.Common.Helpers;
using Telcel.Data.Repositories;
using Telcel.Data.Repositories.Interfaces;
using Telcel.Domain.Entities;

namespace Telcel.Business.Services
{
    public interface IAutentificacionService
    {
        Task<string> ValidarLoginAsync(string usuario, string password);
    }
    public class AutenticacionService : IAutentificacionService
    {
        private readonly IAutenticacionRepository _repository;
        public AutenticacionService(IAutenticacionRepository repository)
        {
            _repository = repository;
        }
        public async Task<string> ValidarLoginAsync(string usuario, string password)
        {
            string passwordHash = Encriptacion.EncriptarPassword(password);
            var empleadoDto = await _repository.ValidarCredencialesAsync(usuario, passwordHash);

            if (empleadoDto != null)
            {
                string ip = IP.GetIP();

                SesionActual.IniciarSesion(empleadoDto.ID_Emp, empleadoDto.Nombre_Usuario, empleadoDto.TipoEmpleado, ip);

                await _repository.RegistrarAccesoAsync(new LogAcceso
                { ID_Emp = empleadoDto.ID_Emp,
                    Nombre_Usuario = empleadoDto.Nombre_Usuario,
                    Accion = "Login",
                    IP = ip,
                    Exitoso = true,
                });

                return empleadoDto.TipoEmpleado;
            }
            else
            {
                int idEmp = await _repository.ObtenerIdEmpleadoAsync(usuario);

                await _repository.RegistrarAccesoAsync(new LogAcceso
                {
                    ID_Emp = idEmp,
                    Nombre_Usuario = usuario,
                    Accion = "Login",
                    IP = IP.GetIP(),
                    Exitoso = false,
                });

                return null;
            }
    }
    }
}
