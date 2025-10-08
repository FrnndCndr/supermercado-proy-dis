using Microsoft.AspNetCore.Mvc;
using ventas_service.Services;
using Shared.Data.DTOs;

namespace ventas_service.Controllers
{
    /// <summary>
    /// Controlador para la gestión de productos desde el punto de vista de ventas
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Tags("Productos - Ventas")]
    [Produces("application/json")]
    public class ProductosController : ControllerBase
    {
        private readonly IPrecioService _precioService;

        public ProductosController(IPrecioService precioService)
        {
            _precioService = precioService;
        }

        /// <summary>
        /// Obtiene todos los productos disponibles para ventas con sus precios
        /// </summary>
        /// <returns>Lista de productos con precios para sala de ventas</returns>
        /// <response code="200">Lista de productos obtenida exitosamente</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<ProductoSalaVentasDto>>), StatusCodes.Status200OK)]
        public async Task<ActionResult<ApiResponse<List<ProductoSalaVentasDto>>>> GetProductosParaVentas()
        {
            var result = await _precioService.GetProductosParaVentasAsync();
            return Ok(result);
        }

        /// <summary>
        /// Actualiza el precio de venta de un producto
        /// </summary>
        /// <param name="id">Identificador del producto</param>
        /// <param name="request">Nuevos datos de precio del producto</param>
        /// <returns>Información del producto con el precio actualizado</returns>
        /// <response code="200">Precio actualizado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Producto no encontrado</response>
        [HttpPut("{id}/precio")]
        [ProducesResponseType(typeof(ApiResponse<ProductoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ProductoDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<ProductoDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ProductoDto>>> ActualizarPrecio(int id, [FromBody] ActualizarPrecioRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<ProductoDto>.ErrorResult("Datos inválidos", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var result = await _precioService.ActualizarPrecioAsync(id, request);
            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el precio actual de venta de un producto
        /// </summary>
        /// <param name="id">Identificador del producto</param>
        /// <returns>Precio actual del producto</returns>
        /// <response code="200">Precio obtenido exitosamente</response>
        /// <response code="404">Producto no encontrado</response>
        [HttpGet("{id}/precio")]
        [ProducesResponseType(typeof(ApiResponse<decimal>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<decimal>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<decimal>>> GetPrecio(int id)
        {
            var result = await _precioService.GetPrecioProductoAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }
    }
}