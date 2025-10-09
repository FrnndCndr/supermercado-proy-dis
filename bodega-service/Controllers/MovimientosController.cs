using Microsoft.AspNetCore.Mvc;
using bodega_service.Services;
using Shared.Data.DTOs;

namespace bodega_service.Controllers
{
    /// <summary>
    /// Controlador para la gestión de movimientos de stock entre bodegas
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Tags("Movimientos de Stock")]
    [Produces("application/json")]
    public class MovimientosController : ControllerBase
    {
        private readonly IMovimientoService _movimientoService;

        public MovimientosController(IMovimientoService movimientoService)
        {
            _movimientoService = movimientoService;
        }

        /// <summary>
        /// Transfiere stock de productos entre bodegas
        /// </summary>
        /// <param name="request">Datos de la transferencia de stock</param>
        /// <returns>Confirmación de la transferencia realizada</returns>
        /// <response code="200">Transferencia realizada exitosamente</response>
        /// <response code="400">Datos de entrada inválidos o stock insuficiente</response>
        /// <response code="404">Bodega origen, destino o producto no encontrado</response>
        [HttpPost("transferir")]
        [ProducesResponseType(typeof(ApiResponse<MovimientoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<MovimientoDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<MovimientoDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<MovimientoDto>>> TransferirStock([FromBody] TransferirStockRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<MovimientoDto>.ErrorResult("Datos inválidos", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var result = await _movimientoService.TransferirStockAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el historial completo de movimientos de stock
        /// </summary>
        /// <returns>Lista de todos los movimientos registrados en el sistema</returns>
        /// <response code="200">Historial de movimientos obtenido exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<MovimientoDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<List<MovimientoDto>>>> GetMovimientos()
        {
            var result = await _movimientoService.GetMovimientosAsync();
            return Ok(result);
        }
    }
}