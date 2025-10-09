using Microsoft.AspNetCore.Mvc;
using bodega_service.Services;
using Shared.Data.DTOs;

namespace bodega_service.Controllers
{
    /// <summary>
    /// Controlador para la gestión de bodegas del supermercado
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Tags("Bodegas")]
    [Produces("application/json")]
    public class BodegasController : ControllerBase
    {
        private readonly IBodegaService _bodegaService;

        public BodegasController(IBodegaService bodegaService)
        {
            _bodegaService = bodegaService;
        }

        /// <summary>
        /// Obtiene todas las bodegas registradas en el sistema
        /// </summary>
        /// <returns>Lista completa de bodegas con su información</returns>
        /// <response code="200">Lista de bodegas obtenida exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<BodegaDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<List<BodegaDto>>>> GetBodegas()
        {
            var result = await _bodegaService.GetBodegasAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una bodega específica por su ID
        /// </summary>
        /// <param name="id">Identificador único de la bodega</param>
        /// <returns>Información detallada de la bodega</returns>
        /// <response code="200">Bodega encontrada exitosamente</response>
        /// <response code="404">Bodega no encontrada</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<BodegaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<BodegaDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<BodegaDto>>> GetBodega(int id)
        {
            var result = await _bodegaService.GetBodegaByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        /// <summary>
        /// Crea una nueva bodega en el sistema
        /// </summary>
        /// <param name="request">Datos necesarios para crear la nueva bodega</param>
        /// <returns>Información de la bodega creada</returns>
        /// <response code="201">Bodega creada exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<BodegaDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<BodegaDto>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<BodegaDto>>> CrearBodega([FromBody] CrearBodegaRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<BodegaDto>.ErrorResult("Datos inválidos", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var result = await _bodegaService.CrearBodegaAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetBodega), new { id = result.Data!.IdBodega }, result);
        }

        /// <summary>
        /// Actualiza la información de una bodega existente
        /// </summary>
        /// <param name="id">Identificador de la bodega a actualizar</param>
        /// <param name="request">Datos actualizados de la bodega</param>
        /// <returns>Información actualizada de la bodega</returns>
        /// <response code="200">Bodega actualizada exitosamente</response>
        /// <response code="400">Datos inválidos o error en la actualización</response>
        /// <response code="404">Bodega no encontrada</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<BodegaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<BodegaDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<BodegaDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<BodegaDto>>> UpdateBodega(int id, [FromBody] CrearBodegaRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<BodegaDto>.ErrorResult("Datos inválidos", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var result = await _bodegaService.ActualizarBodegaAsync(id, request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Elimina una bodega del sistema
        /// </summary>
        /// <param name="id">Identificador de la bodega a eliminar</param>
        /// <returns>Confirmación de eliminación</returns>
        /// <response code="200">Bodega eliminada exitosamente</response>
        /// <response code="400">Error al eliminar la bodega</response>
        /// <response code="404">Bodega no encontrada</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteBodega(int id)
        {
            var result = await _bodegaService.EliminarBodegaAsync(id);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el inventario completo de una bodega específica
        /// </summary>
        /// <param name="bodegaId">Identificador de la bodega</param>
        /// <returns>Lista de productos con sus cantidades en stock</returns>
        /// <response code="200">Inventario obtenido exitosamente</response>
        /// <response code="404">Bodega no encontrada</response>
        [HttpGet("{bodegaId}/stock")]
        [ProducesResponseType(typeof(ApiResponse<List<StockBodegaDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<List<StockBodegaDto>>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<List<StockBodegaDto>>>> GetStockBodega(int bodegaId)
        {
            var result = await _bodegaService.GetStockBodegaAsync(bodegaId);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el stock de un producto específico en una bodega
        /// </summary>
        /// <param name="bodegaId">Identificador de la bodega</param>
        /// <param name="productoId">Identificador del producto</param>
        /// <returns>Información del stock del producto en la bodega</returns>
        /// <response code="200">Stock del producto obtenido exitosamente</response>
        /// <response code="404">Bodega o producto no encontrado</response>
        [HttpGet("{bodegaId}/productos/{productoId}")]
        [ProducesResponseType(typeof(ApiResponse<StockBodegaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<StockBodegaDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<StockBodegaDto>>> GetStockProductoEnBodega(int bodegaId, int productoId)
        {
            var result = await _bodegaService.GetStockProductoEnBodegaAsync(bodegaId, productoId);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        /// <summary>
        /// Actualiza el stock de un producto en una bodega (agregar o restar cantidad)
        /// </summary>
        /// <param name="bodegaId">Identificador de la bodega</param>
        /// <param name="productoId">Identificador del producto</param>
        /// <param name="request">Datos de la actualización de stock</param>
        /// <returns>Stock actualizado del producto</returns>
        /// <response code="200">Stock actualizado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos o stock insuficiente</response>
        /// <response code="404">Bodega o producto no encontrado</response>
        [HttpPut("{bodegaId}/productos/{productoId}")]
        [ProducesResponseType(typeof(ApiResponse<StockBodegaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<StockBodegaDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<StockBodegaDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<StockBodegaDto>>> ActualizarStock(
            int bodegaId, 
            int productoId, 
            [FromBody] ActualizarStockRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<StockBodegaDto>.ErrorResult("Datos inválidos", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var result = await _bodegaService.ActualizarStockAsync(bodegaId, productoId, request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}