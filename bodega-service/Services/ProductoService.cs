using Microsoft.EntityFrameworkCore;
using Shared.Data;
using Shared.Data.DTOs;

namespace bodega_service.Services
{
    public interface IProductoService
    {
        Task<ApiResponse<List<ProductoDto>>> GetProductosAsync();
        Task<ApiResponse<ProductoDto>> GetProductoByIdAsync(int id);
        Task<ApiResponse<ProductoDto>> CrearProductoAsync(CrearProductoRequest request);
        Task<ApiResponse<ProductoDto>> ActualizarProductoAsync(int id, ActualizarProductoRequest request);
        Task<ApiResponse<bool>> EliminarProductoAsync(int id);
    }

    public class ProductoService : IProductoService
    {
        private readonly SupermercadoContext _context;

        public ProductoService(SupermercadoContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<ProductoDto>>> GetProductosAsync()
        {
            try
            {
                var productos = await _context.Productos
                    .Select(p => new ProductoDto
                    {
                        IdProducto = p.IdProducto,
                        Nombre = p.Nombre,
                        UnidadMedida = p.UnidadMedida,
                        Precio = p.Precio,
                        CreatedAt = p.CreatedAt
                    })
                    .ToListAsync();

                return ApiResponse<List<ProductoDto>>.SuccessResult(productos);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<ProductoDto>>.ErrorResult($"Error al obtener productos: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ProductoDto>> GetProductoByIdAsync(int id)
        {
            try
            {
                var producto = await _context.Productos
                    .Where(p => p.IdProducto == id)
                    .Select(p => new ProductoDto
                    {
                        IdProducto = p.IdProducto,
                        Nombre = p.Nombre,
                        UnidadMedida = p.UnidadMedida,
                        Precio = p.Precio,
                        CreatedAt = p.CreatedAt
                    })
                    .FirstOrDefaultAsync();

                if (producto == null)
                {
                    return ApiResponse<ProductoDto>.ErrorResult("Producto no encontrado");
                }

                return ApiResponse<ProductoDto>.SuccessResult(producto);
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductoDto>.ErrorResult($"Error al obtener producto: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ProductoDto>> CrearProductoAsync(CrearProductoRequest request)
        {
            try
            {
                // Verificar si ya existe un producto con el mismo nombre
                var existeProducto = await _context.Productos
                    .AnyAsync(p => p.Nombre.ToLower() == request.Nombre.ToLower());

                if (existeProducto)
                {
                    return ApiResponse<ProductoDto>.ErrorResult("Ya existe un producto con ese nombre");
                }

                var producto = new Producto
                {
                    Nombre = request.Nombre,
                    UnidadMedida = request.UnidadMedida,
                    Precio = request.Precio,
                    CreatedAt = DateTime.Now
                };

                _context.Productos.Add(producto);
                await _context.SaveChangesAsync();

                var productoDto = new ProductoDto
                {
                    IdProducto = producto.IdProducto,
                    Nombre = producto.Nombre,
                    UnidadMedida = producto.UnidadMedida,
                    Precio = producto.Precio,
                    CreatedAt = producto.CreatedAt
                };

                return ApiResponse<ProductoDto>.SuccessResult(productoDto, "Producto creado exitosamente");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductoDto>.ErrorResult($"Error al crear producto: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ProductoDto>> ActualizarProductoAsync(int id, ActualizarProductoRequest request)
        {
            try
            {
                var producto = await _context.Productos.FindAsync(id);
                if (producto == null)
                {
                    return ApiResponse<ProductoDto>.ErrorResult("Producto no encontrado");
                }

                if (!string.IsNullOrEmpty(request.Nombre))
                {
                    // Verificar si ya existe otro producto con el mismo nombre
                    var existeOtroProducto = await _context.Productos
                        .AnyAsync(p => p.Nombre.ToLower() == request.Nombre.ToLower() && p.IdProducto != id);

                    if (existeOtroProducto)
                    {
                        return ApiResponse<ProductoDto>.ErrorResult("Ya existe otro producto con ese nombre");
                    }

                    producto.Nombre = request.Nombre;
                }

                if (!string.IsNullOrEmpty(request.UnidadMedida))
                {
                    producto.UnidadMedida = request.UnidadMedida;
                }

                if (request.Precio.HasValue)
                {
                    producto.Precio = request.Precio.Value;
                }

                await _context.SaveChangesAsync();

                var productoDto = new ProductoDto
                {
                    IdProducto = producto.IdProducto,
                    Nombre = producto.Nombre,
                    UnidadMedida = producto.UnidadMedida,
                    Precio = producto.Precio,
                    CreatedAt = producto.CreatedAt
                };

                return ApiResponse<ProductoDto>.SuccessResult(productoDto, "Producto actualizado exitosamente");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductoDto>.ErrorResult($"Error al actualizar producto: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> EliminarProductoAsync(int id)
        {
            try
            {
                var producto = await _context.Productos.FindAsync(id);
                if (producto == null)
                {
                    return ApiResponse<bool>.ErrorResult("Producto no encontrado");
                }

                // Verificar si el producto tiene stock en alguna bodega
                var tieneStock = await _context.BodegaProductos
                    .AnyAsync(bp => bp.ProductoId == id && bp.Stock > 0);

                if (tieneStock)
                {
                    return ApiResponse<bool>.ErrorResult("No se puede eliminar el producto porque tiene stock en alguna bodega");
                }

                // Verificar si el producto ha sido vendido
                var tieneVentas = await _context.DetallesVenta
                    .AnyAsync(dv => dv.ProductoId == id);

                if (tieneVentas)
                {
                    return ApiResponse<bool>.ErrorResult("No se puede eliminar el producto porque tiene ventas registradas");
                }

                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResult(true, "Producto eliminado exitosamente");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResult($"Error al eliminar producto: {ex.Message}");
            }
        }
    }
}