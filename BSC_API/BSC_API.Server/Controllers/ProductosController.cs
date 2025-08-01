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
    public class ProductosController : Controller
    {
        private readonly ProductoBL _context;

        public ProductosController(ProductoBL context)
        {
            _context = context;
        }

        // GET: Productos
        [HttpGet("buscarAll")]
        public async Task<List<Producto>> BuscarAll()
        {
            var productos = await _context.BuscarAll();
            return productos;

        }

        [HttpGet ("buscar-id/{idProducto}")]
        public async Task<string> BuscarxId(int IdProducto)
        {
            Producto bscContext = await _context.BuscarxId(IdProducto);
            var resultado = JsonConvert.SerializeObject(bscContext);
            return resultado;
        }


        [HttpPost]
        public async Task<IActionResult> Insertar([FromBody] Producto Producto)
        {
            var resultado = await _context.Insertar(Producto);
            if (!resultado)
                return BadRequest("No se pudo insertar el Producto.");

            return Ok("Producto insertado correctamente.");
        }

        [HttpDelete("/{IdProducto}")]
        public async Task<IActionResult> Eliminar(int IdProducto)
        {
            var eliminado = await _context.Eliminar(IdProducto);

            if (!eliminado)
                return NotFound();

            return NoContent();
        }
        [HttpGet("existencias/")]
        public async Task<List<ExistenciasPorProducto>> Existencias()
        {
            var resultado = await _context.Existencias();

            return resultado;
        }

    }
}
