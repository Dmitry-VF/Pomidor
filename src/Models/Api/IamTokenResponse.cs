using System.Text.Json.Serialization;

namespace Pomidor.Models.Api;

public class IamTokenResponse
{
    [JsonPropertyName("iamToken")]  public string IamToken  { get; set; } = "";
    [JsonPropertyName("expiresAt")] public string ExpiresAt { get; set; } = "";
}
