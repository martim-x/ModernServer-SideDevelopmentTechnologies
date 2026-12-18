namespace DAL005;

public interface IRepository : IDisposable
{
    string BasePath { get; }

    Celebrity[] getAllCelebrities();

    Celebrity? getCelebrityById(int id);

    Celebrity[] getCelebritiesBySurname(string surname);

    bool hasSurname(string surname);

    string? getPhotoPathById(int id);

    int? addCelebrity(Celebrity celebrity);

    bool delCelebrityById(int id);

    int? updCelebrityById(int id, Celebrity celebrity);

    int SaveChanges();
}
