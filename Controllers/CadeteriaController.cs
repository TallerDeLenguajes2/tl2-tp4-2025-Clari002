using Microsoft.AspNetCore.Mvc;
using Cadeteria;
using Cadeteria.Data;
using Cadeteria.Models;//agregado

namespace Cadeteria.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class CadeteriaController : ControllerBase
    {
        private CadeteriaClass cadeteria;
        private AccesoADatosCadeteria ADCadeteria;
        private AccesoADatosCadetes ADCadetes;
        private AccesoADatosPedidos ADPedidos;

        public CadeteriaController()
        {
            ADCadeteria = new AccesoADatosCadeteria();
            ADCadetes = new AccesoADatosCadetes();
            ADPedidos = new AccesoADatosPedidos();

            cadeteria = ADCadeteria.Obtener();
            cadeteria.AgregarListaCadetes(ADCadetes.Obtener());
            cadeteria.AgregarListaPedidos(ADPedidos.Obtener());

        }
        /// <summary>
        /// Obtiene el listado de Cadeteria
        /// </summary>
        /// <returns>200 ok - Listado completo de cadeteria</returns>
        [HttpGet("cadeteria")]
        public IActionResult GetCadeteria()
        {
            var cadeteria = ADCadeteria.Obtener();
            return Ok(cadeteria);
        }

        /// <summary>
        /// Obtiene el listado de cadetes
        /// </summary>
        /// <returns>200 Ok - listado completo de cadetes</returns>
        [HttpGet("cadetes")]
        public IActionResult GetCadetes()
        {
            var cadetes = ADCadetes.Obtener();
            return Ok(cadetes);
        }
        /// <summary>
        /// Obtiene el listado de todos los pedidos
        /// </summary>
        /// <returns>200 Ok - Listado completo de pedidos</returns>
        [HttpGet("pedidos")]
        public IActionResult GetPedidos()
        {
            var pedidos = ADPedidos.Obtener();
            return Ok(pedidos);
        }

        /// <summary>
        /// Agregar un pedido y asignar a un cadete
        /// </summary>
        /// <param name="nuevoPedido"></param>
        /// <returns></returns>
        /*Asi estaba antes
        [HttpPost("DarAltaPedido")]
        public ActionResult<string> DarAltaPedido(Pedido nuevoPedido)
        {
            cadeteria.DarAltaPedido(nuevoPedido);
            ADPedidos.Guardar(cadeteria.ListadoPedidos);
              return Created($"/api/cadeteria/pedidos/{nuevoPedido.Numero}", nuevoPedido);
        }*/
        //nueva forma
        [HttpPost("DarAltaPedido")]
        public ActionResult<string> DarAltaPedido([FromQuery] PedidoAlta dato)
        {
            var pedidos = ADPedidos.Obtener();
            var nuevoPedido = new Pedido
            {
                Numero = pedidos.Count > 0 ? pedidos.Max(p => p.Numero) + 1 : 1,
                Obs = dato.Obs,
                Cliente = new Cliente
                {
                    Nombre = dato.NombreCliente,
                    Direccion = dato.DireccionCliente,
                    Telefono = dato.TelefonoCliente,
                    DatosReferenciaDireccion = dato.DatosReferenciaDireccion
                },
                Estado = dato.Estado,
                CadeteAsignado = new Cadete
                {
                    Id = dato.IdCadeteAsignado,
                    Nombre = dato.NombreCadete,
                    Direccion = dato.DireccionCadete,
                    Telefono = dato.TelefonoCadete
                }
            };
            pedidos.Add(nuevoPedido); //agrego el pedido a la lista
            ADPedidos.Guardar(pedidos);
            return Created($"/api/cadeteria/pedidos/{nuevoPedido.Numero}", $"Pedido {nuevoPedido.Numero} creado");
        }


        
       
    }
    
}
 /*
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
*/