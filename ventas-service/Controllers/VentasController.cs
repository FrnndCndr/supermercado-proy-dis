using Microsoft.AspNetCore.Mvc;
using ventas_service.Services;
using Shared.Data.DTOs;

namespace ventas_service.Controllers
{
    /// <summary>
    /// Controlador para la gestión de ventas del supermercado
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Tags("Ventas")]
    [Produces("application/json")]
    public class VentasController : ControllerBase
    {
        private readonly IVentaService _ventaService;

        public VentasController(IVentaService ventaService)
        {
            _ventaService = ventaService;
        }

        /// <summary>
        /// Registra una nueva venta en el sistema
        /// </summary>
        /// <param name="request">Datos de la venta a registrar incluyendo productos y cantidades</param>
        /// <returns>Información de la venta registrada</returns>
        /// <response code="201">Venta registrada exitosamente</response>
        /// <response code="400">Datos de entrada inválidos o stock insuficiente</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<VentaDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<VentaDto>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<VentaDto>>> RegistrarVenta([FromBody] RegistrarVentaRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<VentaDto>.ErrorResult("Datos inválidos", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var result = await _ventaService.RegistrarVentaAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetVenta), new { id = result.Data!.IdVenta }, result);
        }

        /// <summary>
        /// Obtiene todas las ventas registradas en el sistema
        /// </summary>
        /// <returns>Lista completa de ventas</returns>
        /// <response code="200">Lista de ventas obtenida exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<VentaDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<List<VentaDto>>>> GetVentas()
        {
            var result = await _ventaService.GetVentasAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una venta específica por su ID
        /// </summary>
        /// <param name="id">Identificador único de la venta</param>
        /// <returns>Información detallada de la venta incluyendo productos vendidos</returns>
        /// <response code="200">Venta encontrada exitosamente</response>
        /// <response code="404">Venta no encontrada</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<VentaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<VentaDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<VentaDto>>> GetVenta(int id)
        {
            var result = await _ventaService.GetVentaByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        /// <summary>
        /// Obtiene todas las ventas realizadas en una caja específica
        /// </summary>
        /// <param name="cajaId">Identificador de la caja registradora</param>
        /// <returns>Lista de ventas realizadas en la caja especificada</returns>
        /// <response code="200">Ventas de la caja obtenidas exitosamente</response>
        /// <response code="404">Caja no encontrada</response>
        [HttpGet("caja/{cajaId}")]
        [ProducesResponseType(typeof(ApiResponse<List<VentaDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<List<VentaDto>>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<List<VentaDto>>>> GetVentasPorCaja(int cajaId)
        {
            var result = await _ventaService.GetVentasPorCajaAsync(cajaId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene todas las ventas realizadas en una fecha específica
        /// </summary>
        /// <param name="fecha">Fecha de las ventas (formato: YYYY-MM-DD)</param>
        /// <returns>Lista de ventas realizadas en la fecha especificada</returns>
        /// <response code="200">Ventas de la fecha obtenidas exitosamente</response>
        /// <response code="400">Formato de fecha inválido</response>
        [HttpGet("fecha/{fecha}")]
        [ProducesResponseType(typeof(ApiResponse<List<VentaDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<List<VentaDto>>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<List<VentaDto>>>> GetVentasPorFecha(DateTime fecha)
        {
            var result = await _ventaService.GetVentasPorFechaAsync(fecha);
            return Ok(result);
        }
    }
}