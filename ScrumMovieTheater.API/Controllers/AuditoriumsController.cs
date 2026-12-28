using Microsoft.AspNetCore.Mvc;
using ScrumMovieTheater.API.Data;
using ScrumMovieTheater.API.DbModels;
using Microsoft.EntityFrameworkCore;

namespace ScrumMovieTheater.Controllers
{
    [Route("api/[controller]")]
    public class AuditoriumsController : ControllerBase
    {

        private readonly ScrummovietheaterContext _context;
        // Constructor for the controller, injecting the database context
        /* 
        
        */

        public AuditoriumsController(ScrummovietheaterContext context)
        {
            _context = context;
        }

        // GET api/values
        [HttpGet]
        public ActionResult<IEnumerable<Auditorium>> Get()
        {
            // Return a list of sample auditoriums
            // This is a placeholder implementation - in a real application, this would fetch data from a database
            return _context.Auditoriums.ToList();
        }

        // GET api/Auditorium/5
        [HttpGet("{id}")]
        public ActionResult<Auditorium> Get(int id)
        {
            // Return a sample auditorium for the given id
            var auditorium = _context.Auditoriums.FirstOrDefault(a => a.AuditoriumId == id);
            return auditorium is null ? NotFound() : auditorium; // conditional return based on whether the auditorium was found
        }

        // POST api/Auditorium
        [HttpPost]
        public async Task<ActionResult<Auditorium>> Post([FromBody] Auditorium value)
        {
            _context.Auditoriums.Add(value);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = value.AuditoriumId }, value);
        }

        // PUT api/Auditorium/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] Auditorium value)
        {
            if(id != value.AuditoriumId)
            {
                return BadRequest();
            }

            _context.Entry(value).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        
        }

        // DELETE api/Auditorium/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var auditorium = await _context.Auditoriums.FindAsync(id);
            if (auditorium == null)
            {
                return NotFound();
            }

            _context.Auditoriums.Remove(auditorium);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}