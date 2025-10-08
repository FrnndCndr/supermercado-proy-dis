using Microsoft.AspNetCore.Mvc;
using bodega_service.Services;
using Shared.Data.DTOs;

namespace bodega_service.Controllers
{
    /// <summary>
    /// Controlador para operaciones de carga masiva de stock
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Tags("Stock - Carga Masiva")]
    [Produces("application/json")]
    public class StockController : ControllerBase
    {
        private readonly IMovimientoService _movimientoService;

        public StockController(IMovimientoService movimientoService)
        {
            _movimientoService = movimientoService;
        }

        /// <summary>
        /// Carga stock inicial en lote desde un archivo JSON
        /// </summary>
        /// <param name="archivo">Archivo JSON con la información de stock inicial para múltiples productos y bodegas</param>
        /// <returns>Lista de registros de stock procesados y errores si los hay</returns>
        /// <response code="200">Stock procesado (puede incluir errores parciales)</response>
        /// <response code="400">Error en el archivo o formato inválido</response>
        [HttpPost("cargar-json")]
        [ProducesResponseType(typeof(ApiResponse<List<CargarStockRequest>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<List<CargarStockRequest>>), StatusCodes.Status400BadRequest)]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ApiResponse<List<CargarStockRequest>>>> CargarStockJson(IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
            {
                return BadRequest(ApiResponse<List<CargarStockRequest>>.ErrorResult("No se proporcionó archivo"));
            }

            var result = await _movimientoService.CargarStockDesdeJsonAsync(archivo);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}