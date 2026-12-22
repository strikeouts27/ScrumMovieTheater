using System;
using System.Collections.Generic;

namespace ScrumMovieTheater.API.DbModels;

public partial class Booking
{
    public int Id { get; set; }

    public int ShowtimeId { get; set; }

    public string CustomerName { get; set; } = null!;

    public int Adults { get; set; }

    public int Kids { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime BookedAt { get; set; }

    public string? ConfirmationCode { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Showtime Showtime { get; set; } = null!;
}
