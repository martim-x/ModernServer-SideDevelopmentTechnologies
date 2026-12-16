using DAL_Celebrity;
using DAL_Celebrity_MSSQL;
using Microsoft.Extensions.Options;

public static class ApiEndpoints
{
    public static WebApplication MapCelebrityApi(this WebApplication app)
    {
        var celebrities = app.MapGroup("/api/Celebrities");
        celebrities.MapGet("/", (IRepository repo) => repo.GetAllCelebrities());
        celebrities.MapGet(
            "/{id:int:min(1)}",
            (int id, IRepository repo) =>
                repo.GetCelebrityById(id) ?? throw Missing($"#404001:Celebrity Id = {id}")
        );
        celebrities.MapGet(
            "/Lifeevents/{id:int:min(1)}",
            (int id, IRepository repo) =>
                repo.GetCelebrityByLifeeventId(id) ?? throw Missing($"#404001:Lifeevent Id = {id}")
        );
        celebrities.MapDelete(
            "/{id:int:min(1)}",
            (int id, IRepository repo) =>
            {
                if (!repo.DelCelebrity(id))
                    throw Missing($"#404002:Celebrity Id = {id}");
                return Results.Ok($"Celebrity with Id = {id} deleted");
            }
        );
        celebrities.MapPost(
            "/",
            (Celebrity celebrity, IRepository repo) =>
            {
                Validate(celebrity);
                if (!repo.AddCelebrity(celebrity))
                    throw new InvalidOperationException("Could not add celebrity.");
                return Results.Ok(celebrity);
            }
        );
        celebrities.MapPut(
            "/{id:int:min(1)}",
            (int id, Celebrity celebrity, IRepository repo) =>
            {
                Validate(celebrity);
                if (!repo.UpdCelebrity(id, celebrity))
                    throw Missing($"#404003:Celebrity Id = {id}");
                return Results.Ok(repo.GetCelebrityById(id));
            }
        );
        celebrities.MapGet(
            "/photo/{fname}",
            (string fname, IOptions<CelebritiesConfig> options) =>
            {
                var settings = options.Value;
                var fileName = Path.GetFileName(fname);
                if (!string.Equals(fileName, fname, StringComparison.Ordinal))
                    throw new ArgumentException("Photo name must be a file name.");
                var root = Path.GetFullPath(settings.PhotosFolder, app.Environment.ContentRootPath);
                var path = Path.GetFullPath(fileName, root);
                if (
                    !path.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal)
                    || !File.Exists(path)
                )
                    throw Missing($"#404006:Photo = {fileName}");
                return Results.File(path, GetContentType(path));
            }
        );

        var lifeevents = app.MapGroup("/api/Lifeevents");
        lifeevents.MapGet("/", (IRepository repo) => repo.GetAllLifeevents());
        lifeevents.MapGet(
            "/{id:int:min(1)}",
            (int id, IRepository repo) =>
                repo.GetLifeevetById(id) ?? throw Missing($"#404005:Lifeevent Id = {id}")
        );
        lifeevents.MapGet(
            "/Celebrities/{id:int:min(1)}",
            (int id, IRepository repo) =>
            {
                if (repo.GetCelebrityById(id) is null)
                    throw Missing($"#404001:Celebrity Id = {id}");
                return repo.GetLifeeventsByCelebrityId(id);
            }
        );
        lifeevents.MapDelete(
            "/{id:int:min(1)}",
            (int id, IRepository repo) =>
            {
                if (!repo.DelLifeevent(id))
                    throw Missing($"#404004:Lifeevent Id = {id}");
                return Results.Ok($"Lifeevent with Id = {id} deleted");
            }
        );
        lifeevents.MapPost(
            "/",
            (Lifeevent lifeevent, IRepository repo) =>
            {
                Validate(lifeevent);
                if (repo.GetCelebrityById(lifeevent.CelebrityId) is null)
                    throw Missing($"#404001:Celebrity Id = {lifeevent.CelebrityId}");
                if (!repo.AddLifeevent(lifeevent))
                    throw new InvalidOperationException("Could not add lifeevent.");
                return Results.Ok(lifeevent);
            }
        );
        lifeevents.MapPut(
            "/{id:int:min(1)}",
            (int id, Lifeevent lifeevent, IRepository repo) =>
            {
                Validate(lifeevent);
                if (repo.GetCelebrityById(lifeevent.CelebrityId) is null)
                    throw Missing($"#404001:Celebrity Id = {lifeevent.CelebrityId}");
                if (!repo.UpdLifeevent(id, lifeevent))
                    throw Missing($"#404005:Lifeevent Id = {id}");
                return Results.Ok(repo.GetLifeevetById(id));
            }
        );
        return app;
    }

    private static NotFoundApiException Missing(string detail) => new(detail);

    private static void Validate(Celebrity celebrity)
    {
        ArgumentNullException.ThrowIfNull(celebrity);
        if (
            string.IsNullOrWhiteSpace(celebrity.FullName)
            || celebrity.Nationality is not { Length: 2 }
            || !celebrity.Nationality.All(char.IsAsciiLetter)
        )
            throw new ArgumentException(
                "FullName is required and Nationality must contain two ISO letters."
            );
    }

    private static void Validate(Lifeevent lifeevent)
    {
        ArgumentNullException.ThrowIfNull(lifeevent);
        if (lifeevent.CelebrityId < 1 || string.IsNullOrWhiteSpace(lifeevent.Description))
            throw new ArgumentException("CelebrityId and Description are required.");
    }

    private static string GetContentType(string path) =>
        Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "application/octet-stream",
        };
}

public sealed class NotFoundApiException(string message) : Exception(message);
