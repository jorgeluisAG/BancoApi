using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace BancoApi.Models;

[Table("Movimiento")]
public partial class Movimiento
{
    [Key]
    public int IdMovimiento { get; set; }

    public int IdCliente { get; set; }

    public DateOnly Fecha { get; set; }

    [Precision(12, 2)]
    public decimal Monto { get; set; }

    [JsonIgnore] // <- Esto evita el ciclo al serializar
    [ForeignKey("IdCliente")]
    [InverseProperty("Movimientos")]
    public virtual Cliente IdClienteNavigation { get; set; } = null!;
}
