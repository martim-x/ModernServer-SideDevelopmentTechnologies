using DAL_Celebrity;
using DAL_Celebrity_MSSQL;

var connectionString = Environment.GetEnvironmentVariable("CELEBRITIES_CONNECTIONSTRING");
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine("SQL Server test skipped: set CELEBRITIES_CONNECTIONSTRING first.");
    return 2;
}

Console.WriteLine("Initializing LES tables and sample data without deleting the database...");
new Init(connectionString).Execute(delete: false, create: true);
using IRepository repository = Repository.Create(connectionString);
var celebrities = repository.GetAllCelebrities();
var events = repository.GetAllLifeevents();
Console.WriteLine($"Initial rows: celebrities={celebrities.Count}, lifeevents={events.Count}");
if (celebrities.Count < 10 || events.Count < 20)
    throw new InvalidOperationException("Initialization did not produce the expected sample data.");

var marker = Guid.NewGuid().ToString("N");
var person = new Celebrity { FullName = $"DAL smoke test {marker}", Nationality = "ZZ" };
Lifeevent? lifeevent = null;
try
{
    if (!repository.AddCelebrity(person) || person.Id <= 0)
        throw new InvalidOperationException("AddCelebrity failed.");
    if (repository.GetCelebrityById(person.Id)?.FullName != person.FullName)
        throw new InvalidOperationException("GetCelebrityById failed.");
    person.FullName += " updated";
    if (!repository.UpdCelebrity(person.Id, person))
        throw new InvalidOperationException("UpdCelebrity failed.");
    if (repository.GetCelebrityIdByName(person.FullName) != person.Id)
        throw new InvalidOperationException("GetCelebrityIdByName failed.");

    lifeevent = new Lifeevent
    {
        CelebrityId = person.Id,
        Date = new DateTime(2000, 1, 1),
        Description = "DAL smoke test event",
    };
    if (!repository.AddLifeevent(lifeevent) || lifeevent.Id <= 0)
        throw new InvalidOperationException("AddLifeevent failed.");
    if (repository.GetLifeevetById(lifeevent.Id)?.Description != lifeevent.Description)
        throw new InvalidOperationException("GetLifeevetById failed.");
    if (repository.GetLifeeventsByCelebrityId(person.Id).Count != 1)
        throw new InvalidOperationException("GetLifeeventsByCelebrityId failed.");
    if (repository.GetCelebrityByLifeeventId(lifeevent.Id)?.Id != person.Id)
        throw new InvalidOperationException("GetCelebrityByLifeeventId failed.");
    lifeevent.Description += " updated";
    if (!repository.UpdLifeevent(lifeevent.Id, lifeevent))
        throw new InvalidOperationException("UpdLifeevent failed.");
    if (repository.GetLifeevetById(lifeevent.Id)?.Description != lifeevent.Description)
        throw new InvalidOperationException("Updated event was not persisted.");

    if (
        !repository.DelLifeevent(lifeevent.Id)
        || repository.GetLifeevetById(lifeevent.Id) is not null
    )
        throw new InvalidOperationException("DelLifeevent failed.");
    lifeevent = null;
    if (!repository.DelCelebrity(person.Id) || repository.GetCelebrityById(person.Id) is not null)
        throw new InvalidOperationException("DelCelebrity failed.");
    person.Id = 0;
}
finally
{
    if (lifeevent is { Id: > 0 })
        repository.DelLifeevent(lifeevent.Id);
    if (person.Id > 0)
        repository.DelCelebrity(person.Id);
}
Console.WriteLine(
    "PASS: read, create, update, search, relationship lookup and delete operations worked."
);
return 0;
