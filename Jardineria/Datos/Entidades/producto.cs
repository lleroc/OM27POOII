using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Jardineria.Datos.Entidades;

[Table("producto")]
[Index("gama", Name = "gama")]
public partial class producto
{
    [Key]
    [StringLength(15)]
    public string codigo_producto { get; set; } = null!;

    [StringLength(70)]
    public string nombre { get; set; } = null!;

    [StringLength(50)]
    public string gama { get; set; } = null!;

    [StringLength(25)]
    public string? dimensiones { get; set; }

    [StringLength(50)]
    public string? proveedor { get; set; }

    [Column(TypeName = "text")]
    public string? descripcion { get; set; }

    public short cantidad_en_stock { get; set; }

    [Precision(15)]
    public decimal precio_venta { get; set; }

    [Precision(15)]
    public decimal? precio_proveedor { get; set; }

    [InverseProperty("codigo_productoNavigation")]
    public virtual ICollection<detalle_pedido> detalle_pedidos { get; set; } = new List<detalle_pedido>();

    [ForeignKey("gama")]
    [InverseProperty("productos")]
    public virtual gama_producto gamaNavigation { get; set; } = null!;
}
