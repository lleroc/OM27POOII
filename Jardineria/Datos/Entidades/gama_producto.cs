using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Jardineria.Datos.Entidades;

[Table("gama_producto")]
public partial class gama_producto
{
    [Key]
    [StringLength(50)]
    public string gama { get; set; } = null!;

    [Column(TypeName = "text")]
    public string? descripcion_texto { get; set; }

    [Column(TypeName = "text")]
    public string? descripcion_html { get; set; }

    [StringLength(256)]
    public string? imagen { get; set; }

    [InverseProperty("gamaNavigation")]
    public virtual ICollection<producto> productos { get; set; } = new List<producto>();
}
