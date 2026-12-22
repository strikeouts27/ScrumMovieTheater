using System;
using System.Collections.Generic;

namespace ScrumMovieTheater.API.DbModels;

public partial class Theater
{
    public int TheaterId { get; set; }

    public string? Name { get; set; }

    public string? Address { get; set; }

    public string? Description { get; set; }

    public bool Active { get; set; }

    public virtual ICollection<Auditorium> Auditoria { get; set; } = new List<Auditorium>();

    public virtual ICollection<Concessioninventory> Concessioninventories { get; set; } = new List<Concessioninventory>();

    public virtual ICollection<Showtime> Showtimes { get; set; } = new List<Showtime>();
}
