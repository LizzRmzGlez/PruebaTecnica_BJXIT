using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BSC_API.Server.Models;
using BSC_API.Server.BusinessLogic;
using Newtonsoft.Json;

namespace BSC_API.Server.Controllers
{
    [ApiController]
    [Route("[Controller]")]
    public class LoginsController : Controller
    {
        private readonly LoginBL _context;

        public LoginsController(LoginBL context)
        {
            _context = context;
        }

        // GET: Logins
        [HttpGet]
        public async Task<string> Usuarios()
        {
             List<Login> bscContext =  await _context.Usuarios();
            var resultado = JsonConvert.SerializeObject(bscContext);
            return resultado;
        }
        [HttpPost("iniciaSesion")]
        public async Task<string> IniciarSesion([FromBody] Login login)
        {
            var resultado = await _context.IniciarSesion(login);
            return JsonConvert.SerializeObject(resultado);
        }


        [HttpGet ("buscar-id/{idLogin}")]
        public async Task<string> BuscarId(int idLogin)
        {
            Login bscContext = await _context.BuscarId(idLogin);
            var resultado = JsonConvert.SerializeObject(bscContext);
            return resultado;
        }

        [HttpGet("existe-correo/{Correo}")]
        public async Task<string> ExisteCorreo(string Correo)
        {
            Login bscContext = await _context.ExisteCorreo(Correo);
            var resultado = JsonConvert.SerializeObject(bscContext);
            return resultado;
        }

        [HttpPost("insertar/")]
        public async Task<IActionResult> InsertarId([FromBody] Login login)
        {
            var resultado = await _context.InsertarId(login);
            if (!resultado)
                return BadRequest("No se pudo insertar el login.");

            return Ok("Login insertado correctamente.");
        }

        [HttpPut("actualizar/")]
        public async Task<IActionResult> Actualizar([FromBody] Login login)
        {
            var resultado = await _context.Actualizar(login);
            if (!resultado)
                return BadRequest("No se pudo actualizar el Usuario.");

            return Ok("Usuario actualizado correctamente.");
        }

        [HttpDelete("/{IdLogin}")]
        public async Task<IActionResult> Eliminar(int IdLogin)
        {
            var eliminado = await _context.EliminarId(IdLogin);

            if (!eliminado)
                return NotFound();

            return NoContent();
        }
        [HttpPut("cambiar-contrasena/")]
        public async Task<IActionResult> CambiarContrasena([FromBody] Login login)
        {
            var resultado = await _context.CambiarContrasena(login);
            if (!resultado)
                return BadRequest("No se pudo cambiar la contraseña del Usuario.");

            return Ok("Contraseña actualizada correctamente.");
        }

    }
}
