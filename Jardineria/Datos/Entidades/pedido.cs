using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Jardineria.Datos.Entidades;

[Table("pedido")]
[Index("codigo_cliente", Name = "codigo_cliente")]
[Index("estado", "fecha_pedido", Name = "ix_pedido_estado_fecha")]
[Index("fecha_pedido", Name = "ix_pedido_fecha")]
public partial class pedido
{
    [Key]
    public int codigo_pedido { get; set; }

    [Column(TypeName = "date")]
    public DateTime fecha_pedido { get; set; }

    [Column(TypeName = "date")]
    public DateTime fecha_esperada { get; set; }

    [Column(TypeName = "date")]
    public DateTime? fecha_entrega { get; set; }

    [StringLength(15)]
    public string estado { get; set; } = null!;

    [Column(TypeName = "text")]
    public string? comentarios { get; set; }

    public int codigo_cliente { get; set; }

    [ForeignKey("codigo_cliente")]
    [InverseProperty("pedidos")]
    public virtual cliente codigo_clienteNavigation { get; set; } = null!;

    [InverseProperty("codigo_pedidoNavigation")]
    public virtual ICollection<detalle_pedido> detalle_pedidos { get; set; } = new List<detalle_pedido>();
}
