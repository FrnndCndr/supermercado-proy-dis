using Microsoft.EntityFrameworkCore;
using Shared.Data;
using Shared.Data.DTOs;

namespace ventas_service.Services
{
    public interface IVentaService
    {
        Task<ApiResponse<VentaDto>> RegistrarVentaAsync(RegistrarVentaRequest request);
        Task<ApiResponse<List<VentaDto>>> GetVentasAsync();
        Task<ApiResponse<VentaDto>> GetVentaByIdAsync(int id);
        Task<ApiResponse<List<VentaDto>>> GetVentasPorCajaAsync(int cajaId);
        Task<ApiResponse<List<VentaDto>>> GetVentasPorFechaAsync(DateTime fecha);
    }

    public class VentaService : IVentaService
    {
        private readonly SupermercadoContext _context;
        private readonly ILogger<VentaService> _logger;

        public VentaService(SupermercadoContext context, ILogger<VentaService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApiResponse<VentaDto>> RegistrarVentaAsync(RegistrarVentaRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Validar que la caja existe y está activa
                var caja = await _context.Cajas.FindAsync(request.CajaId);
                if (caja == null)
                {
                    return ApiResponse<VentaDto>.ErrorResult("Caja no encontrada");
                }

                if (!caja.Activa)
                {
                    return ApiResponse<VentaDto>.ErrorResult("La caja no está activa");
                }

                // Obtener ID de la bodega "Sala de Ventas"
                var salaVentas = await _context.Bodegas
                    .FirstOrDefaultAsync(b => b.Nombre.ToLower() == "sala de ventas");

                if (salaVentas == null)
                {
                    return ApiResponse<VentaDto>.ErrorResult("No se encontró la bodega 'Sala de Ventas'");
                }

                var venta = new Venta
                {
                    CajaId = request.CajaId,
                    Fecha = DateTime.Now,
                    Total = 0
                };

                _context.Ventas.Add(venta);
                await _context.SaveChangesAsync(); // Para obtener el ID de la venta

                var detalles = new List<DetalleVenta>();
                decimal totalVenta = 0;

                foreach (var producto in request.Productos)
                {
                    // Verificar stock en Sala de Ventas
                    var stock = await _context.BodegaProductos
                        .FirstOrDefaultAsync(bp => bp.BodegaId == salaVentas.IdBodega && bp.ProductoId == producto.ProductoId);

                    if (stock == null || stock.Stock < producto.Cantidad)
                    {
                        await transaction.RollbackAsync();
                        return ApiResponse<VentaDto>.ErrorResult($"No hay suficiente stock del producto {producto.ProductoId} en Sala de Ventas");
                    }

                    // Reducir stock
                    stock.Stock -= producto.Cantidad;
                    stock.UpdatedAt = DateTime.Now;

                    // Crear detalle de venta
                    var subtotal = producto.Cantidad * producto.PrecioUnitario;
                    var detalle = new DetalleVenta
                    {
                        VentaId = venta.IdVenta,
                        ProductoId = producto.ProductoId,
                        Cantidad = producto.Cantidad,
                        PrecioUnitario = producto.PrecioUnitario,
                        Subtotal = subtotal
                    };

                    detalles.Add(detalle);
                    totalVenta += subtotal;

                    // Registrar movimiento de stock (venta)
                    var movimiento = new MovimientoStock
                    {
                        ProductoId = producto.ProductoId,
                        BodegaOrigenId = salaVentas.IdBodega,
                        BodegaDestinoId = salaVentas.IdBodega, // En ventas, origen y destino son el mismo
                        Cantidad = producto.Cantidad,
                        TipoMovimiento = "venta",
                        Observaciones = $"Venta #{venta.IdVenta}",
                        Fecha = DateTime.Now
                    };

                    _context.MovimientosStock.Add(movimiento);
                }

                venta.Total = totalVenta;
                _context.DetallesVenta.AddRange(detalles);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Cargar datos completos para respuesta
                var ventaCompleta = await GetVentaCompletaAsync(venta.IdVenta);
                return ApiResponse<VentaDto>.SuccessResult(ventaCompleta!, "Venta registrada exitosamente");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error al registrar venta");
                return ApiResponse<VentaDto>.ErrorResult($"Error al registrar venta: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<VentaDto>>> GetVentasAsync()
        {
            try
            {
                var ventas = await _context.Ventas
                    .Include(v => v.Caja)
                    .Include(v => v.DetallesVenta)
                        .ThenInclude(dv => dv.Producto)
                    .OrderByDescending(v => v.Fecha)
                    .Select(v => new VentaDto
                    {
                        IdVenta = v.IdVenta,
                        CajaId = v.CajaId,
                        NumeroCaja = v.Caja.NumeroCaja,
                        Fecha = v.Fecha,
                        Total = v.Total,
                        Detalles = v.DetallesVenta.Select(dv => new DetalleVentaDto
                        {
                            IdDetalle = dv.IdDetalle,
                            ProductoId = dv.ProductoId,
                            NombreProducto = dv.Producto.Nombre,
                            UnidadMedida = dv.Producto.UnidadMedida,
                            Cantidad = dv.Cantidad,
                            PrecioUnitario = dv.PrecioUnitario,
                            Subtotal = dv.Subtotal
                        }).ToList()
                    })
                    .ToListAsync();

                return ApiResponse<List<VentaDto>>.SuccessResult(ventas);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<VentaDto>>.ErrorResult($"Error al obtener ventas: {ex.Message}");
            }
        }

        public async Task<ApiResponse<VentaDto>> GetVentaByIdAsync(int id)
        {
            try
            {
                var venta = await GetVentaCompletaAsync(id);
                if (venta == null)
                {
                    return ApiResponse<VentaDto>.ErrorResult("Venta no encontrada");
                }

                return ApiResponse<VentaDto>.SuccessResult(venta);
            }
            catch (Exception ex)
            {
                return ApiResponse<VentaDto>.ErrorResult($"Error al obtener venta: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<VentaDto>>> GetVentasPorCajaAsync(int cajaId)
        {
            try
            {
                var ventas = await _context.Ventas
                    .Where(v => v.CajaId == cajaId)
                    .Include(v => v.Caja)
                    .Include(v => v.DetallesVenta)
                        .ThenInclude(dv => dv.Producto)
                    .OrderByDescending(v => v.Fecha)
                    .Select(v => new VentaDto
                    {
                        IdVenta = v.IdVenta,
                        CajaId = v.CajaId,
                        NumeroCaja = v.Caja.NumeroCaja,
                        Fecha = v.Fecha,
                        Total = v.Total,
                        Detalles = v.DetallesVenta.Select(dv => new DetalleVentaDto
                        {
                            IdDetalle = dv.IdDetalle,
                            ProductoId = dv.ProductoId,
                            NombreProducto = dv.Producto.Nombre,
                            UnidadMedida = dv.Producto.UnidadMedida,
                            Cantidad = dv.Cantidad,
                            PrecioUnitario = dv.PrecioUnitario,
                            Subtotal = dv.Subtotal
                        }).ToList()
                    })
                    .ToListAsync();

                return ApiResponse<List<VentaDto>>.SuccessResult(ventas);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<VentaDto>>.ErrorResult($"Error al obtener ventas por caja: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<VentaDto>>> GetVentasPorFechaAsync(DateTime fecha)
        {
            try
            {
                var fechaInicio = fecha.Date;
                var fechaFin = fechaInicio.AddDays(1);

                var ventas = await _context.Ventas
                    .Where(v => v.Fecha >= fechaInicio && v.Fecha < fechaFin)
                    .Include(v => v.Caja)
                    .Include(v => v.DetallesVenta)
                        .ThenInclude(dv => dv.Producto)
                    .OrderByDescending(v => v.Fecha)
                    .Select(v => new VentaDto
                    {
                        IdVenta = v.IdVenta,
                        CajaId = v.CajaId,
                        NumeroCaja = v.Caja.NumeroCaja,
                        Fecha = v.Fecha,
                        Total = v.Total,
                        Detalles = v.DetallesVenta.Select(dv => new DetalleVentaDto
                        {
                            IdDetalle = dv.IdDetalle,
                            ProductoId = dv.ProductoId,
                            NombreProducto = dv.Producto.Nombre,
                            UnidadMedida = dv.Producto.UnidadMedida,
                            Cantidad = dv.Cantidad,
                            PrecioUnitario = dv.PrecioUnitario,
                            Subtotal = dv.Subtotal
                        }).ToList()
                    })
                    .ToListAsync();

                return ApiResponse<List<VentaDto>>.SuccessResult(ventas);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<VentaDto>>.ErrorResult($"Error al obtener ventas por fecha: {ex.Message}");
            }
        }

        private async Task<VentaDto?> GetVentaCompletaAsync(int ventaId)
        {
            return await _context.Ventas
                .Where(v => v.IdVenta == ventaId)
                .Include(v => v.Caja)
                .Include(v => v.DetallesVenta)
                    .ThenInclude(dv => dv.Producto)
                .Select(v => new VentaDto
                {
                    IdVenta = v.IdVenta,
                    CajaId = v.CajaId,
                    NumeroCaja = v.Caja.NumeroCaja,
                    Fecha = v.Fecha,
                    Total = v.Total,
                    Detalles = v.DetallesVenta.Select(dv => new DetalleVentaDto
                    {
                        IdDetalle = dv.IdDetalle,
                        ProductoId = dv.ProductoId,
                        NombreProducto = dv.Producto.Nombre,
                        UnidadMedida = dv.Producto.UnidadMedida,
                        Cantidad = dv.Cantidad,
                        PrecioUnitario = dv.PrecioUnitario,
                        Subtotal = dv.Subtotal
                    }).ToList()
                })
                .FirstOrDefaultAsync();
        }
    }
}