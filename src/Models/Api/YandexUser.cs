using System.Text.Json.Serialization;

namespace Pomidor.Models.Api;

public class YandexUser
{
    [JsonPropertyName("self")]    public string Self    { get; set; } = "";
    [JsonPropertyName("uid")]     public long   Uid     { get; set; }
    [JsonPropertyName("login")]   public string Login   { get; set; } = "";
    [JsonPropertyName("display")] public string Display { get; set; } = "";
    [JsonPropertyName("email")]   public string Email   { get; set; } = "";
}
