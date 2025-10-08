using Microsoft.AspNetCore.Mvc;
using ventas_service.Services;
using Shared.Data.DTOs;

namespace ventas_service.Controllers
{
    /// <summary>
    /// Controlador para la generación de reportes y estadísticas de ventas
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Tags("Reportes y Estadísticas")]
    [Produces("application/json")]
    public class ReportesController : ControllerBase
    {
        private readonly IReporteService _reporteService;

        public ReportesController(IReporteService reporteService)
        {
            _reporteService = reporteService;
        }

        /// <summary>
        /// Genera un reporte de ventas diarias del supermercado
        /// </summary>
        /// <param name="fecha">Fecha específica para el reporte (opcional, por defecto fecha actual)</param>
        /// <returns>Reporte con totales y estadísticas de ventas del día</returns>
        /// <response code="200">Reporte de ventas diarias generado exitosamente</response>
        /// <response code="400">Formato de fecha inválido</response>
        [HttpGet("ventas/diarias")]
        [ProducesResponseType(typeof(ApiResponse<ReporteVentasDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<ReporteVentasDto>>> GetVentasDiarias([FromQuery] DateTime? fecha = null)
        {
            var result = await _reporteService.GetVentasDiariasAsync(fecha);
            return Ok(result);
        }

        /// <summary>
        /// Genera un reporte de ventas específico por caja registradora
        /// </summary>
        /// <param name="id">Identificador de la caja registradora</param>
        /// <param name="fecha">Fecha específica para el reporte (opcional, por defecto fecha actual)</param>
        /// <returns>Reporte con totales y estadísticas de ventas de la caja específica</returns>
        /// <response code="200">Reporte de ventas por caja generado exitosamente</response>
        /// <response code="400">Formato de fecha inválido</response>
        /// <response code="404">Caja registradora no encontrada</response>
        [HttpGet("ventas/caja/{id}")]
        [ProducesResponseType(typeof(ApiResponse<ReporteVentasDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ReporteVentasDto>>> GetVentasPorCaja(int id, [FromQuery] DateTime? fecha = null)
        {
            var result = await _reporteService.GetVentasPorCajaAsync(id, fecha);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el ranking de productos más vendidos en un período
        /// </summary>
        /// <param name="fechaInicio">Fecha de inicio del período (opcional)</param>
        /// <param name="fechaFin">Fecha de fin del período (opcional)</param>
        /// <returns>Lista ordenada de productos con sus cantidades vendidas</returns>
        /// <response code="200">Ranking de productos más vendidos obtenido exitosamente</response>
        /// <response code="400">Formato de fechas inválido o rango de fechas incorrecto</response>
        [HttpGet("productos-vendidos")]
        [ProducesResponseType(typeof(ApiResponse<List<ProductoVendidoDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<List<ProductoVendidoDto>>>> GetProductosMasVendidos(
            [FromQuery] DateTime? fechaInicio = null, 
            [FromQuery] DateTime? fechaFin = null)
        {
            var result = await _reporteService.GetProductosMasVendidosAsync(fechaInicio, fechaFin);
            return Ok(result);
        }
    }
}