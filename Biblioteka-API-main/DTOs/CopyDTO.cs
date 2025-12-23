using System.Text.Json.Serialization;

namespace BibliotekaAPI.DTOs;

public class CopyDTO
{
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyName("book_id")]
    public int BookId { get; set; }
}

public class CreateCopyDTO
{
    [JsonPropertyName("book_id")]
    public int BookId { get; set; }
}

public class UpdateCopyDTO
{
    [JsonPropertyName("book_id")]
    public int BookId { get; set; }
}

