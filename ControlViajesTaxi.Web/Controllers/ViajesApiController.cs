using Microsoft.AspNetCore.Mvc;
using ControlViajesTaxi.Domain;

namespace ControlViajesTaxi.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ViajesApiController : ControllerBase
    {
        private readonly ITarificador _tarificador;

        public ViajesApiController(ITarificador tarificador)
        {
            _tarificador = tarificador;
        }

        [HttpPost("crear")]
        public IActionResult Crear([FromBody] Viaje viaje)
        {
            if (viaje == null)
                return BadRequest(new { error = "No se recibió el objeto viaje." });

            try
            {
                var importe = _tarificador.Calcular(viaje);
                return Ok(new
                {
                    Mensaje = "Viaje registrado correctamente",
                    ImporteCalculado = importe
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
