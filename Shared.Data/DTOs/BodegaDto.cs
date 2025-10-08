namespace Shared.Data.DTOs
{
    public class BodegaDto
    {
        public int IdBodega { get; set; }
        public int SupermercadoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CrearBodegaRequest
    {
        public int SupermercadoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
    }

    public class StockBodegaDto
    {
        public int IdBodegaProducto { get; set; }
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = string.Empty;
        public decimal Stock { get; set; }
        public decimal Precio { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class ActualizarStockRequest
    {
        public decimal Cantidad { get; set; }
        public string Operacion { get; set; } = "agregar"; // "agregar" o "quitar"
    }

    public class TransferirStockRequest
    {
        public int ProductoId { get; set; }
        public int BodegaOrigenId { get; set; }
        public int BodegaDestinoId { get; set; }
        public decimal Cantidad { get; set; }
    }

    public class MovimientoDto
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public int BodegaOrigenId { get; set; }
        public string NombreBodegaOrigen { get; set; } = string.Empty;
        public int BodegaDestinoId { get; set; }
        public string NombreBodegaDestino { get; set; } = string.Empty;
        public decimal Cantidad { get; set; }
        public DateTime Fecha { get; set; }
    }
}