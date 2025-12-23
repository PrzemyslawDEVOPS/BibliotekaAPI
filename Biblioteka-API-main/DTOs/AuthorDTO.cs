using System.Text.Json.Serialization;

namespace BibliotekaAPI.DTOs;

public class AuthorDTO
{
    [JsonPropertyOrder(0)]
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonPropertyOrder(1)]
    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = string.Empty;
    [JsonPropertyOrder(2)]
    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = string.Empty;
}

public class CreateAuthorDTO
{
    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = string.Empty;
    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = string.Empty;
}

public class UpdateAuthorDTO
{
    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = string.Empty;
    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = string.Empty;
}

