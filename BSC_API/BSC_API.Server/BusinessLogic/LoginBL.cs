using BSC_API.Server.Models;
using BSC_API.Server.DataAccess;

namespace BSC_API.Server.BusinessLogic
{
    public class LoginBL
    {
        private readonly ILoginDA _login;

        public LoginBL(ILoginDA repo)
        {
            _login = repo;
        }
        public async Task<List<Login>> Usuarios()
        {
            return await _login.Usuarios();
        }
        public async Task<List<Login>> IniciarSesion(Login login) 
        {
            return await _login.IniciarSesion(login);
        }
        public async Task<Login> BuscarId(int IdLogin)
        {
            return await _login.BuscarId(IdLogin);
        }
        public async Task<Login> ExisteCorreo(string Correo)
        {
            return await _login.ExisteCorreo(Correo);
        }
        public async Task<bool> EliminarId(int IdLogin)
        {
            return await _login.EliminarId(IdLogin);
        }
        public async Task<bool> InsertarId(Login login)
        {
            return await _login.InsertarId(login);
        }

        public async Task<bool> Actualizar(Login login)
        {
            return await _login.Actualizar(login);
        }
        public async Task<bool> CambiarContrasena(Login login)
        {
            return await _login.CambiarContrasena(login);
        }
    }
}
