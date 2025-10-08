using Microsoft.EntityFrameworkCore;
using Shared.Data;
using Shared.Data.DTOs;

namespace ventas_service.Services
{
    public interface ISalaVentasService
    {
        Task<ApiResponse<List<StockBodegaDto>>> GetStockSalaVentasAsync();
        Task<ApiResponse<StockBodegaDto>> GetStockProductoSalaVentasAsync(int productoId);
    }

    public class SalaVentasService : ISalaVentasService
    {
        private readonly SupermercadoContext _context;

        public SalaVentasService(SupermercadoContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<StockBodegaDto>>> GetStockSalaVentasAsync()
        {
            try
            {
                var salaVentas = await _context.Bodegas
                    .FirstOrDefaultAsync(b => b.Nombre.ToLower() == "sala de ventas");

                if (salaVentas == null)
                {
                    return ApiResponse<List<StockBodegaDto>>.ErrorResult("No se encontró la bodega 'Sala de Ventas'");
                }

                var stock = await _context.BodegaProductos
                    .Where(bp => bp.BodegaId == salaVentas.IdBodega)
                    .Include(bp => bp.Producto)
                    .Select(bp => new StockBodegaDto
                    {
                        IdBodegaProducto = bp.IdBodegaProducto,
                        ProductoId = bp.ProductoId,
                        NombreProducto = bp.Producto.Nombre,
                        UnidadMedida = bp.Producto.UnidadMedida,
                        Stock = bp.Stock,
                        Precio = bp.Producto.Precio,
                        UpdatedAt = bp.UpdatedAt
                    })
                    .ToListAsync();

                return ApiResponse<List<StockBodegaDto>>.SuccessResult(stock);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<StockBodegaDto>>.ErrorResult($"Error al obtener stock de Sala de Ventas: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StockBodegaDto>> GetStockProductoSalaVentasAsync(int productoId)
        {
            try
            {
                var salaVentas = await _context.Bodegas
                    .FirstOrDefaultAsync(b => b.Nombre.ToLower() == "sala de ventas");

                if (salaVentas == null)
                {
                    return ApiResponse<StockBodegaDto>.ErrorResult("No se encontró la bodega 'Sala de Ventas'");
                }

                var stock = await _context.BodegaProductos
                    .Where(bp => bp.BodegaId == salaVentas.IdBodega && bp.ProductoId == productoId)
                    .Include(bp => bp.Producto)
                    .Select(bp => new StockBodegaDto
                    {
                        IdBodegaProducto = bp.IdBodegaProducto,
                        ProductoId = bp.ProductoId,
                        NombreProducto = bp.Producto.Nombre,
                        UnidadMedida = bp.Producto.UnidadMedida,
                        Stock = bp.Stock,
                        Precio = bp.Producto.Precio,
                        UpdatedAt = bp.UpdatedAt
                    })
                    .FirstOrDefaultAsync();

                if (stock == null)
                {
                    return ApiResponse<StockBodegaDto>.ErrorResult("No se encontró stock para este producto en Sala de Ventas");
                }

                return ApiResponse<StockBodegaDto>.SuccessResult(stock);
            }
            catch (Exception ex)
            {
                return ApiResponse<StockBodegaDto>.ErrorResult($"Error al obtener stock del producto en Sala de Ventas: {ex.Message}");
            }
        }
    }
}