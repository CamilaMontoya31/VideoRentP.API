// Lenguaje: C# (ASP.NET Core Web API)
// Función: Controlador API que expone endpoints HTTP GET para obtener la lista de géneros desde la capa de negocio.

using Microsoft.AspNetCore.Mvc;
using VideoRentSolutionPractice.Business;
using VideoRentSolutionPractice.Domain;


// Yan, Web API development pag. 115

namespace VideoRent.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneroController : ControllerBase
    {
        private readonly IConfiguration configuration;

        public GeneroController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        // GET: api/<ValuesController>
        [HttpGet]
        public async Task<IEnumerable<Genero>> Get()
        {
            var connectionString = configuration["ConnectionStrings:VideoRentDB"];
            GeneroBusiness generoBusiness = new GeneroBusiness(connectionString);
            IEnumerable<Genero> geneneros = await generoBusiness.GetGeneros();
            return geneneros;
        }

        // GET api/<ValuesController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }
    }
}