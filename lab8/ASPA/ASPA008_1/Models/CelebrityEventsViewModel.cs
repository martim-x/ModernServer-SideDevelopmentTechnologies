namespace Models;

using DAL_Celebrity;

public sealed class CelebrityEventsViewModel
{
    public required Celebrity Celebrity { get; init; }
    public IReadOnlyList<Lifeevent> Lifeevents { get; init; } = [];
}
