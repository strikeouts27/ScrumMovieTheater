using System;
using System.Collections.Generic;

namespace ScrumMovieTheater.API.DbModels;

public partial class Orderitem
{
    public int OrderItemId { get; set; }

    public int OrderId { get; set; }

    public int ConcessionItemId { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public virtual Concessionitem ConcessionItem { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;
}
