using System;
using System.Collections.Generic;

namespace ScrumMovieTheater.API.DbModels;

public partial class Movie
{
    public int MovieId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime ReleaseDate { get; set; }

    public string ImageUrl { get; set; } = null!;

    public string Rating { get; set; } = null!;

    public string Genre { get; set; } = null!;

    public int RuntimeMinutes { get; set; }

    public virtual ICollection<Showtime> Showtimes { get; set; } = new List<Showtime>();
}
