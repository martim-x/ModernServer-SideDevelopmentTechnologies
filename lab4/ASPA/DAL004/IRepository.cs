namespace DAL004;

public interface IRepository : IDisposable
{
    string BasePath { get; }

    Celebrity[] getAllCelebrities();

    Celebrity? getCelebrityById(int id);

    Celebrity[] getCelebritiesBySurname(string Surname);

    string? getPhotoPathById(int id);

    int? addCelebrity(Celebrity celebrity);

    bool delCelebrityById(int id);

    int? updCelebrityById(int id, Celebrity celebrity);

    int SaveChanges();
}
