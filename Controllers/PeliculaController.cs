using Microsoft.AspNetCore.Mvc;
using VideoRentSolutionPractice.VideoRent.Domain;
using VideoRentSolutionPractice.Data;

namespace VideoRent.API.Controllers
{
    [Produces("application/json")]
    [Route("api/peliculas")]
    public class PeliculaController : Controller
    {
        private readonly IConfiguration configuration;

        public PeliculaController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        // GET: api/peliculas/Matrix --aqui va el titulo de cualquier peli de la base de datos
        [HttpGet("{title}", Name = "GetByTitle")]
        public IEnumerable<Pelicula> GetByTitle(String title)
        {
            PeliculaData peliculaData =
                new PeliculaData(configuration.GetConnectionString("VideoRentDB").ToString());
            return peliculaData.GetAllMovies(title);
        }
    }
}