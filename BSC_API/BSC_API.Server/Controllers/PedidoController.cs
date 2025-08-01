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
    public class PedidoController : Controller
    {
        private readonly PedidoBL _context;

        public PedidoController(PedidoBL context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Insertar([FromBody] Pedido Pedido)
        {
            try
            {
              var resultado = await _context.Insertar(Pedido);
                return Ok();
            }
            catch (Exception ex)
            {
              return BadRequest(ex.Message);
            }
        }

        [HttpGet("ListarPedidos/")]
        public async Task<List<VistaProductosPorPedido>> Listar()
        {
            var resultado = await _context.Listar();

            return resultado;
        }

    }
}
