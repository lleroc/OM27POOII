using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Jardineria.Datos.Entidades;

[Table("oficina")]
public partial class oficina
{
    [Key]
    [StringLength(10)]
    public string codigo_oficina { get; set; } = null!;

    [StringLength(30)]
    public string ciudad { get; set; } = null!;

    [StringLength(50)]
    public string pais { get; set; } = null!;

    [StringLength(50)]
    public string? region { get; set; }

    [StringLength(10)]
    public string codigo_postal { get; set; } = null!;

    [StringLength(20)]
    public string telefono { get; set; } = null!;

    [StringLength(50)]
    public string linea_direccion1 { get; set; } = null!;

    [StringLength(50)]
    public string? linea_direccion2 { get; set; }

    [InverseProperty("codigo_oficinaNavigation")]
    public virtual ICollection<empleado> empleados { get; set; } = new List<empleado>();
}
