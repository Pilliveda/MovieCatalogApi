using Microsoft.EntityFrameworkCore;
using MovieCatalogApi.Models;

namespace MovieCatalogApi.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor accepting DbContextOptions, used for configuration
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSet representing Movies table
        public DbSet<Movie> Movies { get; set; }

        // DbSet representing Directors table
        public DbSet<Director> Directors { get; set; }
    }
}
