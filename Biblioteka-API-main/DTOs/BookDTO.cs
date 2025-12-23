using System.Text.Json.Serialization;
using BibliotekaAPI.DTOs;

namespace BibliotekaAPI.DTOs;

public class BookDTO
{
    [JsonPropertyOrder(0)]
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyOrder(1)]
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
    [JsonPropertyOrder(2)]
    [JsonPropertyName("year")]
    public int Year { get; set; }
    [JsonPropertyOrder(3)]
    [JsonPropertyName("author")]
    public AuthorDTO Author { get; set; } = null!;
}

public class CreateBookDTO
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
    [JsonPropertyName("year")]
    public int Year { get; set; }
    [JsonPropertyName("authorId")]
    public int AuthorId { get; set; }
}

public class UpdateBookDTO
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
    [JsonPropertyName("year")]
    public int Year { get; set; }
    [JsonPropertyName("authorId")]
    public int AuthorId { get; set; }
}

