using System.Text.Json;
using System.Text.Json.Serialization;

namespace Github_trending_cli.Github.Models;

public class SearchResults
{
    [JsonPropertyName("total_count")]
    public required uint TotalCount { get; set; }

    [JsonPropertyName("incomplete_results")]
    public required bool IncompleteResults { get; set; }

    [JsonPropertyName("items")]
    public required List<SearchItem>? Items { get; set; }
}

public class SearchItem
{
    [JsonPropertyName("full_name")]
    public required string FullName { get; set; }
    
    [JsonPropertyName("description")]
    public required string? Description { get; set; }
    
    [JsonPropertyName("stargazers_count")]
    public required uint Stars { get; set; }
    
    [JsonPropertyName("language")]
    public required string? Language { get; set; }
}