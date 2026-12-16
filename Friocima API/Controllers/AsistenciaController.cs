using Friocima_API.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Friocima_API.Controllers
{
    [ApiController]
    [Route("api/recursos-humanos/[controller]")]
    public class AsistenciaController : ControllerBase
    {
        private readonly AsistenciaService _asistenciaService;
        public AsistenciaController(AsistenciaService asistenciaService)
        {
            _asistenciaService = asistenciaService;
        }

        [HttpGet]
        public async Task<IActionResult> Obtener([FromQuery] DateTime fechaInicio, [FromQuery] DateTime fechaFin)
        {
            if (fechaInicio > fechaFin)
                return BadRequest("La fecha inicial no puede ser mayor que la fecha final.");

            var resultado = await _asistenciaService.ObtenerAsistencia(fechaInicio, fechaFin);

            return Ok(resultado);
        }

    }
}
