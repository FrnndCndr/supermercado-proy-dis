using Microsoft.EntityFrameworkCore;
using Shared.Data;
using Shared.Data.DTOs;

namespace ventas_service.Services
{
    public interface ICajaService
    {
        Task<ApiResponse<List<CajaDto>>> GetCajasAsync();
        Task<ApiResponse<CajaDto>> GetCajaByIdAsync(int id);
        Task<ApiResponse<CajaDto>> ActualizarEstadoCajaAsync(int id, ActualizarEstadoCajaRequest request);
    }

    public class CajaService : ICajaService
    {
        private readonly SupermercadoContext _context;

        public CajaService(SupermercadoContext context)
        {
            _context = context;
        }

        public async Task<ApiResponse<List<CajaDto>>> GetCajasAsync()
        {
            try
            {
                var cajas = await _context.Cajas
                    .OrderBy(c => c.NumeroCaja)
                    .Select(c => new CajaDto
                    {
                        IdCaja = c.IdCaja,
                        NumeroCaja = c.NumeroCaja,
                        Activa = c.Activa,
                        CreatedAt = c.CreatedAt
                    })
                    .ToListAsync();

                return ApiResponse<List<CajaDto>>.SuccessResult(cajas);
            }
            catch (Exception ex)
            {
                return ApiResponse<List<CajaDto>>.ErrorResult($"Error al obtener cajas: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CajaDto>> GetCajaByIdAsync(int id)
        {
            try
            {
                var caja = await _context.Cajas
                    .Where(c => c.IdCaja == id)
                    .Select(c => new CajaDto
                    {
                        IdCaja = c.IdCaja,
                        NumeroCaja = c.NumeroCaja,
                        Activa = c.Activa,
                        CreatedAt = c.CreatedAt
                    })
                    .FirstOrDefaultAsync();

                if (caja == null)
                {
                    return ApiResponse<CajaDto>.ErrorResult("Caja no encontrada");
                }

                return ApiResponse<CajaDto>.SuccessResult(caja);
            }
            catch (Exception ex)
            {
                return ApiResponse<CajaDto>.ErrorResult($"Error al obtener caja: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CajaDto>> ActualizarEstadoCajaAsync(int id, ActualizarEstadoCajaRequest request)
        {
            try
            {
                var caja = await _context.Cajas.FindAsync(id);
                if (caja == null)
                {
                    return ApiResponse<CajaDto>.ErrorResult("Caja no encontrada");
                }

                caja.Activa = request.Activa;
                await _context.SaveChangesAsync();

                var cajaDto = new CajaDto
                {
                    IdCaja = caja.IdCaja,
                    NumeroCaja = caja.NumeroCaja,
                    Activa = caja.Activa,
                    CreatedAt = caja.CreatedAt
                };

                return ApiResponse<CajaDto>.SuccessResult(cajaDto, "Estado de caja actualizado exitosamente");
            }
            catch (Exception ex)
            {
                return ApiResponse<CajaDto>.ErrorResult($"Error al actualizar estado de caja: {ex.Message}");
            }
        }
    }
}