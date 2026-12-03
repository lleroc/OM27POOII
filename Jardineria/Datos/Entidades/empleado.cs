using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Jardineria.Datos.Entidades;

[Table("empleado")]
[Index("codigo_jefe", Name = "codigo_jefe")]
[Index("codigo_oficina", Name = "codigo_oficina")]
public partial class empleado
{
    [Key]
    public int codigo_empleado { get; set; }

    [StringLength(50)]
    public string nombre { get; set; } = null!;

    [StringLength(50)]
    public string apellido1 { get; set; } = null!;

    [StringLength(50)]
    public string? apellido2 { get; set; }

    [StringLength(10)]
    public string extension { get; set; } = null!;

    [StringLength(100)]
    public string email { get; set; } = null!;

    [StringLength(10)]
    public string codigo_oficina { get; set; } = null!;

    public int? codigo_jefe { get; set; }

    [StringLength(50)]
    public string? puesto { get; set; }

    [InverseProperty("codigo_jefeNavigation")]
    public virtual ICollection<empleado> Inversecodigo_jefeNavigation { get; set; } = new List<empleado>();

    [InverseProperty("codigo_empleado_rep_ventasNavigation")]
    public virtual ICollection<cliente> clientes { get; set; } = new List<cliente>();

    [ForeignKey("codigo_jefe")]
    [InverseProperty("Inversecodigo_jefeNavigation")]
    public virtual empleado? codigo_jefeNavigation { get; set; }

    [ForeignKey("codigo_oficina")]
    [InverseProperty("empleados")]
    public virtual oficina codigo_oficinaNavigation { get; set; } = null!;
}
