using Shared.Data.DTOs;
using System.Text.Json;
using System.Text;

namespace bodega_frontend.Services
{
    public class ProductoApiService : IProductoApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public ProductoApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<ApiResponse<List<ProductoDto>>> GetProductosAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/Productos");
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<List<ProductoDto>>>(content, _jsonOptions);
                    return result ?? ApiResponse<List<ProductoDto>>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<List<ProductoDto>>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<ProductoDto>>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ProductoDto>> GetProductoByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/Productos/{id}");
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<ProductoDto>>(content, _jsonOptions);
                    return result ?? ApiResponse<ProductoDto>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<ProductoDto>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductoDto>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ProductoDto>> CreateProductoAsync(CrearProductoRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("api/Productos", content);
                var responseContent = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<ProductoDto>>(responseContent, _jsonOptions);
                    return result ?? ApiResponse<ProductoDto>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<ProductoDto>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductoDto>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ProductoDto>> UpdateProductoAsync(int id, ActualizarProductoRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PutAsync($"api/Productos/{id}", content);
                var responseContent = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<ProductoDto>>(responseContent, _jsonOptions);
                    return result ?? ApiResponse<ProductoDto>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<ProductoDto>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductoDto>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> DeleteProductoAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/Productos/{id}");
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

        public async Task<ApiResponse<ProductoDto>> UpdatePrecioAsync(int id, ActualizarPrecioRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PutAsync($"api/Productos/{id}/precio", content);
                var responseContent = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<ProductoDto>>(responseContent, _jsonOptions);
                    return result ?? ApiResponse<ProductoDto>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<ProductoDto>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductoDto>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }
    }
}