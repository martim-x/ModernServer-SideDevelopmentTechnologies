using DAL_Celebrity;
using Microsoft.EntityFrameworkCore;

namespace DAL_Celebrity_MSSQL;

/// <summary>Создаёт схему и тестовые записи LES. Удаление БД выключено по умолчанию.</summary>
public sealed class Init(string connectionString)
{
    public void Execute(bool delete = false, bool create = true)
    {
        using var context = new Context(connectionString);
        if (delete)
            context.Database.EnsureDeleted();
        if (create)
            context.Database.EnsureCreated();
        if (!context.Celebrities.Any())
            Seed(context);
    }

    private static void Seed(Context context)
    {
        var celebrities = new[]
        {
            new Celebrity
            {
                FullName = "Noam Chomsky",
                Nationality = "US",
                ReqPhotoPath = "Chomsky.jpg",
            },
            new Celebrity
            {
                FullName = "Tim Berners-Lee",
                Nationality = "UK",
                ReqPhotoPath = "Berners-Lee.jpg",
            },
            new Celebrity
            {
                FullName = "Edgar Codd",
                Nationality = "US",
                ReqPhotoPath = "Codd.jpg",
            },
            new Celebrity
            {
                FullName = "Donald Knuth",
                Nationality = "US",
                ReqPhotoPath = "Knuth.jpg",
            },
            new Celebrity
            {
                FullName = "Linus Torvalds",
                Nationality = "US",
                ReqPhotoPath = "Linus.jpg",
            },
            new Celebrity
            {
                FullName = "John Neumann",
                Nationality = "US",
                ReqPhotoPath = "Neumann.jpg",
            },
            new Celebrity
            {
                FullName = "Edsger Dijkstra",
                Nationality = "NL",
                ReqPhotoPath = "Dijkstra.jpg",
            },
            new Celebrity
            {
                FullName = "Ada Lovelace",
                Nationality = "UK",
                ReqPhotoPath = "Lovelace.jpg",
            },
            new Celebrity
            {
                FullName = "Charles Babbage",
                Nationality = "UK",
                ReqPhotoPath = "Babbage.jpg",
            },
            new Celebrity
            {
                FullName = "Andrew Tanenbaum",
                Nationality = "NL",
                ReqPhotoPath = "Tanenbaum.jpg",
            },
        };
        context.Celebrities.AddRange(celebrities);
        context.SaveChanges();

        var birthdays = new DateTime[]
        {
            new(1928, 12, 7),
            new(1955, 6, 8),
            new(1923, 8, 23),
            new(1938, 1, 10),
            new(1969, 12, 28),
            new(1903, 12, 28),
            new(1930, 12, 28),
            new(1852, 11, 27),
            new(1791, 12, 26),
            new(1944, 3, 16),
        };
        var milestones = new (DateTime Date, string Description)[]
        {
            (new(1955, 1, 1), "Издание книги \"Логическая структура лингвистической теории\""),
            (new(1989, 6, 8), "В CERN предложил \"Гиппертекстовый проект\""),
            (new(2003, 4, 18), "Дата смерти"),
            (new(1974, 1, 1), "Премия Тьюринга"),
            (new(1991, 9, 17), "Выложил исходный код OS Linus (версии 0.01)"),
            (new(1957, 2, 8), "Дата смерти"),
            (new(2002, 8, 6), "Дата смерти"),
            (new(1852, 11, 27), "Дата смерти"),
            (new(1871, 10, 18), "Дата смерти"),
            (new(1987, 1, 1), "Cоздал OS MINIX — бесплатную Unix-подобную систему"),
        };
        var events = new List<Lifeevent>(20);
        for (var index = 0; index < celebrities.Length; index++)
        {
            var celebrityId = index + 1;
            events.Add(
                new Lifeevent
                {
                    CelebrityId = celebrityId,
                    Date = birthdays[index],
                    Description = "Дата рождения",
                }
            );
            events.Add(
                new Lifeevent
                {
                    CelebrityId = celebrityId,
                    Date = milestones[index].Date,
                    Description = milestones[index].Description,
                }
            );
        }
        context.Lifeevents.AddRange(events);
        context.SaveChanges();
    }
}
