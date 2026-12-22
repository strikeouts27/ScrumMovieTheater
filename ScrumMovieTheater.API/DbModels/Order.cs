using System;
using System.Collections.Generic;

namespace ScrumMovieTheater.API.DbModels;

public partial class Order
{
    public int OrderId { get; set; }

    public int BookingId { get; set; }

    public DateTime OrderDate { get; set; }

    public virtual Booking Booking { get; set; } = null!;

    public virtual ICollection<Orderitem> Orderitems { get; set; } = new List<Orderitem>();
}
