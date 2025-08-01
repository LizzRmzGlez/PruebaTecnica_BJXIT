using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BSC_API.Server.Models;

public partial class BscContext : DbContext
{
    public BscContext()
    {
    }

    public BscContext(DbContextOptions<BscContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ExistenciasPorProducto> ExistenciasPorProductos { get; set; }

    public virtual DbSet<Login> Logins { get; set; }

    public virtual DbSet<Pedido> Pedidos { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<VistaProductosPorPedido> VistaProductosPorPedidos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-AL4L875;Database=BSC;Trusted_Connection=True; TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ExistenciasPorProducto>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ExistenciasPorProducto");

            entity.Property(e => e.Clave)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IdProducto).ValueGeneratedOnAdd();
            entity.Property(e => e.Producto)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Login>(entity =>
        {
            entity.HasKey(e => e.IdLogin).HasName("PK__Login__C3C6C6F106E3D11F");

            entity.ToTable("Login");

            entity.Property(e => e.Bloqueado).HasDefaultValue(false);
            entity.Property(e => e.Contrasena)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Correo)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Eliminado).HasDefaultValue(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Logins)
                .HasForeignKey(d => d.IdRol)
                .HasConstraintName("FK__Login__IdRol__4E88ABD4");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.IdPedido).HasName("PK__Pedido__9D335DC30EBB59F0");

            entity.ToTable("Pedido", tb => tb.HasTrigger("tr_ActualizarCantidadProducto"));

            entity.Property(e => e.Cliente)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Eliminado).HasDefaultValue(false);
            entity.Property(e => e.FechaPedido).HasColumnType("datetime");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.IdProducto)
                .HasConstraintName("FK__Pedido__IdProduc__0B91BA14");

            entity.HasOne(d => d.IdUsuarioMovNavigation).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.IdUsuarioMov)
                .HasConstraintName("FK__Pedido__IdUsuari__0A9D95DB");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PK__Producto__098892108BBC87F3");

            entity.ToTable("Producto");

            entity.Property(e => e.Clave)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Eliminado).HasDefaultValue(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__Rol__2A49584CF43FBA94");

            entity.ToTable("Rol");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Eliminado).HasDefaultValue(false);
        });

        modelBuilder.Entity<VistaProductosPorPedido>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("Vista_ProductosPorPedido");

            entity.Property(e => e.Clave)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Cliente)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.NoPedido).HasColumnName("No_Pedido");
            entity.Property(e => e.Producto)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Usuario)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
