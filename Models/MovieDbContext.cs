using Microsoft.EntityFrameworkCore;

namespace Mission06_Leal.Models
{
    public class MovieDbContext : DbContext
    {
        public MovieDbContext(DbContextOptions<MovieDbContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }

        // I'm not seeding data here because I'm just using the provided SQLite database file
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
        }
    }
}