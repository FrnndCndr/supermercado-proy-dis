namespace Shared.Data.DTOs
{
    public class ProductoDto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CrearProductoRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = string.Empty;
        public decimal Precio { get; set; } = 0;
    }

    public class ActualizarProductoRequest
    {
        public string? Nombre { get; set; }
        public string? UnidadMedida { get; set; }
        public decimal? Precio { get; set; }
    }

    public class ActualizarPrecioRequest
    {
        public decimal Precio { get; set; }
    }
}