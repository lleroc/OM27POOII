using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Jardineria.Datos.Entidades;

[Table("cliente")]
[Index("codigo_empleado_rep_ventas", Name = "codigo_empleado_rep_ventas")]
public partial class cliente
{
    [Key]
    public int codigo_cliente { get; set; }

    [StringLength(50)]
    public string nombre_cliente { get; set; } = null!;

    [StringLength(30)]
    public string? nombre_contacto { get; set; }

    [StringLength(30)]
    public string? apellido_contacto { get; set; }

    [StringLength(15)]
    public string telefono { get; set; } = null!;

    [StringLength(15)]
    public string fax { get; set; } = null!;

    [StringLength(50)]
    public string linea_direccion1 { get; set; } = null!;

    [StringLength(50)]
    public string? linea_direccion2 { get; set; }

    [StringLength(50)]
    public string ciudad { get; set; } = null!;

    [StringLength(50)]
    public string? region { get; set; }

    [StringLength(50)]
    public string? pais { get; set; }

    [StringLength(10)]
    public string? codigo_postal { get; set; }

    public int? codigo_empleado_rep_ventas { get; set; }

    [Precision(15)]
    public decimal? limite_credito { get; set; }

    [ForeignKey("codigo_empleado_rep_ventas")]
    [InverseProperty("clientes")]
    public virtual empleado? codigo_empleado_rep_ventasNavigation { get; set; }

    [InverseProperty("codigo_clienteNavigation")]
    public virtual ICollection<pago> pagos { get; set; } = new List<pago>();

    [InverseProperty("codigo_clienteNavigation")]
    public virtual ICollection<pedido> pedidos { get; set; } = new List<pedido>();
}
