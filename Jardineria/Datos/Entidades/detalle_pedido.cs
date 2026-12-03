using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Jardineria.Datos.Entidades;

[PrimaryKey("codigo_pedido", "codigo_producto")]
[Table("detalle_pedido")]
[Index("codigo_producto", Name = "codigo_producto")]
public partial class detalle_pedido
{
    [Key]
    public int codigo_pedido { get; set; }

    [Key]
    [StringLength(15)]
    public string codigo_producto { get; set; } = null!;

    public int cantidad { get; set; }

    [Precision(15)]
    public decimal precio_unidad { get; set; }

    public short numero_linea { get; set; }

    [ForeignKey("codigo_pedido")]
    [InverseProperty("detalle_pedidos")]
    public virtual pedido codigo_pedidoNavigation { get; set; } = null!;

    [ForeignKey("codigo_producto")]
    [InverseProperty("detalle_pedidos")]
    public virtual producto codigo_productoNavigation { get; set; } = null!;
}
