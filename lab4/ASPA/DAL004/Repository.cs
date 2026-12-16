using System.Text.Json;

namespace DAL004;

public class Repository : IRepository
{
    public static string JSONFileName { get; set; } = "Celebrities.json";
    public string BasePath { get; }
    private string JsonPath => Path.Combine(this.BasePath, JSONFileName);

    private List<Celebrity> celebrities = [];
    private int changes;

    private Repository(string basePath)
    {
        this.BasePath = Path.GetFullPath(basePath);
        if (File.Exists(this.JsonPath))
            this.Load();
    }

    public static Repository Create(string basePath) => new Repository(basePath);

    private void Load()
    {
        string json = File.ReadAllText(this.JsonPath);
        this.celebrities = JsonSerializer.Deserialize<List<Celebrity>>(json) ?? [];
        this.changes = 0;
    }

    public void Reset()
    {
        string seed = Path.Combine(this.BasePath, "Celebrities.seed.json");
        File.Copy(seed, this.JsonPath, overwrite: true); // overwrite: true — именованный аргумент
        this.Load();
    }

    private int NextId() => this.celebrities.Count == 0 ? 1 : this.celebrities.Max(c => c.Id) + 1;

    public Celebrity[] getAllCelebrities() => [.. this.celebrities];

    public Celebrity? getCelebrityById(int id) => this.celebrities.Find(c => c.Id == id);

    public Celebrity[] getCelebritiesBySurname(string surname) =>
        [
            .. this.celebrities.Where(c =>
                string.Equals(c.Surname, surname, StringComparison.OrdinalIgnoreCase)
            ),
        ];

    public string? getPhotoPathById(int id) => this.getCelebrityById(id)?.PhotoPath;

    public int? addCelebrity(Celebrity celebrity)
    {
        int id = this.NextId();
        this.celebrities.Add(celebrity with { Id = id });
        this.changes++;
        return id;
    }

    public bool delCelebrityById(int id)
    {
        Celebrity? celebrity = this.getCelebrityById(id);
        if (celebrity == null)
            return false;

        this.celebrities.Remove(celebrity);
        this.changes++;
        return true;
    }

    public int? updCelebrityById(int id, Celebrity celebrity)
    {
        Celebrity? old = this.getCelebrityById(id);
        if (old == null)
            return null;

        // По заданию Id вычисляется после удаления старой записи.
        this.celebrities.Remove(old);
        return this.addCelebrity(celebrity);
    }

    public int SaveChanges()
    {
        if (!File.Exists(this.JsonPath))
            throw new FileNotFoundException($"Файл {this.JsonPath} не найден.", this.JsonPath);

        File.WriteAllText(this.JsonPath, JsonSerializer.Serialize(this.celebrities));
        int saved = this.changes;
        this.changes = 0;
        return saved;
    }

    public void Dispose() { }
}
