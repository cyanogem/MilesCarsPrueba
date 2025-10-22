using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MilesCar.Entity.Dominio;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Globalization;
using static System.Net.Mime.MediaTypeNames;

namespace MilesCar.DataAccess
{
    public partial class APIDBContext : DbContext
    {
        public APIDBContext(DbContextOptions<APIDBContext> options)
            : base(options)
        {
        }
        public virtual DbSet<Ciudad> Ciudads { get; set; } = null!;
        public virtual DbSet<Entity.Dominio.Color> Colors { get; set; } = null!;
        public virtual DbSet<Estado> Estados { get; set; } = null!;
        public virtual DbSet<Localidad> Localidads { get; set; } = null!;
        public virtual DbSet<Mercado> Mercados { get; set; } = null!;
        public virtual DbSet<Modelo> Modelos { get; set; } = null!;
        public virtual DbSet<ModelosVehiculoMercado> ModelosVehiculoMercados { get; set; } = null!;
        public virtual DbSet<ReglaMercado> ReglaMercados { get; set; } = null!;
        public virtual DbSet<Reserva> Reservas { get; set; } = null!;
        public virtual DbSet<Sucursal> Sucursals { get; set; } = null!;
        public virtual DbSet<TipoVehiculo> TipoVehiculos { get; set; } = null!;
        public virtual DbSet<Vehiculo> Vehiculos { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {

            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Ciudad>(entity =>
            {
                entity.HasKey(e => e.IdCiudad);

                entity.ToTable("Ciudad", "Vehiculo");

                entity.Property(e => e.Descripcion).HasMaxLength(50);

                entity.Property(e => e.FechaRegistro)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<Entity.Dominio.Color>(entity =>
            {
                entity.HasKey(e => e.IdColor);

                entity.ToTable("Color", "Vehiculo");

                entity.Property(e => e.Descripcion).HasMaxLength(50);

                entity.Property(e => e.FechaRegistro)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<Estado>(entity =>
            {
                entity.HasKey(e => e.IdEstado);

                entity.ToTable("Estado", "Vehiculo");

                entity.Property(e => e.Descripcion).HasMaxLength(50);

                entity.Property(e => e.FechaRegistro)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<Localidad>(entity =>
            {
                entity.HasKey(e => e.IdLocalidad);

                entity.ToTable("Localidad", "Vehiculo");

                entity.Property(e => e.CodigoPais)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Descripcion).HasMaxLength(100);

                entity.Property(e => e.FechaRegistro)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.IdCiudadNavigation)
                    .WithMany(p => p.Localidads)
                    .HasForeignKey(d => d.IdCiudad)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Localidad_Ciudad");
            });

            modelBuilder.Entity<Mercado>(entity =>
            {
                entity.HasKey(e => e.IdMercado);

                entity.ToTable("Mercado", "Vehiculo");

                entity.Property(e => e.Descripcion).HasMaxLength(50);

                entity.Property(e => e.FechaRegistro)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<Modelo>(entity =>
            {
                entity.HasKey(e => e.IdModelo);

                entity.ToTable("Modelo", "Vehiculo");

                entity.Property(e => e.Descripcion).HasMaxLength(50);

                entity.Property(e => e.FechaRegistro)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<ModelosVehiculoMercado>(entity =>
            {
                entity.HasKey(e => e.IdModeloVehiculoMercado);

                entity.ToTable("ModelosVehiculoMercado", "Vehiculo");

                entity.HasOne(d => d.IdMercadoNavigation)
                    .WithMany(p => p.ModelosVehiculoMercados)
                    .HasForeignKey(d => d.IdMercado)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ModelosVehiculoMercado_Mercado");

                entity.HasOne(d => d.IdModeloNavigation)
                    .WithMany(p => p.ModelosVehiculoMercados)
                    .HasForeignKey(d => d.IdModelo)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ModelosVehiculoMercado_Modelo");
            });

            modelBuilder.Entity<ReglaMercado>(entity =>
            {
                entity.HasKey(e => e.IdReglaMercado);

                entity.ToTable("Regla_Mercado", "Vehiculo");

                entity.Property(e => e.FechaRegistro)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.PaisCliente)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.PaisRecogida)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.HasOne(d => d.IdMercadoNavigation)
                    .WithMany(p => p.ReglaMercados)
                    .HasForeignKey(d => d.IdMercado)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Regla_Mercado_Mercado");
            });

            modelBuilder.Entity<Reserva>(entity =>
            {
                entity.HasKey(e => e.IdReservas);

                entity.ToTable("Reservas", "Vehiculo");

                entity.Property(e => e.FechaFin).HasColumnType("datetime");

                entity.Property(e => e.FechaInicio).HasColumnType("datetime");

                entity.Property(e => e.FechaRegistro)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.IdEstadoNavigation)
                    .WithMany(p => p.Reservas)
                    .HasForeignKey(d => d.IdEstado)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Reservas_Estado");

                entity.HasOne(d => d.IdSucursalDevolucionNavigation)
                    .WithMany(p => p.ReservaIdSucursalDevolucionNavigations)
                    .HasForeignKey(d => d.IdSucursalDevolucion)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Reservas_Sucursal1");

                entity.HasOne(d => d.IdSucursalRecogidaNavigation)
                    .WithMany(p => p.ReservaIdSucursalRecogidaNavigations)
                    .HasForeignKey(d => d.IdSucursalRecogida)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Reservas_Sucursal");
            });

            modelBuilder.Entity<Sucursal>(entity =>
            {
                entity.HasKey(e => e.IdSucursal);

                entity.ToTable("Sucursal", "Vehiculo");

                entity.Property(e => e.Descripcion).HasMaxLength(50);

                entity.Property(e => e.FechaRegistro)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.IdLocalidadNavigation)
                    .WithMany(p => p.Sucursals)
                    .HasForeignKey(d => d.IdLocalidad)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Sucursal_Localidad");
            });

            modelBuilder.Entity<TipoVehiculo>(entity =>
            {
                entity.HasKey(e => e.IdTipoVehiculo);

                entity.ToTable("TipoVehiculo", "Vehiculo");

                entity.Property(e => e.Descripcion).HasMaxLength(50);

                entity.Property(e => e.FechaRegistro)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<Vehiculo>(entity =>
            {
                entity.HasKey(e => e.Placa);

                entity.ToTable("Vehiculo", "Vehiculo");

                entity.HasIndex(e => e.IdVehiculo, "IX_Vehiculo");

                entity.Property(e => e.Placa).HasMaxLength(8);

                entity.Property(e => e.FechaRegistro)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.IdVehiculo).ValueGeneratedOnAdd();

                entity.HasOne(d => d.IdColorNavigation)
                    .WithMany(p => p.Vehiculos)
                    .HasForeignKey(d => d.IdColor)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Vehiculo_Color");

                entity.HasOne(d => d.IdModeloNavigation)
                    .WithMany(p => p.Vehiculos)
                    .HasForeignKey(d => d.IdModelo)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Vehiculo_Modelo");

                entity.HasOne(d => d.IdSucursalNavigation)
                    .WithMany(p => p.Vehiculos)
                    .HasForeignKey(d => d.IdSucursal)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Vehiculo_Sucursal");

                entity.HasOne(d => d.IdTipoVehiculoNavigation)
                    .WithMany(p => p.Vehiculos)
                    .HasForeignKey(d => d.IdTipoVehiculo)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Vehiculo_TipoVehiculo");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
