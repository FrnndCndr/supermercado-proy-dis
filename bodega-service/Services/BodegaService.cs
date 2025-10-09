using Microsoft.EntityFrameworkCore;
using Shared.Data;
using Shared.Data.DTOs;

namespace bodega_service.Services
{
    public interface IBodegaService
    {
        Task<ApiResponse<List<BodegaDto>>> GetBodegasAsync();
        Task<ApiResponse<BodegaDto>> GetBodegaByIdAsync(int id);
        Task<ApiResponse<BodegaDto>> CrearBodegaAsync(CrearBodegaRequest request);
        Task<ApiResponse<BodegaDto>> ActualizarBodegaAsync(int id, CrearBodegaRequest request);
        Task<ApiResponse<bool>> EliminarBodegaAsync(int id);
        Task<ApiResponse<List<StockBodegaDto>>> GetStockBodegaAsync(int bodegaId);
        Task<ApiResponse<StockBodegaDto>> GetStockProductoEnBodegaAsync(int bodegaId, int productoId);
        Task<ApiResponse<StockBodegaDto>> ActualizarStockAsync(int bodegaId, int productoId, ActualizarStockRequest request);
    }

    public class BodegaService : IBodegaService
    {
        private readonly SupermercadoContext _context;

        public BodegaService(SupermercadoContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<BodegaDto>>> GetBodegasAsync()
        {
            try
            {
                var bodegas = await _context.Bodegas
                    .Select(b => new BodegaDto
                    {
                        IdBodega = b.IdBodega,
                        SupermercadoId = b.SupermercadoId,
                        Nombre = b.Nombre,
                        Descripcion = b.Descripcion,
                        CreatedAt = b.CreatedAt
                    })
                    .ToListAsync();

                return ApiResponse<List<BodegaDto>>.SuccessResult(bodegas);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<BodegaDto>>.ErrorResult($"Error al obtener bodegas: {ex.Message}");
            }
        }

        public async Task<ApiResponse<BodegaDto>> GetBodegaByIdAsync(int id)
        {
            try
            {
                var bodega = await _context.Bodegas
                    .Where(b => b.IdBodega == id)
                    .Select(b => new BodegaDto
                    {
                        IdBodega = b.IdBodega,
                        SupermercadoId = b.SupermercadoId,
                        Nombre = b.Nombre,
                        Descripcion = b.Descripcion,
                        CreatedAt = b.CreatedAt
                    })
                    .FirstOrDefaultAsync();

                if (bodega == null)
                {
                    return ApiResponse<BodegaDto>.ErrorResult("Bodega no encontrada");
                }

                return ApiResponse<BodegaDto>.SuccessResult(bodega);
            }
            catch (Exception ex)
            {
                return ApiResponse<BodegaDto>.ErrorResult($"Error al obtener bodega: {ex.Message}");
            }
        }

        public async Task<ApiResponse<BodegaDto>> CrearBodegaAsync(CrearBodegaRequest request)
        {
            try
            {
                // Verificar si existe el supermercado
                var existeSupermercado = await _context.Supermercados
                    .AnyAsync(s => s.IdSupermercado == request.SupermercadoId);

                if (!existeSupermercado)
                {
                    return ApiResponse<BodegaDto>.ErrorResult("Supermercado no encontrado");
                }

                var bodega = new Bodega
                {
                    SupermercadoId = request.SupermercadoId,
                    Nombre = request.Nombre,
                    Descripcion = request.Descripcion,
                    CreatedAt = DateTime.Now
                };

                _context.Bodegas.Add(bodega);
                await _context.SaveChangesAsync();

                var bodegaDto = new BodegaDto
                {
                    IdBodega = bodega.IdBodega,
                    SupermercadoId = bodega.SupermercadoId,
                    Nombre = bodega.Nombre,
                    Descripcion = bodega.Descripcion,
                    CreatedAt = bodega.CreatedAt
                };

                return ApiResponse<BodegaDto>.SuccessResult(bodegaDto, "Bodega creada exitosamente");
            }
            catch (Exception ex)
            {
                return ApiResponse<BodegaDto>.ErrorResult($"Error al crear bodega: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<StockBodegaDto>>> GetStockBodegaAsync(int bodegaId)
        {
            try
            {
                // Verificar si existe la bodega
                var existeBodega = await _context.Bodegas.AnyAsync(b => b.IdBodega == bodegaId);
                if (!existeBodega)
                {
                    return ApiResponse<List<StockBodegaDto>>.ErrorResult("Bodega no encontrada");
                }

                var stock = await _context.BodegaProductos
                    .Where(bp => bp.BodegaId == bodegaId)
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
                return ApiResponse<List<StockBodegaDto>>.ErrorResult($"Error al obtener stock: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StockBodegaDto>> GetStockProductoEnBodegaAsync(int bodegaId, int productoId)
        {
            try
            {
                var stock = await _context.BodegaProductos
                    .Where(bp => bp.BodegaId == bodegaId && bp.ProductoId == productoId)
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
                    return ApiResponse<StockBodegaDto>.ErrorResult("No se encontró stock para este producto en la bodega");
                }

                return ApiResponse<StockBodegaDto>.SuccessResult(stock);
            }
            catch (Exception ex)
            {
                return ApiResponse<StockBodegaDto>.ErrorResult($"Error al obtener stock: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StockBodegaDto>> ActualizarStockAsync(int bodegaId, int productoId, ActualizarStockRequest request)
        {
            try
            {
                // Verificar si existe el producto y la bodega
                var existeProducto = await _context.Productos.AnyAsync(p => p.IdProducto == productoId);
                var existeBodega = await _context.Bodegas.AnyAsync(b => b.IdBodega == bodegaId);

                if (!existeProducto)
                {
                    return ApiResponse<StockBodegaDto>.ErrorResult("Producto no encontrado");
                }

                if (!existeBodega)
                {
                    return ApiResponse<StockBodegaDto>.ErrorResult("Bodega no encontrada");
                }

                var bodegaProducto = await _context.BodegaProductos
                    .Include(bp => bp.Producto)
                    .FirstOrDefaultAsync(bp => bp.BodegaId == bodegaId && bp.ProductoId == productoId);

                if (bodegaProducto == null)
                {
                    // Crear nuevo registro de stock si no existe
                    bodegaProducto = new BodegaProducto
                    {
                        BodegaId = bodegaId,
                        ProductoId = productoId,
                        Stock = 0,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    _context.BodegaProductos.Add(bodegaProducto);
                }

                // Calcular nuevo stock
                decimal nuevoStock = bodegaProducto.Stock;
                if (request.Operacion.ToLower() == "agregar")
                {
                    nuevoStock += request.Cantidad;
                }
                else if (request.Operacion.ToLower() == "quitar")
                {
                    nuevoStock -= request.Cantidad;
                    if (nuevoStock < 0)
                    {
                        return ApiResponse<StockBodegaDto>.ErrorResult("No hay suficiente stock para realizar la operación");
                    }
                }
                else
                {
                    return ApiResponse<StockBodegaDto>.ErrorResult("Operación no válida. Use 'agregar' o 'quitar'");
                }

                bodegaProducto.Stock = nuevoStock;
                bodegaProducto.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                // Recargar para obtener datos completos
                await _context.Entry(bodegaProducto).Reference(bp => bp.Producto).LoadAsync();

                var stockDto = new StockBodegaDto
                {
                    IdBodegaProducto = bodegaProducto.IdBodegaProducto,
                    ProductoId = bodegaProducto.ProductoId,
                    NombreProducto = bodegaProducto.Producto.Nombre,
                    UnidadMedida = bodegaProducto.Producto.UnidadMedida,
                    Stock = bodegaProducto.Stock,
                    Precio = bodegaProducto.Producto.Precio,
                    UpdatedAt = bodegaProducto.UpdatedAt
                };

                return ApiResponse<StockBodegaDto>.SuccessResult(stockDto, "Stock actualizado exitosamente");
            }
            catch (Exception ex)
            {
                return ApiResponse<StockBodegaDto>.ErrorResult($"Error al actualizar stock: {ex.Message}");
            }
        }

        public async Task<ApiResponse<BodegaDto>> ActualizarBodegaAsync(int id, CrearBodegaRequest request)
        {
            try
            {
                var bodega = await _context.Bodegas.FindAsync(id);
                if (bodega == null)
                {
                    return ApiResponse<BodegaDto>.ErrorResult("Bodega no encontrada");
                }

                bodega.Nombre = request.Nombre;
                bodega.Descripcion = request.Descripcion;

                await _context.SaveChangesAsync();

                var bodegaDto = new BodegaDto
                {
                    IdBodega = bodega.IdBodega,
                    SupermercadoId = bodega.SupermercadoId,
                    Nombre = bodega.Nombre,
                    Descripcion = bodega.Descripcion,
                    CreatedAt = bodega.CreatedAt
                };

                return ApiResponse<BodegaDto>.SuccessResult(bodegaDto, "Bodega actualizada exitosamente");
            }
            catch (Exception ex)
            {
                return ApiResponse<BodegaDto>.ErrorResult($"Error al actualizar bodega: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> EliminarBodegaAsync(int id)
        {
            try
            {
                var bodega = await _context.Bodegas
                    .Include(b => b.BodegaProductos)
                    .FirstOrDefaultAsync(b => b.IdBodega == id);

                if (bodega == null)
                {
                    return ApiResponse<bool>.ErrorResult("Bodega no encontrada");
                }

                // Verificar si la bodega tiene productos
                if (bodega.BodegaProductos.Any())
                {
                    return ApiResponse<bool>.ErrorResult("No se puede eliminar una bodega que contiene productos");
                }

                _context.Bodegas.Remove(bodega);
                await _context.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResult(true, "Bodega eliminada exitosamente");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResult($"Error al eliminar bodega: {ex.Message}");
            }
        }
    }
}