using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Client.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        public static List<Event> events =  new List<Event> { new Event { Id = 1, Title = "wedding", Start = new DateTime(), End = new DateTime() },new Event { Id = 2, Title = "Brit", Start = new DateTime(), End = new DateTime() } } ;
        // GET: api/<EventsController>
        [HttpGet]
        public IEnumerable<Event> Get()
        {
            return events;
        }

        // GET api/<EventsController>/5
        [HttpGet("{id}")]
        public Event Get(int id)
        {
            return events.Find(e => e.Id == id);

        }

        // POST api/<EventsController>
        [HttpPost]
        public void Post([FromBody] Event value)
        {
           events.Add(value);
        }

        // PUT api/<EventsController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Event value)
        {
            var index = events.FindIndex(e => e.Id == id);
            events[index].Title = value.Title;
            events[index].Start = value.Start;
            events[index].End = value.End;
        }

        // DELETE api/<EventsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            var e= events.Find(e => e.Id == id);
            events.Remove(e);
           
        }
    }
}
