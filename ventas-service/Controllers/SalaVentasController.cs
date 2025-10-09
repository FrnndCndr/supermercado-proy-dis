using Microsoft.AspNetCore.Mvc;
using ventas_service.Services;
using Shared.Data.DTOs;

namespace ventas_service.Controllers
{
    /// <summary>
    /// Controlador para la gestión de la sala de ventas del supermercado
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Tags("Sala de Ventas")]
    [Produces("application/json")]
    public class SalaVentasController : ControllerBase
    {
        private readonly ISalaVentasService _salaVentasService;
        private readonly IPrecioService _precioService;

        public SalaVentasController(ISalaVentasService salaVentasService, IPrecioService precioService)
        {
            _salaVentasService = salaVentasService;
            _precioService = precioService;
        }

        /// <summary>
        /// Obtiene todos los productos disponibles para ventas en la sala de ventas
        /// </summary>
        /// <returns>Lista de productos con precios y stock disponible para venta</returns>
        /// <response code="200">Productos obtenidos exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("productos")]
        [ProducesResponseType(typeof(ApiResponse<List<ProductoSalaVentasDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<List<ProductoSalaVentasDto>>>> GetProductosSalaVentas()
        {
            var result = await _precioService.GetProductosParaVentasAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el stock completo disponible en la sala de ventas
        /// </summary>
        /// <returns>Lista de productos con sus cantidades disponibles para la venta</returns>
        /// <response code="200">Stock de sala de ventas obtenido exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet("stock")]
        [ProducesResponseType(typeof(ApiResponse<List<StockBodegaDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<List<StockBodegaDto>>>> GetStockSalaVentas()
        {
            var result = await _salaVentasService.GetStockSalaVentasAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el stock de un producto específico en la sala de ventas
        /// </summary>
        /// <param name="id">Identificador del producto</param>
        /// <returns>Cantidad disponible del producto en la sala de ventas</returns>
        /// <response code="200">Stock del producto obtenido exitosamente</response>
        /// <response code="404">Producto no encontrado en sala de ventas</response>
        [HttpGet("productos/{id}")]
        [ProducesResponseType(typeof(ApiResponse<StockBodegaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<StockBodegaDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<StockBodegaDto>>> GetStockProductoSalaVentas(int id)
        {
            var result = await _salaVentasService.GetStockProductoSalaVentasAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }
    }
}