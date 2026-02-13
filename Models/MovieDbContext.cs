using Microsoft.EntityFrameworkCore;

namespace Mission06_Leal.Models
{
    public class MovieDbContext : DbContext
    {
        public MovieDbContext(DbContextOptions<MovieDbContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>().HasData(

                new Movie
                {
                    MovieId = 1,
                    Category = "Mystery",
                    Title = "Knives Out",
                    Year = 2019,
                    Director = "Rian Johnson",
                    Rating = "PG-13",
                    Edited = false,
                    LentTo = null,
                    Notes = "Great and fun mystery"
                },

                new Movie
                {
                    MovieId = 2,
                    Category = "Thriller",
                    Title = "Parasite",
                    Year = 2019,
                    Director = "Bong Joon-ho",
                    Rating = "R",
                    Edited = false,
                    LentTo = null,
                    Notes = "Clever social satire"
                },

                new Movie
                {
                    MovieId = 3,
                    Category = "Horror",
                    Title = "Frankenstein",
                    Year = 2025,
                    Director = "Guillermo del Toro",
                    Rating = "R",
                    Edited = false,
                    LentTo = null,
                    Notes = "Gothic reimagining"
                }
            );
        }
    }
}