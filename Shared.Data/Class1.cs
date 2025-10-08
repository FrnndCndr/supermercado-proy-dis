using Microsoft.EntityFrameworkCore;

namespace Shared.Data
{
    public class SupermercadoContext : DbContext
    {
        public SupermercadoContext(DbContextOptions<SupermercadoContext> options) : base(options)
        {
        }

        // DbSets para las tablas
        public DbSet<Supermercado> Supermercados { get; set; }
        public DbSet<Bodega> Bodegas { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Caja> Cajas { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetallesVenta { get; set; }
        public DbSet<BodegaProducto> BodegaProductos { get; set; }
        public DbSet<MovimientoStock> MovimientosStock { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuración de claves primarias
            modelBuilder.Entity<Supermercado>()
                .HasKey(s => s.IdSupermercado);
            
            modelBuilder.Entity<Bodega>()
                .HasKey(b => b.IdBodega);
            
            modelBuilder.Entity<Producto>()
                .HasKey(p => p.IdProducto);
            
            modelBuilder.Entity<Caja>()
                .HasKey(c => c.IdCaja);
            
            modelBuilder.Entity<Venta>()
                .HasKey(v => v.IdVenta);
            
            modelBuilder.Entity<DetalleVenta>()
                .HasKey(dv => dv.IdDetalle);
            
            modelBuilder.Entity<BodegaProducto>()
                .HasKey(bp => bp.IdBodegaProducto);

            modelBuilder.Entity<MovimientoStock>()
                .HasKey(ms => ms.IdMovimiento);

            // Configuración de nombres de tablas
            modelBuilder.Entity<Supermercado>().ToTable("supermercado");
            modelBuilder.Entity<Bodega>().ToTable("bodega");
            modelBuilder.Entity<Producto>().ToTable("producto");
            modelBuilder.Entity<Caja>().ToTable("caja");
            modelBuilder.Entity<Venta>().ToTable("venta");
            modelBuilder.Entity<DetalleVenta>().ToTable("detalles_venta");
            modelBuilder.Entity<BodegaProducto>().ToTable("bodega_producto");
            modelBuilder.Entity<MovimientoStock>().ToTable("movimiento_stock");

            // Configuración de nombres de columnas
            modelBuilder.Entity<Supermercado>(entity =>
            {
                entity.Property(e => e.IdSupermercado).HasColumnName("id_supermercado");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
                entity.Property(e => e.Direccion).HasColumnName("direccion");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            });

            modelBuilder.Entity<Bodega>(entity =>
            {
                entity.Property(e => e.IdBodega).HasColumnName("id_bodega");
                entity.Property(e => e.SupermercadoId).HasColumnName("supermercado_id");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
                entity.Property(e => e.Descripcion).HasColumnName("descripcion");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            });

            modelBuilder.Entity<Producto>(entity =>
            {
                entity.Property(e => e.IdProducto).HasColumnName("id_producto");
                entity.Property(e => e.Nombre).HasColumnName("nombre");
                entity.Property(e => e.UnidadMedida).HasColumnName("unidad_medida");
                entity.Property(e => e.Precio).HasColumnName("precio");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            });

            modelBuilder.Entity<Caja>(entity =>
            {
                entity.Property(e => e.IdCaja).HasColumnName("id_caja");
                entity.Property(e => e.NumeroCaja).HasColumnName("numero_caja");
                entity.Property(e => e.Activa).HasColumnName("activa");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            });

            modelBuilder.Entity<Venta>(entity =>
            {
                entity.Property(e => e.IdVenta).HasColumnName("id_venta");
                entity.Property(e => e.CajaId).HasColumnName("caja_id");
                entity.Property(e => e.Fecha).HasColumnName("fecha");
                entity.Property(e => e.Total).HasColumnName("total");
            });

            modelBuilder.Entity<DetalleVenta>(entity =>
            {
                entity.Property(e => e.IdDetalle).HasColumnName("id_detalle");
                entity.Property(e => e.VentaId).HasColumnName("venta_id");
                entity.Property(e => e.ProductoId).HasColumnName("producto_id");
                entity.Property(e => e.Cantidad).HasColumnName("cantidad");
                entity.Property(e => e.PrecioUnitario).HasColumnName("precio_unitario");
                entity.Property(e => e.Subtotal).HasColumnName("subtotal");
            });

            modelBuilder.Entity<BodegaProducto>(entity =>
            {
                entity.Property(e => e.IdBodegaProducto).HasColumnName("id_bodega_producto");
                entity.Property(e => e.ProductoId).HasColumnName("producto_id");
                entity.Property(e => e.BodegaId).HasColumnName("bodega_id");
                entity.Property(e => e.Stock).HasColumnName("stock");
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");
                entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            });

            modelBuilder.Entity<MovimientoStock>(entity =>
            {
                entity.Property(e => e.IdMovimiento).HasColumnName("id_movimiento");
                entity.Property(e => e.ProductoId).HasColumnName("producto_id");
                entity.Property(e => e.BodegaOrigenId).HasColumnName("bodega_origen_id");
                entity.Property(e => e.BodegaDestinoId).HasColumnName("bodega_destino_id");
                entity.Property(e => e.Cantidad).HasColumnName("cantidad");
                entity.Property(e => e.TipoMovimiento).HasColumnName("tipo_movimiento");
                entity.Property(e => e.Observaciones).HasColumnName("observaciones");
                entity.Property(e => e.Fecha).HasColumnName("fecha");
            });

            // Configuraciones específicas de las entidades
            modelBuilder.Entity<BodegaProducto>()
                .HasIndex(bp => new { bp.BodegaId, bp.ProductoId })
                .IsUnique();

            // Configuración de relaciones
            modelBuilder.Entity<Bodega>()
                .HasOne(b => b.Supermercado)
                .WithMany(s => s.Bodegas)
                .HasForeignKey(b => b.SupermercadoId);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Caja)
                .WithMany(c => c.Ventas)
                .HasForeignKey(v => v.CajaId);

            modelBuilder.Entity<DetalleVenta>()
                .HasOne(dv => dv.Venta)
                .WithMany(v => v.DetallesVenta)
                .HasForeignKey(dv => dv.VentaId);

            modelBuilder.Entity<DetalleVenta>()
                .HasOne(dv => dv.Producto)
                .WithMany(p => p.DetallesVenta)
                .HasForeignKey(dv => dv.ProductoId);

            modelBuilder.Entity<BodegaProducto>()
                .HasOne(bp => bp.Bodega)
                .WithMany(b => b.BodegaProductos)
                .HasForeignKey(bp => bp.BodegaId);

            modelBuilder.Entity<BodegaProducto>()
                .HasOne(bp => bp.Producto)
                .WithMany(p => p.BodegaProductos)
                .HasForeignKey(bp => bp.ProductoId);

            modelBuilder.Entity<MovimientoStock>()
                .HasOne(ms => ms.Producto)
                .WithMany()
                .HasForeignKey(ms => ms.ProductoId);

            modelBuilder.Entity<MovimientoStock>()
                .HasOne(ms => ms.BodegaOrigen)
                .WithMany()
                .HasForeignKey(ms => ms.BodegaOrigenId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MovimientoStock>()
                .HasOne(ms => ms.BodegaDestino)
                .WithMany()
                .HasForeignKey(ms => ms.BodegaDestinoId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }

    // Entidades del modelo
    public class Supermercado
    {
        public int IdSupermercado { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Direccion { get; set; }
        public DateTime CreatedAt { get; set; }
        
        public ICollection<Bodega> Bodegas { get; set; } = new List<Bodega>();
    }

    public class Bodega
    {
        public int IdBodega { get; set; }
        public int SupermercadoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public DateTime CreatedAt { get; set; }
        
        public Supermercado Supermercado { get; set; } = null!;
        public ICollection<BodegaProducto> BodegaProductos { get; set; } = new List<BodegaProducto>();
    }

    public class Producto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public DateTime CreatedAt { get; set; }
        
        public ICollection<BodegaProducto> BodegaProductos { get; set; } = new List<BodegaProducto>();
        public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
    }

    public class Caja
    {
        public int IdCaja { get; set; }
        public int NumeroCaja { get; set; }
        public bool Activa { get; set; }
        public DateTime CreatedAt { get; set; }
        
        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }

    public class Venta
    {
        public int IdVenta { get; set; }
        public int CajaId { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        
        public Caja Caja { get; set; } = null!;
        public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
    }

    public class DetalleVenta
    {
        public int IdDetalle { get; set; }
        public int VentaId { get; set; }
        public int ProductoId { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
        
        public Venta Venta { get; set; } = null!;
        public Producto Producto { get; set; } = null!;
    }

    public class BodegaProducto
    {
        public int IdBodegaProducto { get; set; }
        public int ProductoId { get; set; }
        public int BodegaId { get; set; }
        public decimal Stock { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        
        public Producto Producto { get; set; } = null!;
        public Bodega Bodega { get; set; } = null!;
    }

    public class MovimientoStock
    {
        public int IdMovimiento { get; set; }
        public int ProductoId { get; set; }
        public int BodegaOrigenId { get; set; }
        public int BodegaDestinoId { get; set; }
        public decimal Cantidad { get; set; }
        public string TipoMovimiento { get; set; } = string.Empty; // "transferencia", "ajuste", "venta"
        public string? Observaciones { get; set; }
        public DateTime Fecha { get; set; }
        
        public Producto Producto { get; set; } = null!;
        public Bodega BodegaOrigen { get; set; } = null!;
        public Bodega BodegaDestino { get; set; } = null!;
    }
}