using Microsoft.EntityFrameworkCore;
using Top10Movies.Models;

namespace Top10Movies.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Movie> Movies { get; set; } = null!;
    }
}
