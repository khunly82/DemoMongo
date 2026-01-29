using DemoMongo.Data;
using DemoMongo.Data.Entities;
using DemoMongo.Queries;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoMongo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController(MyContext db) : ControllerBase
    {

        [HttpGet]
        public ActionResult<List<Movie>> Get([FromQuery] MovieQuery query)
        {
            return Ok(
                db.movies
                .Where(m => query.Search == null || m.Title.ToLower().Contains(query.Search.ToLower()))
                .Where(m => query.ScoreMin == null || m.Score >= query.ScoreMin)
                .Where(m => query.ScoreMax == null || m.Score <= query.ScoreMax)
                .OrderBy(m => m.Year)
                .ThenBy(m => m.Title)
                .Skip(query.Offest)
                .Take(query.Limit)
                .ToList()
            );
        }
    }
}
