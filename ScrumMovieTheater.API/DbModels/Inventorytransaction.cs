using System;
using System.Collections.Generic;

namespace ScrumMovieTheater.API.DbModels;

public partial class Inventorytransaction
{
    public int TransactionId { get; set; }

    public int InventoryId { get; set; }

    public int QuantityChange { get; set; }

    public string? Reason { get; set; }

    public DateTime Date { get; set; }

    public int? EmployeeId { get; set; }

    public virtual Concessioninventory Inventory { get; set; } = null!;
}
