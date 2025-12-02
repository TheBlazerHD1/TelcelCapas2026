using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using Telcel.Data.Repositories.Interfaces;
using Telcel.Domain.DTOs;
using Telcel.Domain.Entities;

namespace Telcel.Data.Repositories.Implementations
{
    public class AutenticacionRepository : IAutenticacionRepository
    {
        private readonly string _connectionString;

        public AutenticacionRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<EmpleadoDto> ValidarCredencialesAsync(string usuario, string passHash)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT E.ID_Emp, E.Nombre_Usuario, TE.Nombre_Tipo
                FROM Empleado E
                INNER JOIN Tipo_Empleado TE ON E.ID_TipoEmp = TE.ID_TipoEmp
                WHERE E.Nombre_Usuario = @Usuario AND E.Pass = @Pass and E.Activo = 1
            ", cn))
            {
                cmd.Parameters.AddWithValue("@Usuario", usuario);
                cmd.Parameters.AddWithValue("@Pass", passHash);

                await cn.OpenAsync();
                using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                {
                    if (await dr.ReadAsync())
                    {
                        return new EmpleadoDto
                        {
                            ID_Emp = dr.GetInt32(0),
                            Nombre_Usuario = dr.GetString(1),
                            TipoEmpleado = dr.GetString(2)
                        };
                    }
                }
            }
            return null;
        }

        public async Task RegistrarAccesoAsync(LogAcceso logAcceso)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO Log_Acceso (ID_Emp, Nombre_Usuario, Accion, IP, Exitoso)
                VALUES (@ID_Emp, @Usuario, @Accion, @IP, @Exitoso)
            ", cn))
            {
                cmd.Parameters.AddWithValue("@ID_Emp", logAcceso.ID_Emp);
                cmd.Parameters.AddWithValue("@Usuario", logAcceso.Nombre_Usuario);
                cmd.Parameters.AddWithValue("@Accion", logAcceso.Accion);
                cmd.Parameters.AddWithValue("@IP", logAcceso.IP);
                cmd.Parameters.AddWithValue("@Exitoso", logAcceso.Exitoso ? 1 : 0);

                await cn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<int> ObtenerIdEmpleadoAsync(string usuario)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT ID_Emp FROM Empleado WHERE Nombre_Usuario = @Usuario", cn))
            {
                cmd.Parameters.AddWithValue("@Usuario", usuario);
                await cn.OpenAsync();
                object result = await cmd.ExecuteScalarAsync();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }
    }
}
