using System;
using System.Collections.Generic;

namespace NetCoreAngularUdemy.Server.Modelos;

public partial class Cliente
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Email { get; set; } = null!;

    public byte[] Password { get; set; } = null!;

    public DateTime FechaDeAlta { get; set; }

    public DateTime? FechaDeBaja { get; set; }

    public virtual ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
