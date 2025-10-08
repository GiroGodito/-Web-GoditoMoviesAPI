using GoditoMoviesAPI.Entities;
using GoditoMoviesAPI.IRepository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace GoditoMoviesAPI.Controllers
{//make folder -> add -> new item -> get template -> api controller empty
    [Route("api/[controller]")]
    [ApiController]
    public class GenresController : ControllerBase
    {
        private readonly IGenreRepository _genreRepository;

        public GenresController(IGenreRepository genreRepository)
        {
            _genreRepository = genreRepository;
        }

        [HttpGet("{id:int}")]
        [OutputCache]
        public async Task<ActionResult<Genre>> GetById(int id) { 
            var movies = await _genreRepository.GetById(id);
            return Ok(movies);
        }

        [HttpGet("search")]
        public ActionResult<List<Genre>> GetByTitle([FromQuery] string title) {
            var movies = _genreRepository.GetByTitle(title);
            return Ok(movies);
        }

        [HttpPost]
        public ActionResult<Genre> Post([FromBody] Genre genre) {
            var genreWithSameNameExists = _genreRepository.Exists(genre.Name);
            if (genreWithSameNameExists) {
                return BadRequest($"There's already a genre with the name {genre.Name}");
            }

            genre.Id++;
            return genre;
        }
    }
}
