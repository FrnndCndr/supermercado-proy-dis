using Shared.Data.DTOs;

namespace ventas_frontend.Services
{
    public interface IVentaApiService
    {
        Task<ApiResponse<List<VentaDto>>> GetVentasAsync();
        Task<ApiResponse<VentaDto>> GetVentaByIdAsync(int id);
        Task<ApiResponse<VentaDto>> CreateVentaAsync(CrearVentaRequest request);
        Task<ApiResponse<List<ProductoSalaVentasDto>>> GetProductosSalaVentasAsync();
    }

    public interface ICajaApiService
    {
        Task<ApiResponse<List<CajaDto>>> GetCajasAsync();
        Task<ApiResponse<CajaDto>> GetCajaByIdAsync(int id);
    }

    public interface IReporteApiService
    {
        Task<ApiResponse<List<ReporteVentaDto>>> GetReporteVentasAsync(DateTime? fechaInicio = null, DateTime? fechaFin = null);
        Task<ApiResponse<ReporteTotalDto>> GetResumenVentasAsync(DateTime? fechaInicio = null, DateTime? fechaFin = null);
    }
}