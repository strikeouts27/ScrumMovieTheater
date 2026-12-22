using System;
using System.Collections.Generic;

namespace ScrumMovieTheater.API.DbModels;

public partial class Showtime
{
    public int Id { get; set; }

    public int MovieId { get; set; }

    public int TheaterId { get; set; }

    public int AuditoriumId { get; set; }

    public DateTime ShowDate { get; set; }

    public TimeOnly TimeSlot { get; set; }

    public decimal Price { get; set; }

    public virtual Auditorium Auditorium { get; set; } = null!;

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public virtual Movie Movie { get; set; } = null!;

    public virtual Theater Theater { get; set; } = null!;
}
