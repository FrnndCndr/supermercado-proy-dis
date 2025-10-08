using Microsoft.AspNetCore.Mvc;
using bodega_service.Services;
using Shared.Data.DTOs;

namespace bodega_service.Controllers
{
    /// <summary>
    /// Controlador para la gestión de productos del supermercado
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Tags("Productos")]
    [Produces("application/json")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _productoService;

        public ProductosController(IProductoService productoService)
        {
            _productoService = productoService;
        }

        /// <summary>
        /// Obtiene todos los productos registrados en el sistema
        /// </summary>
        /// <returns>Lista completa de productos con su información</returns>
        /// <response code="200">Lista de productos obtenida exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<ProductoDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<List<ProductoDto>>>> GetProductos()
        {
            var result = await _productoService.GetProductosAsync();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene un producto específico por su ID
        /// </summary>
        /// <param name="id">Identificador único del producto</param>
        /// <returns>Información detallada del producto</returns>
        /// <response code="200">Producto encontrado exitosamente</response>
        /// <response code="404">Producto no encontrado</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<ProductoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ProductoDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ProductoDto>>> GetProducto(int id)
        {
            var result = await _productoService.GetProductoByIdAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }
            return Ok(result);
        }

        /// <summary>
        /// Crea un nuevo producto en el sistema
        /// </summary>
        /// <param name="request">Datos necesarios para crear el nuevo producto</param>
        /// <returns>Información del producto creado</returns>
        /// <response code="201">Producto creado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ProductoDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<ProductoDto>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ApiResponse<ProductoDto>>> CrearProducto([FromBody] CrearProductoRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<ProductoDto>.ErrorResult("Datos inválidos", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var result = await _productoService.CrearProductoAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(GetProducto), new { id = result.Data!.IdProducto }, result);
        }

        /// <summary>
        /// Actualiza la información de un producto existente
        /// </summary>
        /// <param name="id">Identificador del producto a actualizar</param>
        /// <param name="request">Nuevos datos del producto</param>
        /// <returns>Información del producto actualizado</returns>
        /// <response code="200">Producto actualizado exitosamente</response>
        /// <response code="400">Datos de entrada inválidos</response>
        /// <response code="404">Producto no encontrado</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<ProductoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<ProductoDto>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<ProductoDto>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<ProductoDto>>> ActualizarProducto(int id, [FromBody] ActualizarProductoRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<ProductoDto>.ErrorResult("Datos inválidos", 
                    ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()));
            }

            var result = await _productoService.ActualizarProductoAsync(id, request);
            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Elimina un producto del sistema
        /// </summary>
        /// <param name="id">Identificador del producto a eliminar</param>
        /// <returns>Confirmación de eliminación</returns>
        /// <response code="200">Producto eliminado exitosamente</response>
        /// <response code="404">Producto no encontrado</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ApiResponse<bool>>> EliminarProducto(int id)
        {
            var result = await _productoService.EliminarProductoAsync(id);
            if (!result.Success)
            {
                return NotFound(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Carga productos en lote desde un archivo JSON
        /// </summary>
        /// <param name="archivo">Archivo JSON con la lista de productos a cargar</param>
        /// <returns>Lista de productos creados y errores si los hay</returns>
        /// <response code="200">Productos procesados (puede incluir errores parciales)</response>
        /// <response code="400">Error en el archivo o formato inválido</response>
        [HttpPost("cargar-json")]
        [ProducesResponseType(typeof(ApiResponse<List<ProductoDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<List<ProductoDto>>), StatusCodes.Status400BadRequest)]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<ApiResponse<List<ProductoDto>>>> CargarProductosJson(IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
            {
                return BadRequest(ApiResponse<List<ProductoDto>>.ErrorResult("No se proporcionó archivo"));
            }

            try
            {
                using var stream = archivo.OpenReadStream();
                using var reader = new StreamReader(stream);
                var jsonContent = await reader.ReadToEndAsync();

                var solicitudes = System.Text.Json.JsonSerializer.Deserialize<List<CargarProductosRequest>>(jsonContent, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (solicitudes == null || !solicitudes.Any())
                {
                    return BadRequest(ApiResponse<List<ProductoDto>>.ErrorResult("El archivo JSON está vacío o no tiene el formato correcto"));
                }

                var productos = new List<ProductoDto>();
                var errores = new List<string>();

                foreach (var solicitud in solicitudes)
                {
                    var request = new CrearProductoRequest
                    {
                        Nombre = solicitud.Nombre,
                        UnidadMedida = solicitud.UnidadMedida,
                        Precio = solicitud.Precio
                    };

                    var result = await _productoService.CrearProductoAsync(request);
                    if (result.Success)
                    {
                        productos.Add(result.Data!);
                    }
                    else
                    {
                        errores.Add($"Error con producto '{solicitud.Nombre}': {result.Message}");
                    }
                }

                if (errores.Any())
                {
                    return Ok(ApiResponse<List<ProductoDto>>.ErrorResult(
                        $"Se procesaron {productos.Count} productos con {errores.Count} errores", 
                        errores));
                }

                return Ok(ApiResponse<List<ProductoDto>>.SuccessResult(productos, 
                    $"Se crearon exitosamente {productos.Count} productos"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<List<ProductoDto>>.ErrorResult($"Error al procesar archivo: {ex.Message}"));
            }
        }
    }
}