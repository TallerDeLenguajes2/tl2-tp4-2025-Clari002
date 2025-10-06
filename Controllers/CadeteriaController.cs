using Microsoft.AspNetCore.Mvc;
using Cadeteria.Data;
using Cadeteria;

namespace Cadeteria.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class CadeteriaController : ControllerBase
    {
        
        [HttpGet("pedidos")]
        public IActionResult GetPedidos()
        {
            return Ok(Persistencia.cadeteria.ListadoPedidos);
        }

        //https://localhost:7174/api/Cadeteria/cadetes 
        [HttpGet("cadetes")]
        public IActionResult GetCadetes()
        {
            return Ok(Persistencia.cadeteria.ListadoCadetes);
        }

        //https://localhost:7174/api/Cadeteria/informe

        [HttpGet("informe")]
        public IActionResult GetInforme()
        {
            return Ok(Persistencia.cadeteria.Informe());
        }

       //https://localhost:7174/api/Cadeteria/pedidos

        [HttpPost("pedidos")]
        public IActionResult AgregarPedido([FromBody] Pedido pedido)
        {
            if (pedido == null)
            {
                return BadRequest("EL pedido no puede ser nulo");
            }

            Persistencia.cadeteria.ListadoPedidos.Add(pedido);
            return Ok("Pedido agregado correctamente");
        }

        //https://localhost:7174/api/Cadeteria/asignar?idPedido=1&idCadete=2

        [HttpPut("asignar")]
        public IActionResult AsignarPedido(int idPedido, int idCadete)
        {
            var pedido = Persistencia.cadeteria.ListadoPedidos.FirstOrDefault(p => p.Numero == idPedido);
            var cadete = Persistencia.cadeteria.ListadoCadetes.FirstOrDefault(c => c.Id == idCadete);

            if (pedido == null || cadete == null)
            {
                return NotFound("Pedido o cadete no encontrado");
            }
            pedido.CadeteAsignado = cadete;
            return Ok($"Pedido {idPedido} asignado a {cadete.Nombre}");
        }


//https://localhost:7174/api/Cadeteria/estado?idPedido=1&nuevoEstado=Entregado

        [HttpPut("estado")]
        public IActionResult CambiarEstadoPedido(int idPedido, string nuevoEstado)
        {
            var pedido = Persistencia.cadeteria.ListadoPedidos.FirstOrDefault(p => p.Numero == idPedido);
            if (pedido == null)
            {
                return NotFound("Pedido no encontrado");
            }
            if (string.IsNullOrWhiteSpace(nuevoEstado))
            {
                return BadRequest("El nuevo estado no puede estar vacio");
            }

            pedido.Estado = nuevoEstado;
            return Ok($"Estado del pedido {idPedido} cambiado a '{nuevoEstado}'");
        }

      
      //https://localhost:7174/api/Cadeteria/cambiarcadete?idPedido=1&idNuevoCadete=2

        [HttpPut("cambiarcadete")]
        public IActionResult CambiarCadetePedido(int idPedido, int idNuevoCadete)
        {
            var pedido = Persistencia.cadeteria.ListadoPedidos.FirstOrDefault(p => p.Numero == idPedido);
            var cadete = Persistencia.cadeteria.ListadoCadetes.FirstOrDefault(c => c.Id == idNuevoCadete);

            if (pedido is null)
            {
                return NotFound($"No se encontro el pedido con ID {idPedido}");
            }
            if (cadete is null)
            {
                return NotFound($"No se encontro el cadete con ID {idNuevoCadete}");
            }
            pedido.CadeteAsignado = cadete;
            return Ok($"Pedido {idPedido} reasignado a {cadete.Nombre}");
        }

    }
    
}