using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotekaAPI.Data;
using BibliotekaAPI.Models;
using BibliotekaAPI.DTOs;
using System.ComponentModel.DataAnnotations;

namespace BibliotekaAPI.Controllers;

[ApiController]
[Route("authors")]
[Route("author")]
public class AuthorsController : ControllerBase
{
    private readonly BibliotekaDbContext _context;

    public AuthorsController(BibliotekaDbContext context)
    {
        _context = context;
    }

    // GET: api/Authors
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorDTO>>> GetAuthors()
    {
        var authors = await _context.Authors
            .OrderBy(a => a.Id)
            .Select(a => new AuthorDTO
            {
                Id = a.Id,
                FirstName = a.FirstName,
                LastName = a.LastName
            })
            .ToListAsync();

        return Ok(authors);
    }

    // GET: api/Authors/5
    [HttpGet("{id}")]
    public async Task<ActionResult<AuthorDTO>> GetAuthor(string id)
    {
        if (!int.TryParse(id, out int authorId))
        {
            Response.StatusCode = 404;
            return new EmptyResult();
        }

        var author = await _context.Authors.FindAsync(authorId);

        if (author == null)
        {
            Response.StatusCode = 404;
            return new EmptyResult();
        }

        var authorDto = new AuthorDTO
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName
        };

        return Ok(authorDto);
    }

    // POST: api/Authors
    [HttpPost]
    public async Task<ActionResult<AuthorDTO>> CreateAuthor([FromBody] CreateAuthorDTO createAuthorDto)
    {
        if (string.IsNullOrWhiteSpace(createAuthorDto.FirstName))
        {
            return BadRequest("First name cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(createAuthorDto.LastName))
        {
            return BadRequest("Last name cannot be empty.");
        }

        var author = new Author
        {
            FirstName = createAuthorDto.FirstName,
            LastName = createAuthorDto.LastName
        };

        _context.Authors.Add(author);
        await _context.SaveChangesAsync();

        var authorDto = new AuthorDTO
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName
        };

        return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, authorDto);
    }

    // PUT: api/Authors/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAuthor(string id, [FromBody] UpdateAuthorDTO updateAuthorDto)
    {
        if (!int.TryParse(id, out int authorId))
        {
            Response.StatusCode = 404;
            return new EmptyResult();
        }

        var author = await _context.Authors.FindAsync(authorId);

        if (author == null)
        {
            Response.StatusCode = 404;
            return new EmptyResult();
        }

        if (string.IsNullOrWhiteSpace(updateAuthorDto.FirstName))
        {
            return BadRequest("First name cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(updateAuthorDto.LastName))
        {
            return BadRequest("Last name cannot be empty.");
        }

        author.FirstName = updateAuthorDto.FirstName;
        author.LastName = updateAuthorDto.LastName;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Authors/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAuthor(string id)
    {
        if (!int.TryParse(id, out int authorId))
        {
            Response.StatusCode = 404;
            return new EmptyResult();
        }

        var author = await _context.Authors.FindAsync(authorId);
        if (author == null)
        {
            Response.StatusCode = 404;
            return new EmptyResult();
        }

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

