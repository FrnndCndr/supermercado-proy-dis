using Microsoft.AspNetCore.Mvc;
using ventas_service.Services;
using Shared.Data.DTOs;

namespace ventas_service.Controllers
{
    /// <summary>
    /// Controlador para la gestión de cajas registradoras
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Tags("Cajas Registradoras")]
    [Produces("application/json")]
    public class CajasController : ControllerBase
    {
        private readonly ICajaService _cajaService;

        public CajasController(ICajaService cajaService)
        {
            _cajaService = cajaService;
        }

        /// <summary>
        /// Obtiene todas las cajas registradoras del supermercado
        /// </summary>
        /// <returns>Lista completa de cajas con su estado e información</returns>
        /// <response code="200">Lista de cajas obtenida exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<CajaDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<List<CajaDto>>>> GetCajas()
        {
            var result = await _cajaService.GetCajasAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una caja registradora específica por su ID
        /// </summary>
        /// <param name="id">Identificador único de la caja</param>
        /// <returns>Información detallada de la caja</returns>
        /// <response code="200">Caja encontrada exitosamente</response>
        /// <response code="404">Caja no encontrada</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<CajaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<CajaDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CajaDto>>> GetCaja(int id)
        {
            var result = await _cajaService.GetCajaByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        /// <summary>
        /// Actualiza el estado de una caja registradora (activar/desactivar)
        /// </summary>
        /// <param name="id">Identificador de la caja</param>
        /// <param name="request">Nuevo estado de la caja</param>
        /// <returns>Información de la caja con el estado actualizado</returns>
        /// <response code="200">Estado de caja actualizado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Caja no encontrada</response>
        [HttpPut("{id}/estado")]
        [ProducesResponseType(typeof(ApiResponse<CajaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<CajaDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<CajaDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<CajaDto>>> ActualizarEstadoCaja(int id, [FromBody] ActualizarEstadoCajaRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<CajaDto>.ErrorResult("Datos inválidos", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var result = await _cajaService.ActualizarEstadoCajaAsync(id, request);
            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }
    }
}