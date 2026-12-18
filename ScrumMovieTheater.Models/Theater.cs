using System.ComponentModel.DataAnnotations;
using ScrumMovieTheater.Models; 

// View models are for the view to access data
namespace ScrumMovieTheater.Models
{
    public class Theater
    {
        [Key]
        public int TheaterId { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Description { get; set; }
        public List<Showtime> Showtimes { get; set; } = new List<Showtime>();

        // public List<Auditorium> Auditoriums { get; set; } = new();
        public bool Active { get; set; }
    }

}