using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotekaAPI.Data;
using BibliotekaAPI.Models;
using BibliotekaAPI.DTOs;

namespace BibliotekaAPI.Controllers;

[ApiController]
[Route("books")]
[Route("book")]
public class BooksController : ControllerBase
{
    private readonly BibliotekaDbContext _context;

    public BooksController(BibliotekaDbContext context)
    {
        _context = context;
    }

    // GET: api/Books
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDTO>>> GetBooks([FromQuery] int? authorId)
    {
        var query = _context.Books.Include(b => b.Author).AsQueryable();

        if (authorId.HasValue)
        {
            query = query.Where(b => b.AuthorId == authorId.Value);
        }

        var books = await query
            .OrderBy(b => b.Id)
            .Select(b => new BookDTO
            {
                Id = b.Id,
                Title = b.Title,
                Year = b.Year,
                Author = new AuthorDTO
                {
                    Id = b.Author.Id,
                    FirstName = b.Author.FirstName,
                    LastName = b.Author.LastName
                }
            })
            .ToListAsync();

        return Ok(books);
    }

    // GET: api/Books/5
    [HttpGet("{id}")]
    public async Task<ActionResult<BookDTO>> GetBook(string id)
    {
        if (!int.TryParse(id, out int bookId))
        {
            Response.StatusCode = 404;
            return new EmptyResult();
        }

        var book = await _context.Books
            .Include(b => b.Author)
            .FirstOrDefaultAsync(b => b.Id == bookId);

        if (book == null)
        {
            Response.StatusCode = 404;
            return new EmptyResult();
        }

        var bookDto = new BookDTO
        {
            Id = book.Id,
            Title = book.Title,
            Year = book.Year,
            Author = new AuthorDTO
            {
                Id = book.Author.Id,
                FirstName = book.Author.FirstName,
                LastName = book.Author.LastName
            }
        };

        return Ok(bookDto);
    }

    // POST: api/Books
    [HttpPost]
    public async Task<ActionResult<BookDTO>> CreateBook([FromBody] CreateBookDTO createBookDto)
    {
        if (string.IsNullOrWhiteSpace(createBookDto.Title))
        {
            return BadRequest("Title cannot be empty.");
        }

        if (createBookDto.Year < 0)
        {
            return BadRequest("Year cannot be negative.");
        }

        var author = await _context.Authors.FindAsync(createBookDto.AuthorId);
        if (author == null)
        {
            return BadRequest("Author not found.");
        }

        var book = new Book
        {
            Title = createBookDto.Title,
            Year = createBookDto.Year,
            AuthorId = createBookDto.AuthorId
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        // Reload with author
        await _context.Entry(book).Reference(b => b.Author).LoadAsync();

        var bookDto = new BookDTO
        {
            Id = book.Id,
            Title = book.Title,
            Year = book.Year,
            Author = new AuthorDTO
            {
                Id = book.Author.Id,
                FirstName = book.Author.FirstName,
                LastName = book.Author.LastName
            }
        };

        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, bookDto);
    }

    // PUT: api/Books/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBook(string id, [FromBody] UpdateBookDTO updateBookDto)
    {
        if (!int.TryParse(id, out int bookId))
        {
            Response.StatusCode = 404;
            return new EmptyResult();
        }

        var book = await _context.Books.FindAsync(bookId);

        if (book == null)
        {
            Response.StatusCode = 404;
            return new EmptyResult();
        }

        if (string.IsNullOrWhiteSpace(updateBookDto.Title))
        {
            return BadRequest("Title cannot be empty.");
        }

        if (updateBookDto.Year < 0)
        {
            return BadRequest("Year cannot be negative.");
        }

        var author = await _context.Authors.FindAsync(updateBookDto.AuthorId);
        if (author == null)
        {
            return BadRequest("Author not found.");
        }

        book.Title = updateBookDto.Title;
        book.Year = updateBookDto.Year;
        book.AuthorId = updateBookDto.AuthorId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Books/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(string id)
    {
        if (!int.TryParse(id, out int bookId))
        {
            Response.StatusCode = 404;
            return new EmptyResult();
        }

        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
        {
            Response.StatusCode = 404;
            return new EmptyResult();
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

