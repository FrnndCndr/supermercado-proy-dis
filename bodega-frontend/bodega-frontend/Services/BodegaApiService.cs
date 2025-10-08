using Shared.Data.DTOs;
using System.Text.Json;
using System.Text;

namespace bodega_frontend.Services
{
    public class BodegaApiService : IBodegaApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public BodegaApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<ApiResponse<List<BodegaDto>>> GetBodegasAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/Bodegas");
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<List<BodegaDto>>>(content, _jsonOptions);
                    return result ?? ApiResponse<List<BodegaDto>>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<List<BodegaDto>>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<BodegaDto>>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<BodegaDto>> GetBodegaByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/Bodegas/{id}");
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<BodegaDto>>(content, _jsonOptions);
                    return result ?? ApiResponse<BodegaDto>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<BodegaDto>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<BodegaDto>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<BodegaDto>> CreateBodegaAsync(CrearBodegaRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("api/Bodegas", content);
                var responseContent = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<BodegaDto>>(responseContent, _jsonOptions);
                    return result ?? ApiResponse<BodegaDto>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<BodegaDto>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<BodegaDto>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<BodegaDto>> UpdateBodegaAsync(int id, CrearBodegaRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PutAsync($"api/Bodegas/{id}", content);
                var responseContent = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<BodegaDto>>(responseContent, _jsonOptions);
                    return result ?? ApiResponse<BodegaDto>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<BodegaDto>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<BodegaDto>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> DeleteBodegaAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/Bodegas/{id}");
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<bool>>(content, _jsonOptions);
                    return result ?? ApiResponse<bool>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<bool>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<StockBodegaDto>>> GetStockBodegaAsync(int bodegaId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/Bodegas/{bodegaId}/stock");
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<List<StockBodegaDto>>>(content, _jsonOptions);
                    return result ?? ApiResponse<List<StockBodegaDto>>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<List<StockBodegaDto>>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<StockBodegaDto>>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<StockBodegaDto>> UpdateStockAsync(int bodegaId, int productoId, ActualizarStockRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PutAsync($"api/Bodegas/{bodegaId}/productos/{productoId}/stock", content);
                var responseContent = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<StockBodegaDto>>(responseContent, _jsonOptions);
                    return result ?? ApiResponse<StockBodegaDto>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<StockBodegaDto>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<StockBodegaDto>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<MovimientoDto>> TransferirStockAsync(TransferirStockRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("api/Movimientos/transferir", content);
                var responseContent = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<MovimientoDto>>(responseContent, _jsonOptions);
                    return result ?? ApiResponse<MovimientoDto>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<MovimientoDto>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<MovimientoDto>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }
    }
}