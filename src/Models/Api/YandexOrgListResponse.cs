using System.Text.Json.Serialization;

namespace Pomidor.Models.Api;

public class YandexOrgListResponse
{
    [JsonPropertyName("organizations")]
    public List<YandexOrgEntry> Organizations { get; set; } = [];
}

public class YandexOrgEntry
{
    [JsonPropertyName("id")]   public long   Id   { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; } = "";
}
