using System;
using System.Collections.Generic;
using Jardineria.Datos.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Jardineria.Datos;

public partial class jarineriaDbContext : DbContext
{
    public jarineriaDbContext()
    {
    }

    public jarineriaDbContext(DbContextOptions<jarineriaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<cliente> clientes { get; set; }

    public virtual DbSet<detalle_pedido> detalle_pedidos { get; set; }

    public virtual DbSet<empleado> empleados { get; set; }

    public virtual DbSet<gama_producto> gama_productos { get; set; }

    public virtual DbSet<oficina> oficinas { get; set; }

    public virtual DbSet<pago> pagos { get; set; }

    public virtual DbSet<pedido> pedidos { get; set; }

    public virtual DbSet<producto> productos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySQL("server=localhost;uid=root;pwd=Lleroc_0188;database=jardineria");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<cliente>(entity =>
        {
            entity.HasKey(e => e.codigo_cliente).HasName("PRIMARY");

            entity.HasOne(d => d.codigo_empleado_rep_ventasNavigation).WithMany(p => p.clientes).HasConstraintName("cliente_ibfk_1");
        });

        modelBuilder.Entity<detalle_pedido>(entity =>
        {
            entity.HasKey(e => new { e.codigo_pedido, e.codigo_producto }).HasName("PRIMARY");

            entity.HasOne(d => d.codigo_pedidoNavigation).WithMany(p => p.detalle_pedidos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("detalle_pedido_ibfk_1");

            entity.HasOne(d => d.codigo_productoNavigation).WithMany(p => p.detalle_pedidos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("detalle_pedido_ibfk_2");
        });

        modelBuilder.Entity<empleado>(entity =>
        {
            entity.HasKey(e => e.codigo_empleado).HasName("PRIMARY");

            entity.HasOne(d => d.codigo_jefeNavigation).WithMany(p => p.Inversecodigo_jefeNavigation).HasConstraintName("empleado_ibfk_2");

            entity.HasOne(d => d.codigo_oficinaNavigation).WithMany(p => p.empleados)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("empleado_ibfk_1");
        });

        modelBuilder.Entity<gama_producto>(entity =>
        {
            entity.HasKey(e => e.gama).HasName("PRIMARY");
        });

        modelBuilder.Entity<oficina>(entity =>
        {
            entity.HasKey(e => e.codigo_oficina).HasName("PRIMARY");
        });

        modelBuilder.Entity<pago>(entity =>
        {
            entity.HasKey(e => new { e.codigo_cliente, e.id_transaccion }).HasName("PRIMARY");

            entity.HasOne(d => d.codigo_clienteNavigation).WithMany(p => p.pagos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("pago_ibfk_1");
        });

        modelBuilder.Entity<pedido>(entity =>
        {
            entity.HasKey(e => e.codigo_pedido).HasName("PRIMARY");

            entity.HasOne(d => d.codigo_clienteNavigation).WithMany(p => p.pedidos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("pedido_ibfk_1");
        });

        modelBuilder.Entity<producto>(entity =>
        {
            entity.HasKey(e => e.codigo_producto).HasName("PRIMARY");

            entity.HasOne(d => d.gamaNavigation).WithMany(p => p.productos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("producto_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
