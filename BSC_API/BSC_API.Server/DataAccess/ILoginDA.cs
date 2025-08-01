using BSC_API.Server.Models;

namespace BSC_API.Server.DataAccess
{
    public interface ILoginDA
    {
        Task<List<Login>> Usuarios();
        Task<List<Login>> IniciarSesion(Login login);
        Task<Login> BuscarId( int IdLogin);
        Task<Login> ExisteCorreo(string Correo);
        Task<bool> EliminarId(int IdLogin);
        Task<bool> InsertarId(Login login);
        Task<bool> Actualizar(Login login);
        Task<bool> CambiarContrasena(Login login);


    }
}
