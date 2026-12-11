namespace Models;

using System.Text.Json.Serialization;

public sealed class CountryCode
{
    [JsonPropertyName("countryLabel")]
    public string CountryLabel { get; init; } = string.Empty;

    [JsonPropertyName("code")]
    public string Code { get; init; } = string.Empty;
}
