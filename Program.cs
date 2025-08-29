
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MovieCatalogApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext with in-memory database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("MovieCatalogDb"));

// Add services for OpenAPI/Swagger documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Use Swagger UI in development environment
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Movies endpoints
app.MapGet("/api/movies", async (AppDbContext db) =>
    await db.Movies.Include(m => m.Director).ToListAsync());

app.MapGet("/api/movies/{id}", async (int id, AppDbContext db) =>
{
    var movie = await db.Movies.Include(m => m.Director).FirstOrDefaultAsync(m => m.Id == id);
    return movie is not null ? Results.Ok(movie) : Results.NotFound();
});

app.MapPost("/api/movies", async (Movie movie, AppDbContext db) =>
{
    var directorExists = await db.Directors.AnyAsync(d => d.Id == movie.DirectorId);
    if (!directorExists)
        return Results.BadRequest($"Director with ID {movie.DirectorId} does not exist.");

    db.Movies.Add(movie);
    await db.SaveChangesAsync();
    return Results.Created($"/api/movies/{movie.Id}", movie);
});

app.MapPut("/api/movies/{id}", async (int id, Movie movie, AppDbContext db) =>
{
    if (id != movie.Id)
        return Results.BadRequest("Movie ID mismatch.");

    var existingMovie = await db.Movies.FindAsync(id);
    if (existingMovie is null)
        return Results.NotFound();

    var directorExists = await db.Directors.AnyAsync(d => d.Id == movie.DirectorId);
    if (!directorExists)
        return Results.BadRequest($"Director with ID {movie.DirectorId} does not exist.");

    existingMovie.Title = movie.Title;
    existingMovie.ReleaseYear = movie.ReleaseYear;
    existingMovie.DirectorId = movie.DirectorId;
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/api/movies/{id}", async (int id, AppDbContext db) =>
{
    var movie = await db.Movies.FindAsync(id);
    if (movie is null)
        return Results.NotFound();

    db.Movies.Remove(movie);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

// Directors endpoints
app.MapGet("/api/directors", async (AppDbContext db) =>
    await db.Directors.Include(d => d.Movies).ToListAsync());

app.MapGet("/api/directors/{id}", async (int id, AppDbContext db) =>
{
    var director = await db.Directors.Include(d => d.Movies).FirstOrDefaultAsync(d => d.Id == id);
    return director is not null ? Results.Ok(director) : Results.NotFound();
});

app.MapGet("/api/directors/{directorId}/movies", async (int directorId, AppDbContext db) =>
{
    var directorExists = await db.Directors.AnyAsync(d => d.Id == directorId);
    if (!directorExists)
        return Results.NotFound($"Director with ID {directorId} not found.");

    var movies = await db.Movies.Where(m => m.DirectorId == directorId).ToListAsync();
    return Results.Ok(movies);
});

app.MapPost("/api/directors", async (Director director, AppDbContext db) =>
{
    db.Directors.Add(director);
    await db.SaveChangesAsync();
    return Results.Created($"/api/directors/{director.Id}", director);
});

app.Run();


// DbContext class
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Director> Directors => Set<Director>();
}

// Models
public class Movie
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public int ReleaseYear { get; set; }
    public int DirectorId { get; set; }
    public Director? Director { get; set; }
}

public class Director
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public List<Movie>? Movies { get; set; }
}
