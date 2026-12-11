using DAL_Celebrity;

namespace Models;

public sealed class AllLifeEventsViewModel
{
    public IReadOnlyList<Lifeevent> Lifeevents { get; init; } = [];
    public IReadOnlyDictionary<int, string> CelebritiesById { get; init; } =
        new Dictionary<int, string>();
}
