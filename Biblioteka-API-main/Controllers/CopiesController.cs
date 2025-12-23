using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotekaAPI.Data;
using BibliotekaAPI.Models;
using BibliotekaAPI.DTOs;

namespace BibliotekaAPI.Controllers;

[ApiController]
[Route("copies")]
public class CopiesController : ControllerBase
{
    private readonly BibliotekaDbContext _context;

    public CopiesController(BibliotekaDbContext context)
    {
        _context = context;
    }

    // GET: api/Copies
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CopyDTO>>> GetCopies()
    {
        var copies = await _context.Copies
            .Select(c => new CopyDTO
            {
                Id = c.Id,
                BookId = c.BookId
            })
            .ToListAsync();

        return Ok(copies);
    }

    // GET: api/Copies/5
    [HttpGet("{id}")]
    public async Task<ActionResult<CopyDTO>> GetCopy(int id)
    {
        var copy = await _context.Copies.FindAsync(id);

        if (copy == null)
        {
            return NotFound();
        }

        var copyDto = new CopyDTO
        {
            Id = copy.Id,
            BookId = copy.BookId
        };

        return Ok(copyDto);
    }

    // POST: api/Copies
    [HttpPost]
    public async Task<ActionResult<CopyDTO>> CreateCopy([FromBody] CreateCopyDTO createCopyDto)
    {
        var book = await _context.Books.FindAsync(createCopyDto.BookId);
        if (book == null)
        {
            return BadRequest("Book not found.");
        }

        var copy = new Copy
        {
            BookId = createCopyDto.BookId
        };

        _context.Copies.Add(copy);
        await _context.SaveChangesAsync();

        var copyDto = new CopyDTO
        {
            Id = copy.Id,
            BookId = copy.BookId
        };

        return CreatedAtAction(nameof(GetCopy), new { id = copy.Id }, copyDto);
    }

    // PUT: api/Copies/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCopy(int id, [FromBody] UpdateCopyDTO updateCopyDto)
    {
        var copy = await _context.Copies.FindAsync(id);

        if (copy == null)
        {
            return NotFound();
        }

        var book = await _context.Books.FindAsync(updateCopyDto.BookId);
        if (book == null)
        {
            return BadRequest("Book not found.");
        }

        copy.BookId = updateCopyDto.BookId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Copies/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCopy(int id)
    {
        var copy = await _context.Copies.FindAsync(id);
        if (copy == null)
        {
            return NotFound();
        }

        _context.Copies.Remove(copy);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

