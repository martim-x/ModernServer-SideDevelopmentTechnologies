using DAL_Celebrity;
using Microsoft.EntityFrameworkCore;

namespace DAL_Celebrity_MSSQL;

public sealed class Repository : IRepository
{
    private readonly Context _context;
    private bool _disposed;

    public Repository(string connectionString) => _context = new Context(connectionString);

    public static IRepository Create(string connectionString) => new Repository(connectionString);

    public List<Celebrity> GetAllCelebrities() =>
        _context.Celebrities.AsNoTracking().OrderBy(item => item.Id).ToList();

    public Celebrity? GetCelebrityById(int id) =>
        _context.Celebrities.AsNoTracking().FirstOrDefault(item => item.Id == id);

    public bool AddCelebrity(Celebrity celebrity)
    {
        ArgumentNullException.ThrowIfNull(celebrity);
        var entity = new Celebrity
        {
            FullName = celebrity.FullName,
            Nationality = celebrity.Nationality,
            ReqPhotoPath = celebrity.ReqPhotoPath,
        };
        _context.Celebrities.Add(entity);
        if (_context.SaveChanges() != 1)
            return false;
        celebrity.Id = entity.Id;
        return true;
    }

    public bool DelCelebrity(int id)
    {
        var entity = _context.Celebrities.FirstOrDefault(item => item.Id == id);
        if (entity is null)
            return false;
        _context.Celebrities.Remove(entity);
        return _context.SaveChanges() > 0;
    }

    public bool UpdCelebrity(int id, Celebrity celebrity)
    {
        ArgumentNullException.ThrowIfNull(celebrity);
        var entity = _context.Celebrities.FirstOrDefault(item => item.Id == id);
        if (entity is null)
            return false;
        entity.FullName = celebrity.FullName;
        entity.Nationality = celebrity.Nationality;
        entity.ReqPhotoPath = celebrity.ReqPhotoPath;
        _context.SaveChanges();
        return true;
    }

    public int GetCelebrityIdByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return 0;
        return _context
            .Celebrities.AsNoTracking()
            .Where(item => item.FullName.Contains(name))
            .OrderBy(item => item.Id)
            .Select(item => item.Id)
            .FirstOrDefault();
    }

    public List<Lifeevent> GetAllLifeevents() =>
        _context.Lifeevents.AsNoTracking().OrderBy(item => item.Id).ToList();

    public Lifeevent? GetLifeevetById(int id) =>
        _context.Lifeevents.AsNoTracking().FirstOrDefault(item => item.Id == id);

    public bool DelLifeevent(int id)
    {
        var entity = _context.Lifeevents.FirstOrDefault(item => item.Id == id);
        if (entity is null)
            return false;
        _context.Lifeevents.Remove(entity);
        return _context.SaveChanges() > 0;
    }

    public bool AddLifeevent(Lifeevent lifeevent)
    {
        ArgumentNullException.ThrowIfNull(lifeevent);
        var entity = new Lifeevent
        {
            CelebrityId = lifeevent.CelebrityId,
            Date = lifeevent.Date,
            Description = lifeevent.Description,
            ReqPhotoPath = lifeevent.ReqPhotoPath,
        };
        _context.Lifeevents.Add(entity);
        if (_context.SaveChanges() != 1)
            return false;
        lifeevent.Id = entity.Id;
        return true;
    }

    public bool UpdLifeevent(int id, Lifeevent lifeevent)
    {
        ArgumentNullException.ThrowIfNull(lifeevent);
        var entity = _context.Lifeevents.FirstOrDefault(item => item.Id == id);
        if (entity is null)
            return false;
        entity.CelebrityId = lifeevent.CelebrityId;
        entity.Date = lifeevent.Date;
        entity.Description = lifeevent.Description;
        entity.ReqPhotoPath = lifeevent.ReqPhotoPath;
        _context.SaveChanges();
        return true;
    }

    public List<Lifeevent> GetLifeeventsByCelebrityId(int celebrityId) =>
        _context
            .Lifeevents.AsNoTracking()
            .Where(item => item.CelebrityId == celebrityId)
            .OrderBy(item => item.Id)
            .ToList();

    public Celebrity? GetCelebrityByLifeeventId(int lifeeventId) =>
        (
            from celebrity in _context.Celebrities.AsNoTracking()
            join lifeevent in _context.Lifeevents.AsNoTracking()
                on celebrity.Id equals lifeevent.CelebrityId
            where lifeevent.Id == lifeeventId
            select celebrity
        ).FirstOrDefault();

    public void Dispose()
    {
        if (_disposed)
            return;
        _context.Dispose();
        _disposed = true;
    }
}
