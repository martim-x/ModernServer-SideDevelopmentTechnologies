namespace Models;

using DAL_Celebrity;

public sealed class CelebrityDetailsViewModel
{
    public required Celebrity Celebrity { get; init; }
    public IReadOnlyList<Lifeevent> Lifeevents { get; init; } = [];
    public IReadOnlyDictionary<string, string> WikiReferences { get; init; } =
        new Dictionary<string, string>();
    public string? FacebookInfo { get; init; }
}
