using System;
using System.Collections.Generic;

namespace ScrumMovieTheater.API.DbModels;

public partial class Concessioninventory
{
    public int InventoryId { get; set; }

    public int ConcessionItemId { get; set; }

    public int TheaterId { get; set; }

    public int QuantityOnHand { get; set; }

    public virtual Concessionitem ConcessionItem { get; set; } = null!;

    public virtual ICollection<Inventorytransaction> Inventorytransactions { get; set; } = new List<Inventorytransaction>();

    public virtual Theater Theater { get; set; } = null!;
}
