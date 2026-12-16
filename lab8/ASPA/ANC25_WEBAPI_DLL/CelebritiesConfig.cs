namespace Models;

public sealed class CelebritiesConfig
{
    public string PhotosRequestPath { get; set; } = "/Photos";
    public string PhotosFolder { get; set; } = "Photos";
    public string ConnectionString { get; set; } = string.Empty;
    public string ISO3166Alpha2Path { get; set; } =
        "CountryCodes/iso3166-1-alpha2-country-codes.json";
}
