using Shared.Data.DTOs;
using System.Text.Json;
using System.Text;

namespace ventas_frontend.Services
{
    public class VentaApiService : IVentaApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public VentaApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<ApiResponse<List<VentaDto>>> GetVentasAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/Ventas");
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<List<VentaDto>>>(content, _jsonOptions);
                    return result ?? ApiResponse<List<VentaDto>>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<List<VentaDto>>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<VentaDto>>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<VentaDto>> GetVentaByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/Ventas/{id}");
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<VentaDto>>(content, _jsonOptions);
                    return result ?? ApiResponse<VentaDto>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<VentaDto>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<VentaDto>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<VentaDto>> CreateVentaAsync(CrearVentaRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(request, _jsonOptions);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("api/Ventas", content);
                var responseContent = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<VentaDto>>(responseContent, _jsonOptions);
                    return result ?? ApiResponse<VentaDto>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<VentaDto>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<VentaDto>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<ProductoSalaVentasDto>>> GetProductosSalaVentasAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/SalaVentas/productos");
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<List<ProductoSalaVentasDto>>>(content, _jsonOptions);
                    return result ?? ApiResponse<List<ProductoSalaVentasDto>>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<List<ProductoSalaVentasDto>>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<ProductoSalaVentasDto>>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }
    }

    public class CajaApiService : ICajaApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public CajaApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<ApiResponse<List<CajaDto>>> GetCajasAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("api/Cajas");
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<List<CajaDto>>>(content, _jsonOptions);
                    return result ?? ApiResponse<List<CajaDto>>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<List<CajaDto>>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<CajaDto>>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CajaDto>> GetCajaByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/Cajas/{id}");
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<CajaDto>>(content, _jsonOptions);
                    return result ?? ApiResponse<CajaDto>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<CajaDto>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<CajaDto>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }
    }

    public class ReporteApiService : IReporteApiService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public ReporteApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<ApiResponse<List<ReporteVentaDto>>> GetReporteVentasAsync(DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            try
            {
                var url = "api/Reportes/ventas";
                if (fechaInicio.HasValue && fechaFin.HasValue)
                {
                    url += $"?fechaInicio={fechaInicio:yyyy-MM-dd}&fechaFin={fechaFin:yyyy-MM-dd}";
                }

                var response = await _httpClient.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<List<ReporteVentaDto>>>(content, _jsonOptions);
                    return result ?? ApiResponse<List<ReporteVentaDto>>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<List<ReporteVentaDto>>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<ReporteVentaDto>>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ReporteTotalDto>> GetResumenVentasAsync(DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            try
            {
                var url = "api/Reportes/resumen";
                if (fechaInicio.HasValue && fechaFin.HasValue)
                {
                    url += $"?fechaInicio={fechaInicio:yyyy-MM-dd}&fechaFin={fechaFin:yyyy-MM-dd}";
                }

                var response = await _httpClient.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();
                
                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ApiResponse<ReporteTotalDto>>(content, _jsonOptions);
                    return result ?? ApiResponse<ReporteTotalDto>.ErrorResult("Error al deserializar la respuesta");
                }
                
                return ApiResponse<ReporteTotalDto>.ErrorResult($"Error del servidor: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                return ApiResponse<ReporteTotalDto>.ErrorResult($"Error de conexión: {ex.Message}");
            }
        }
    }
}