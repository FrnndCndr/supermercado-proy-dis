using Shared.Data.DTOs;

namespace bodega_frontend.Services
{
    public interface IProductoApiService
    {
        Task<ApiResponse<List<ProductoDto>>> GetProductosAsync();
        Task<ApiResponse<ProductoDto>> GetProductoByIdAsync(int id);
        Task<ApiResponse<ProductoDto>> CreateProductoAsync(CrearProductoRequest request);
        Task<ApiResponse<ProductoDto>> UpdateProductoAsync(int id, ActualizarProductoRequest request);
        Task<ApiResponse<bool>> DeleteProductoAsync(int id);
        Task<ApiResponse<ProductoDto>> UpdatePrecioAsync(int id, ActualizarPrecioRequest request);
    }
}