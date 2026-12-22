using System;
using System.Collections.Generic;

namespace ScrumMovieTheater.API.DbModels;

public partial class Auditorium
{
    public int AuditoriumId { get; set; }

    public int TheaterId { get; set; }

    public string Name { get; set; } = null!;

    public int Capacity { get; set; }

    public bool Active { get; set; }

    public virtual ICollection<Showtime> Showtimes { get; set; } = new List<Showtime>();

    public virtual Theater Theater { get; set; } = null!;
}
