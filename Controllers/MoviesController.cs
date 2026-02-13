using Microsoft.AspNetCore.Mvc;
using Mission06_Leal.Models;
using System.Linq;

namespace Mission06_Leal.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieDbContext _context;

        public MoviesController(MovieDbContext context)
        {
            _context = context;
        }

        // Show all movies
        public IActionResult List()
        {
            var movies = _context.Movies.ToList();
            return View(movies);
        }

        // Show the form
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        // Handle form submission
        [HttpPost]
        public IActionResult Add(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(movie);
                _context.SaveChanges();

                return View("Confirmation", movie);
            }

            return View(movie);
        }
    }
}
