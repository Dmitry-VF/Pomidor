using System.Text.Json.Serialization;

namespace Pomidor.Models.Api;

public class CloudOrgListResponse
{
    [JsonPropertyName("organizations")]
    public List<CloudOrgEntry> Organizations { get; set; } = [];
}

public class CloudOrgEntry
{
    [JsonPropertyName("id")]    public string Id    { get; set; } = "";
    [JsonPropertyName("title")] public string Title { get; set; } = "";
}
