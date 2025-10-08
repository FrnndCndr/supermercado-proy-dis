using Microsoft.EntityFrameworkCore;
using Shared.Data;
using Shared.Data.DTOs;

namespace ventas_service.Services
{
    public interface IReporteService
    {
        Task<ApiResponse<ReporteVentasDto>> GetVentasDiariasAsync(DateTime? fecha = null);
        Task<ApiResponse<ReporteVentasDto>> GetVentasPorCajaAsync(int cajaId, DateTime? fecha = null);
        Task<ApiResponse<List<ProductoVendidoDto>>> GetProductosMasVendidosAsync(DateTime? fechaInicio = null, DateTime? fechaFin = null);
    }

    public class ReporteService : IReporteService
    {
        private readonly SupermercadoContext _context;

        public ReporteService(SupermercadoContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<ReporteVentasDto>> GetVentasDiariasAsync(DateTime? fecha = null)
        {
            try
            {
                var fechaConsulta = fecha?.Date ?? DateTime.Today;
                var fechaInicio = fechaConsulta;
                var fechaFin = fechaInicio.AddDays(1);

                var ventas = await _context.Ventas
                    .Where(v => v.Fecha >= fechaInicio && v.Fecha < fechaFin)
                    .Include(v => v.Caja)
                    .Include(v => v.DetallesVenta)
                        .ThenInclude(dv => dv.Producto)
                    .ToListAsync();

                var reporte = new ReporteVentasDto
                {
                    Fecha = fechaConsulta,
                    TotalVentas = ventas.Sum(v => v.Total),
                    CantidadVentas = ventas.Count,
                    Ventas = ventas.Select(v => new VentaDto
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
                    }).ToList()
                };

                return ApiResponse<ReporteVentasDto>.SuccessResult(reporte);
            }
            catch (Exception ex)
            {
                return ApiResponse<ReporteVentasDto>.ErrorResult($"Error al generar reporte diario: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ReporteVentasDto>> GetVentasPorCajaAsync(int cajaId, DateTime? fecha = null)
        {
            try
            {
                var fechaConsulta = fecha?.Date ?? DateTime.Today;
                var fechaInicio = fechaConsulta;
                var fechaFin = fechaInicio.AddDays(1);

                var ventas = await _context.Ventas
                    .Where(v => v.CajaId == cajaId && v.Fecha >= fechaInicio && v.Fecha < fechaFin)
                    .Include(v => v.Caja)
                    .Include(v => v.DetallesVenta)
                        .ThenInclude(dv => dv.Producto)
                    .ToListAsync();

                var reporte = new ReporteVentasDto
                {
                    Fecha = fechaConsulta,
                    TotalVentas = ventas.Sum(v => v.Total),
                    CantidadVentas = ventas.Count,
                    Ventas = ventas.Select(v => new VentaDto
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
                    }).ToList()
                };

                return ApiResponse<ReporteVentasDto>.SuccessResult(reporte);
            }
            catch (Exception ex)
            {
                return ApiResponse<ReporteVentasDto>.ErrorResult($"Error al generar reporte por caja: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<ProductoVendidoDto>>> GetProductosMasVendidosAsync(DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            try
            {
                var inicio = fechaInicio ?? DateTime.Today.AddDays(-30); // Últimos 30 días por defecto
                var fin = fechaFin ?? DateTime.Today.AddDays(1);

                var productosVendidos = await _context.DetallesVenta
                    .Where(dv => dv.Venta.Fecha >= inicio && dv.Venta.Fecha < fin)
                    .Include(dv => dv.Producto)
                    .GroupBy(dv => new { dv.ProductoId, dv.Producto.Nombre })
                    .Select(g => new ProductoVendidoDto
                    {
                        ProductoId = g.Key.ProductoId,
                        NombreProducto = g.Key.Nombre,
                        CantidadVendida = g.Sum(dv => dv.Cantidad),
                        TotalVentas = g.Sum(dv => dv.Subtotal),
                        NumeroVentas = g.Count()
                    })
                    .OrderByDescending(p => p.CantidadVendida)
                    .ToListAsync();

                return ApiResponse<List<ProductoVendidoDto>>.SuccessResult(productosVendidos);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<ProductoVendidoDto>>.ErrorResult($"Error al obtener productos más vendidos: {ex.Message}");
            }
        }
    }
}