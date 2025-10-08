namespace Shared.Data.DTOs
{
    public class VentaDto
    {
        public int IdVenta { get; set; }
        public int CajaId { get; set; }
        public int NumeroCaja { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public List<DetalleVentaDto> Detalles { get; set; } = new List<DetalleVentaDto>();
    }

    public class DetalleVentaDto
    {
        public int IdDetalle { get; set; }
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = string.Empty;
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class CrearVentaRequest
    {
        public int CajaId { get; set; }
        public List<DetalleVentaRequest> Productos { get; set; } = new List<DetalleVentaRequest>();
    }

    public class RegistrarVentaRequest
    {
        public int CajaId { get; set; }
        public List<DetalleVentaRequest> Productos { get; set; } = new List<DetalleVentaRequest>();
    }

    public class DetalleVentaRequest
    {
        public int ProductoId { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }

    public class CajaDto
    {
        public int IdCaja { get; set; }
        public int NumeroCaja { get; set; }
        public bool Activa { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ActualizarEstadoCajaRequest
    {
        public bool Activa { get; set; }
    }

    public class ProductoSalaVentasDto
    {
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = string.Empty;
        public decimal Stock { get; set; }
        public decimal Precio { get; set; }
    }

    public class ReporteVentaDto
    {
        public DateTime Fecha { get; set; }
        public decimal TotalVentas { get; set; }
        public int CantidadVentas { get; set; }
        public List<VentaDto> Ventas { get; set; } = new List<VentaDto>();
    }

    public class ReporteTotalDto
    {
        public decimal TotalVentas { get; set; }
        public int CantidadVentas { get; set; }
        public int CantidadProductos { get; set; }
        public decimal PromedioVenta { get; set; }
        public List<ProductoVendidoDto> ProductosMasVendidos { get; set; } = new List<ProductoVendidoDto>();
    }

    public class ReporteVentasDto
    {
        public DateTime Fecha { get; set; }
        public decimal TotalVentas { get; set; }
        public int CantidadVentas { get; set; }
        public List<VentaDto> Ventas { get; set; } = new List<VentaDto>();
    }

    public class ProductoVendidoDto
    {
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public decimal CantidadVendida { get; set; }
        public decimal TotalVentas { get; set; }
        public int NumeroVentas { get; set; }
    }
}