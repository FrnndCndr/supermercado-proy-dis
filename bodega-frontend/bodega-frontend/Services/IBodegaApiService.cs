using Shared.Data.DTOs;

namespace bodega_frontend.Services
{
    public interface IBodegaApiService
    {
        Task<ApiResponse<List<BodegaDto>>> GetBodegasAsync();
        Task<ApiResponse<BodegaDto>> GetBodegaByIdAsync(int id);
        Task<ApiResponse<BodegaDto>> CreateBodegaAsync(CrearBodegaRequest request);
        Task<ApiResponse<BodegaDto>> UpdateBodegaAsync(int id, CrearBodegaRequest request);
        Task<ApiResponse<bool>> DeleteBodegaAsync(int id);
        Task<ApiResponse<List<StockBodegaDto>>> GetStockBodegaAsync(int bodegaId);
        Task<ApiResponse<StockBodegaDto>> UpdateStockAsync(int bodegaId, int productoId, ActualizarStockRequest request);
        Task<ApiResponse<MovimientoDto>> TransferirStockAsync(TransferirStockRequest request);
    }
}