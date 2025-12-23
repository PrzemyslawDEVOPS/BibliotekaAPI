namespace BibliotekaAPI.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    
    // Foreign key
    public int AuthorId { get; set; }
    
    // Navigation properties
    public Author Author { get; set; } = null!;
    public ICollection<Copy> Copies { get; set; } = new List<Copy>();
}

