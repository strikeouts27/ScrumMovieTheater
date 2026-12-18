using System.ComponentModel.DataAnnotations;

namespace ScrumMovieTheater.Web.Models
{
    public class MovieViewModel
    {
        [Key]
        public int MovieID { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";

        // public ICollection<Showtime> Showtimes { get; set; } = new List<Showtime>(); // for a list of showtimes (commented out for future use)
        public DateTime ReleaseDate { get; set; }
        public string ImageUrl { get; set; } = "";
        public string Rating { get; set; } = "";
        public string Genre { get; set; } = "";
        public int RuntimeMinutes { get; set; }
    }
}