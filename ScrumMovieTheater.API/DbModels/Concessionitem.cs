using System;
using System.Collections.Generic;

namespace ScrumMovieTheater.API.DbModels;

public partial class Concessionitem
{
    public int ConcessionItemId { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public string? Category { get; set; }

    public bool Active { get; set; }

    public int LowStockThreshold { get; set; }

    public virtual ICollection<Concessioninventory> Concessioninventories { get; set; } = new List<Concessioninventory>();

    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();
}
