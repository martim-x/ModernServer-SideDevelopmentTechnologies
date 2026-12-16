using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Models;

public sealed class CountryCodes
{
    private readonly IReadOnlyList<CountryCode> _codes;

    public CountryCodes(IOptions<CelebritiesConfig> options, IWebHostEnvironment environment)
    {
        var path = Path.GetFullPath(options.Value.ISO3166Alpha2Path, environment.ContentRootPath);
        if (!File.Exists(path))
            throw new FileNotFoundException("ISO 3166 alpha-2 data file was not found.", path);

        _codes =
            JsonSerializer.Deserialize<List<CountryCode>>(
                File.ReadAllText(path),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            ) ?? [];
    }

    public IReadOnlyList<CountryCode> All => _codes;

    public IReadOnlyList<SelectListItem> AsSelectList(string? selected = null) =>
        _codes
            .OrderBy(item => item.CountryLabel, StringComparer.CurrentCulture)
            .Select(item => new SelectListItem
            {
                Text = $"{item.CountryLabel} ({item.Code})",
                Value = item.Code,
                Selected = string.Equals(item.Code, selected, StringComparison.OrdinalIgnoreCase),
            })
            .ToArray();
}
