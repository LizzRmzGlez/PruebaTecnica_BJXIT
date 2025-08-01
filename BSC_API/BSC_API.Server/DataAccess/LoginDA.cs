using BSC_API.Server.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BSC_API.Server.DataAccess
{
    public class LoginDA : ILoginDA
    {
        private readonly BscContext _context;

        public LoginDA(BscContext context)
        {
            _context = context;
        }

        public async Task<List<Login>> Usuarios()
        {
            List<Login> resultado;
            resultado = await _context.Logins.ToListAsync();
            return resultado;
        }
        public async Task<List<Login>> IniciarSesion(Login login)
        {
            var parametros = new[]
             {
                    new SqlParameter("@Correo", login.Correo),
                    new SqlParameter("@Contrasena", login.Contrasena)
                };

            var resultado = await _context.Logins
            .FromSqlRaw("EXEC dbo.Usp_IniciaSesion @Correo, @Contrasena", parametros)
            .ToListAsync();


            return resultado;
        }

        public async Task<Login> BuscarId(int IdLogin)
        {
            return  _context.Logins
            .FromSqlRaw($"EXECUTE dbo.Usp_Login_Obt @IdLogin = {IdLogin}")
            .AsEnumerable().First();
        }
        public async Task<Login> ExisteCorreo(string correo)
        {
            return _context.Logins
            .FromSqlRaw($"EXECUTE dbo.Usp_Login_Exist @Correo = '{correo}'")
            .AsEnumerable().First();
        }
        public async Task<bool> InsertarId(Login login)
        {
                var parametros = new[]
                 {
                    new SqlParameter("@Nombre", login.Nombre),
                    new SqlParameter("@Correo", login.Correo),
                    new SqlParameter("@Contrasena", login.IdRol),
                    new SqlParameter("@IdRol", login.IdRol)
                };

            var resultado = await _context.Database.ExecuteSqlRawAsync(
                "EXEC dbo.Usp_Login_Ins @Nombre, @Correo, @Contrasena, @IdRol",
                parametros
            );

            return resultado > 0;
        }

        public async Task<bool> Actualizar(Login login)
        {
            var parametros = new[]
             {
                    new SqlParameter("@IdLogin", login.IdLogin),
                    new SqlParameter("@Nombre", login.Nombre),
                    new SqlParameter("@Correo", login.Correo),
                    new SqlParameter("@IdRol", login.IdRol)
                };

            var resultado = await _context.Database.ExecuteSqlRawAsync(
                "EXEC dbo.Usp_Login_Act @IdLogin, @Nombre, @Correo, @IdRol",
                parametros
            );

            return resultado > 0;
        }


        public async Task<bool> EliminarId(int IdLogin)
        {
            var existe = await _context.Logins.AnyAsync(x => x.IdLogin == IdLogin);

            if (!existe)
                return false;

            var resultado = await _context.Database.ExecuteSqlRawAsync(
                "EXECUTE dbo.Usp_Login_Eli @IdLogin = @IdLoginParam",
                new[] { new SqlParameter("@IdLoginParam", IdLogin) }
            );

            return resultado > 0;
        }

        public async Task<bool> CambiarContrasena(Login login)
        {
            var parametros = new[]
             {
                    new SqlParameter("@IdLogin", login.IdLogin),
                    new SqlParameter("@Contrasena", login.Contrasena)
                };

            var resultado = await _context.Database.ExecuteSqlRawAsync(
                "EXEC dbo.Usp_Login_CambiarContrasena @IdLogin, @Contrasena",
                parametros
            );

            return resultado > 0;
        }

    }
}
