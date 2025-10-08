using Microsoft.EntityFrameworkCore;
using Shared.Data;
using Shared.Data.DTOs;

namespace ventas_service.Services
{
    public interface IPrecioService
    {
        Task<ApiResponse<ProductoDto>> ActualizarPrecioAsync(int productoId, ActualizarPrecioRequest request);
        Task<ApiResponse<decimal>> GetPrecioProductoAsync(int productoId);
    }

    public class PrecioService : IPrecioService
    {
        private readonly SupermercadoContext _context;

        public PrecioService(SupermercadoContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<ProductoDto>> ActualizarPrecioAsync(int productoId, ActualizarPrecioRequest request)
        {
            try
            {
                var producto = await _context.Productos.FindAsync(productoId);
                if (producto == null)
                {
                    return ApiResponse<ProductoDto>.ErrorResult("Producto no encontrado");
                }

                producto.Precio = request.Precio;
                await _context.SaveChangesAsync();

                var productoDto = new ProductoDto
                {
                    IdProducto = producto.IdProducto,
                    Nombre = producto.Nombre,
                    UnidadMedida = producto.UnidadMedida,
                    Precio = producto.Precio,
                    CreatedAt = producto.CreatedAt
                };

                return ApiResponse<ProductoDto>.SuccessResult(productoDto, "Precio actualizado exitosamente");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductoDto>.ErrorResult($"Error al actualizar precio: {ex.Message}");
            }
        }

        public async Task<ApiResponse<decimal>> GetPrecioProductoAsync(int productoId)
        {
            try
            {
                var producto = await _context.Productos.FindAsync(productoId);
                if (producto == null)
                {
                    return ApiResponse<decimal>.ErrorResult("Producto no encontrado");
                }

                return ApiResponse<decimal>.SuccessResult(producto.Precio);
            }
            catch (Exception ex)
            {
                return ApiResponse<decimal>.ErrorResult($"Error al obtener precio: {ex.Message}");
            }
        }
    }
}