using System.Text.Json;

namespace DAL004;

public class Repository : IRepository
{
    public static string JSONFileName { get; set; } = "Celebrities.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public string BasePath { get; }

    private Celebrity[] _celebrities = [];

    private int _changes;

    private Repository(string basePath)
    {
        BasePath = Path.GetFullPath(basePath);
        LoadIfExists();
    }

    public static IRepository Create(string basePath) => new Repository(basePath);

    private string JsonPath => Path.Combine(BasePath, JSONFileName);

    private void LoadIfExists()
    {
        if (!File.Exists(JsonPath))
        {
            _celebrities = [];
            return;
        }

        _celebrities =
            JsonSerializer.Deserialize<Celebrity[]>(File.ReadAllText(JsonPath), JsonOptions) ?? [];
    }

    private int NextId() =>
        _celebrities.Length == 0 ? 1 : _celebrities.Max(celebrity => celebrity.Id) + 1;

    public Celebrity[] getAllCelebrities() => _celebrities;

    public Celebrity? getCelebrityById(int id) =>
        _celebrities.FirstOrDefault(celebrity => celebrity.Id == id);

    public Celebrity[] getCelebritiesBySurname(string Surname) =>
        _celebrities
            .Where(celebrity =>
                celebrity.Surname.Equals(Surname, StringComparison.OrdinalIgnoreCase)
            )
            .ToArray();

    public string? getPhotoPathById(int id) =>
        _celebrities.FirstOrDefault(celebrity => celebrity.Id == id)?.PhotoPath;

    public int? addCelebrity(Celebrity celebrity)
    {
        int id = NextId();
        _celebrities = _celebrities.Append(celebrity with { Id = id }).ToArray();
        _changes++;
        return id;
    }

    public bool delCelebrityById(int id)
    {
        int index = Array.FindIndex(_celebrities, celebrity => celebrity.Id == id);
        if (index < 0)
        {
            return false;
        }

        _celebrities = _celebrities.Where((_, position) => position != index).ToArray();
        _changes++;
        return true;
    }

    public int? updCelebrityById(int id, Celebrity celebrity)
    {
        int index = Array.FindIndex(_celebrities, item => item.Id == id);
        if (index < 0)
        {
            return null;
        }

        _celebrities = _celebrities.Where((_, position) => position != index).ToArray();
        int newId = NextId();
        _celebrities = _celebrities.Append(celebrity with { Id = newId }).ToArray();
        _changes++;
        return newId;
    }

    public int SaveChanges()
    {
        _ = File.ReadAllText(JsonPath);
        File.WriteAllText(JsonPath, JsonSerializer.Serialize(_celebrities, JsonOptions));

        int changes = _changes;
        _changes = 0;
        return changes;
    }

    public void Dispose() { }
}
