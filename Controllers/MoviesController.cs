using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission06_Leal.Models.Scaffolded;

namespace Mission06_Leal.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieDbContext2 _context;

        public MoviesController(MovieDbContext2 context)
        {
            _context = context;
        }

        // =========================
        // LIST: show all movies
        // =========================
        [HttpGet]
        public IActionResult List()
        {
            var movies = _context.Movies
                .Include(m => m.Category)
                .OrderBy(m => m.Title)
                .ToList();

            return View(movies);
        }

        // ==========================================================
        // ADD (GET): show the form + load the Genre/Category dropdown
        // ==========================================================
        [HttpGet]
        public IActionResult Add()
        {
            // Fill the dropdown with categories from the Categories table
            ViewBag.Categories = new SelectList(
                _context.Categories.OrderBy(c => c.CategoryName).ToList(),
                "CategoryId",
                "CategoryName"
            );

            return View(new Movie());
        }

        // ==========================================================
        // ADD (POST): validate + save the movie
        // ==========================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Movie movie)
        {
            // Always re-load dropdown if we need to redisplay the form
            ViewBag.Categories = new SelectList(
                _context.Categories.OrderBy(c => c.CategoryName).ToList(),
                "CategoryId",
                "CategoryName",
                movie.CategoryId
            );

            // ---- Required fields (Mission 6 + Mission 7) ----
            if (movie.CategoryId == null)
                ModelState.AddModelError("CategoryId", "Genre is required.");

            if (string.IsNullOrWhiteSpace(movie.Title))
                ModelState.AddModelError("Title", "Title is required.");

            if (movie.Year < 1888)
                ModelState.AddModelError("Year", "Year must be 1888 or later.");

            // Mission 6 rule: Director + Rating are required
            if (string.IsNullOrWhiteSpace(movie.Director))
                ModelState.AddModelError("Director", "Director is required.");

            if (string.IsNullOrWhiteSpace(movie.Rating))
                ModelState.AddModelError("Rating", "Rating is required.");

            // Mission 7: these must be filled (they’re ints: 0/1)
            if (movie.Edited != 0 && movie.Edited != 1)
                ModelState.AddModelError("Edited", "Edited must be Yes or No.");

            if (movie.CopiedToPlex != 0 && movie.CopiedToPlex != 1)
                ModelState.AddModelError("CopiedToPlex", "Copied To Plex must be Yes or No.");

            // If anything is invalid, show the same page again with errors
            if (!ModelState.IsValid)
                return View(movie);

            // Save to the SQLite database
            _context.Movies.Add(movie);
            _context.SaveChanges();

            return RedirectToAction("List");
        }

        // =========================
        // EDIT (GET)
        // =========================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.MovieId == id);
            if (movie == null) return NotFound();

            return View(movie);
        }

        // =========================
        // EDIT (POST)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Update(movie);
                _context.SaveChanges();
                return RedirectToAction("List");
            }

            return View(movie);
        }

        // =========================
        // DELETE (GET confirmation)
        // =========================
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies
                .Include(m => m.Category)
                .FirstOrDefault(m => m.MovieId == id);

            if (movie == null) return NotFound();

            return View(movie);
        }

        // =========================
        // DELETE (POST)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int movieId)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.MovieId == movieId);
            if (movie == null) return NotFound();

            _context.Movies.Remove(movie);
            _context.SaveChanges();

            return RedirectToAction("List");
        }
    }
}