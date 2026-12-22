using Microsoft.AspNetCore.Mvc; 
using ScrumMovieTheater.API.DbModels; 

// View models are for the view to access data 
namespace ScrumMovieTheater.API.Controllers
{
    [Route("api/[controller]")] //resolves to "api/movies"

    public class TheaterController : ControllerBase
    {
        // GET api/values 
        [HttpGet]
        public ActionResult<IEnumerable<string>> Get()
        {
            return new string[] {"value1", "value2"};
        }

        // GET api/values/5
        [HttpGet("{id}")]
        public ActionResult<string> Get(int id)
        {
            return "value";
        }

        // POST api/values 
        [HttpPost]
        public void Post([FromBody] string value)
        {
            
        }

        //PUT api/values/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
            
        }

        [HttpDelete("{id}")]
        public void Delete (int id)
        {
            
        }


    }
}