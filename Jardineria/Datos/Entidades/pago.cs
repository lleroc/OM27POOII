using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Jardineria.Datos.Entidades;

[PrimaryKey("codigo_cliente", "id_transaccion")]
[Table("pago")]
public partial class pago
{
    [Key]
    public int codigo_cliente { get; set; }

    [StringLength(40)]
    public string forma_pago { get; set; } = null!;

    [Key]
    [StringLength(50)]
    public string id_transaccion { get; set; } = null!;

    [Column(TypeName = "date")]
    public DateTime fecha_pago { get; set; }

    [Precision(15)]
    public decimal total { get; set; }

    [ForeignKey("codigo_cliente")]
    [InverseProperty("pagos")]
    public virtual cliente codigo_clienteNavigation { get; set; } = null!;
}
