using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using ScrumMovieTheater.Web.Models;

namespace ScrumMovieTheater.Controllers
{
    [Route("api/[controller]")]
    public class AuditoriumController : ControllerBase
    {


        // GET api/values
        [HttpGet]
        public ActionResult<IEnumerable<Auditorium>> Get()
        {
            // Return a list of sample auditoriums
            // This is a placeholder implementation - in a real application, this would fetch data from a database
            return new Auditorium[]
            {
                new Auditorium { AuditoriumId = 1, TheaterId = 1, Name = "Auditorium 1", Capacity = 100, Active = true },
                new Auditorium { AuditoriumId = 2, TheaterId = 1, Name = "Auditorium 2", Capacity = 150, Active = true },
                new Auditorium { AuditoriumId = 3, TheaterId = 2, Name = "Auditorium 3", Capacity = 200, Active = false }
            };
        }

        // GET api/Auditorium/5
        [HttpGet("{id}")]
        public ActionResult<Auditorium> Get(int id)
        {
            // Return a sample auditorium for the given id
            return new Auditorium { AuditoriumId = id, TheaterId = 1, Name = $"Auditorium {id}", Capacity = 100 + (id * 10), Active = true };
        }

        // POST api/Auditorium
        [HttpPost]
        public void Post([FromBody] Auditorium value)
        {
            // Add the new auditorium to the database
        }

        // PUT api/Auditorium/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Auditorium value)
        {
            // Update the auditorium with the specified id in the database
        }

        // DELETE api/Auditorium/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            // Delete the auditorium with the specified id from the database
        }
    }
}