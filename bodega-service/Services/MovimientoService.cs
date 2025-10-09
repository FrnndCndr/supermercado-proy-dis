using Microsoft.EntityFrameworkCore;
using Shared.Data;
using Shared.Data.DTOs;

namespace bodega_service.Services
{
    public interface IMovimientoService
    {
        Task<ApiResponse<MovimientoDto>> TransferirStockAsync(TransferirStockRequest request);
        Task<ApiResponse<List<MovimientoDto>>> GetMovimientosAsync();
        Task<ApiResponse<List<CargarStockRequest>>> CargarStockDesdeJsonAsync(IFormFile archivo);
    }

    public class MovimientoService : IMovimientoService
    {
        private readonly SupermercadoContext _context;
        private readonly ILogger<MovimientoService> _logger;

        public MovimientoService(SupermercadoContext context, ILogger<MovimientoService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse<MovimientoDto>> TransferirStockAsync(TransferirStockRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Validaciones
                if (request.BodegaOrigenId == request.BodegaDestinoId)
                {
                    return ApiResponse<MovimientoDto>.ErrorResult("La bodega origen y destino no pueden ser la misma");
                }

                // Verificar que existan las bodegas y el producto
                var existeProducto = await _context.Productos.AnyAsync(p => p.IdProducto == request.ProductoId);
                var existeBodegaOrigen = await _context.Bodegas.AnyAsync(b => b.IdBodega == request.BodegaOrigenId);
                var existeBodegaDestino = await _context.Bodegas.AnyAsync(b => b.IdBodega == request.BodegaDestinoId);

                if (!existeProducto)
                {
                    return ApiResponse<MovimientoDto>.ErrorResult("Producto no encontrado");
                }

                if (!existeBodegaOrigen)
                {
                    return ApiResponse<MovimientoDto>.ErrorResult("Bodega origen no encontrada");
                }

                if (!existeBodegaDestino)
                {
                    return ApiResponse<MovimientoDto>.ErrorResult("Bodega destino no encontrada");
                }

                // Obtener stock origen
                var stockOrigen = await _context.BodegaProductos
                    .FirstOrDefaultAsync(bp => bp.BodegaId == request.BodegaOrigenId && bp.ProductoId == request.ProductoId);

                if (stockOrigen == null || stockOrigen.Stock < request.Cantidad)
                {
                    return ApiResponse<MovimientoDto>.ErrorResult("No hay suficiente stock en la bodega origen");
                }

                // Obtener o crear stock destino
                var stockDestino = await _context.BodegaProductos
                    .FirstOrDefaultAsync(bp => bp.BodegaId == request.BodegaDestinoId && bp.ProductoId == request.ProductoId);

                if (stockDestino == null)
                {
                    stockDestino = new BodegaProducto
                    {
                        BodegaId = request.BodegaDestinoId,
                        ProductoId = request.ProductoId,
                        Stock = 0,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    _context.BodegaProductos.Add(stockDestino);
                }

                // Realizar transferencia
                stockOrigen.Stock -= request.Cantidad;
                stockOrigen.UpdatedAt = DateTime.Now;

                stockDestino.Stock += request.Cantidad;
                stockDestino.UpdatedAt = DateTime.Now;

                // Registrar movimiento
                var movimiento = new MovimientoStock
                {
                    ProductoId = request.ProductoId,
                    BodegaOrigenId = request.BodegaOrigenId,
                    BodegaDestinoId = request.BodegaDestinoId,
                    Cantidad = request.Cantidad,
                    TipoMovimiento = "transferencia",
                    Observaciones = "Transferencia entre bodegas",
                    Fecha = DateTime.Now
                };

                _context.MovimientosStock.Add(movimiento);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Crear DTO para la respuesta
                var movimientoDto = new MovimientoDto
                {
                    Id = movimiento.IdMovimiento,
                    ProductoId = movimiento.ProductoId,
                    BodegaOrigenId = movimiento.BodegaOrigenId,
                    BodegaDestinoId = movimiento.BodegaDestinoId,
                    Cantidad = movimiento.Cantidad,
                    Fecha = movimiento.Fecha
                };

                return ApiResponse<MovimientoDto>.SuccessResult(movimientoDto, "Transferencia realizada exitosamente");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error al transferir stock");
                return ApiResponse<MovimientoDto>.ErrorResult($"Error al transferir stock: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<MovimientoDto>>> GetMovimientosAsync()
        {
            try
            {
                var movimientos = await _context.MovimientosStock
                    .Include(m => m.Producto)
                    .Include(m => m.BodegaOrigen)
                    .Include(m => m.BodegaDestino)
                    .OrderByDescending(m => m.Fecha)
                    .Select(m => new MovimientoDto
                    {
                        Id = m.IdMovimiento,
                        ProductoId = m.ProductoId,
                        NombreProducto = m.Producto.Nombre,
                        BodegaOrigenId = m.BodegaOrigenId,
                        NombreBodegaOrigen = m.BodegaOrigen.Nombre,
                        BodegaDestinoId = m.BodegaDestinoId,
                        NombreBodegaDestino = m.BodegaDestino.Nombre,
                        Cantidad = m.Cantidad,
                        Fecha = m.Fecha
                    })
                    .ToListAsync();

                return ApiResponse<List<MovimientoDto>>.SuccessResult(movimientos);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<MovimientoDto>>.ErrorResult($"Error al obtener movimientos: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<CargarStockRequest>>> CargarStockDesdeJsonAsync(IFormFile archivo)
        {
            try
            {
                if (archivo == null || archivo.Length == 0)
                {
                    return ApiResponse<List<CargarStockRequest>>.ErrorResult("No se proporcionó archivo");
                }

                if (!archivo.FileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                {
                    return ApiResponse<List<CargarStockRequest>>.ErrorResult("El archivo debe ser JSON");
                }

                using var stream = archivo.OpenReadStream();
                using var reader = new StreamReader(stream);
                var jsonContent = await reader.ReadToEndAsync();

                var solicitudes = System.Text.Json.JsonSerializer.Deserialize<List<CargarStockRequest>>(jsonContent, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (solicitudes == null || !solicitudes.Any())
                {
                    return ApiResponse<List<CargarStockRequest>>.ErrorResult("El archivo JSON está vacío o no tiene el formato correcto");
                }

                var errores = new List<string>();
                var procesados = new List<CargarStockRequest>();

                foreach (var solicitud in solicitudes)
                {
                    try
                    {
                        // Validar que existan producto y bodega
                        var existeProducto = await _context.Productos.AnyAsync(p => p.IdProducto == solicitud.ProductoId);
                        var existeBodega = await _context.Bodegas.AnyAsync(b => b.IdBodega == solicitud.BodegaId);

                        if (!existeProducto)
                        {
                            errores.Add($"Producto con ID {solicitud.ProductoId} no encontrado");
                            continue;
                        }

                        if (!existeBodega)
                        {
                            errores.Add($"Bodega con ID {solicitud.BodegaId} no encontrada");
                            continue;
                        }

                        // Obtener o crear registro de stock
                        var bodegaProducto = await _context.BodegaProductos
                            .FirstOrDefaultAsync(bp => bp.BodegaId == solicitud.BodegaId && bp.ProductoId == solicitud.ProductoId);

                        if (bodegaProducto == null)
                        {
                            bodegaProducto = new BodegaProducto
                            {
                                BodegaId = solicitud.BodegaId,
                                ProductoId = solicitud.ProductoId,
                                Stock = 0,
                                CreatedAt = DateTime.Now,
                                UpdatedAt = DateTime.Now
                            };
                            _context.BodegaProductos.Add(bodegaProducto);
                        }

                        bodegaProducto.Stock += solicitud.Cantidad;
                        bodegaProducto.UpdatedAt = DateTime.Now;

                        procesados.Add(solicitud);
                    }
                    catch (Exception ex)
                    {
                        errores.Add($"Error procesando producto {solicitud.ProductoId}: {ex.Message}");
                    }
                }

                if (procesados.Any())
                {
                    await _context.SaveChangesAsync();
                }

                if (errores.Any())
                {
                    return ApiResponse<List<CargarStockRequest>>.ErrorResult(
                        $"Se procesaron {procesados.Count} registros con {errores.Count} errores", 
                        errores);
                }

                return ApiResponse<List<CargarStockRequest>>.SuccessResult(procesados, 
                    $"Se procesaron exitosamente {procesados.Count} registros");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<CargarStockRequest>>.ErrorResult($"Error al procesar archivo: {ex.Message}");
            }
        }
    }
}