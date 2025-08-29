using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieCatalogApi.Models;

[ApiController]
[Route("api/movies")]
public class MoviesController : ControllerBase
{
    private readonly AppDbContext _context;

    public MoviesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/movies
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Movie>>> GetMovies()
    {
        return await _context.Movies.Include(m => m.Director).ToListAsync();
    }

    // GET: api/movies/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Movie>> GetMovie(int id)
    {
        var movie = await _context.Movies.Include(m => m.Director)
                                         .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)
        {
            return NotFound();
        }
        return movie;
    }

    // POST: api/movies
    [HttpPost]
    public async Task<ActionResult<Movie>> CreateMovie(Movie movie)
    {
        if (!ModelState.IsValid || movie.DirectorId <= 0)
        {
            return BadRequest("Invalid movie data or director ID.");
        }

        // Check if Director exists
        var directorExists = await _context.Directors.AnyAsync(d => d.Id == movie.DirectorId);
        if (!directorExists)
        {
            return BadRequest($"Director with ID {movie.DirectorId} not found.");
        }

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie);
    }

    // PUT: api/movies/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMovie(int id, Movie movie)
    {
        if (id != movie.Id)
        {
            return BadRequest("Movie ID mismatch.");
        }

        var existingMovie = await _context.Movies.FindAsync(id);
        if (existingMovie == null)
        {
            return NotFound();
        }

        existingMovie.Title = movie.Title;
        existingMovie.ReleaseYear = movie.ReleaseYear;
        existingMovie.DirectorId = movie.DirectorId;

        // Validate DirectorId
        var directorExists = await _context.Directors.AnyAsync(d => d.Id == movie.DirectorId);
        if (!directorExists)
        {
            return BadRequest($"Director with ID {movie.DirectorId} not found.");
        }

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/movies/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
