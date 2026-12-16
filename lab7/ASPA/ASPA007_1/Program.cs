using DAL_Celebrity;
using DAL_Celebrity_MSSQL;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
builder
    .Configuration.AddJsonFile("Celebrities.config.json")
    .AddEnvironmentVariables()
    .AddCommandLine(args);
var config = builder.Configuration.GetRequiredSection("Celebrities");
var photoRoot = Path.GetFullPath(
    config["PhotosFolder"] ?? "Photos",
    builder.Environment.ContentRootPath
);
var photoPrefix = new PathString(config["PhotosRequestPath"] ?? "/Photos");
var connection = config["ConnectionString"];
if (string.IsNullOrWhiteSpace(connection))
    throw new InvalidOperationException(
        "Set Celebrities__ConnectionString to the SQL Server connection string."
    );

Directory.CreateDirectory(photoRoot);
builder.Services.AddSingleton(new PhotoSettings(photoRoot, photoPrefix.Value!));
builder.Services.AddScoped<IRepository<Celebrity, Lifeevent>>(_ => Repository.Create(connection));
builder.Services.AddMemoryCache();
builder.Services.AddRazorPages();

var app = builder.Build();
app.UseStaticFiles(
    new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(photoRoot),
        RequestPath = photoPrefix,
        OnPrepareResponse = context =>
            context.Context.Response.Headers["X-Content-Type-Options"] = "nosniff",
    }
);
app.MapRazorPages();
app.Run();

public sealed record PhotoSettings(string Directory, string Prefix)
{
    public string Url(string? path)
    {
        var filename = Path.GetFileName(path);
        if (string.IsNullOrWhiteSpace(filename) || !File.Exists(Path.Combine(Directory, filename)))
            filename = "no-photo.svg";
        return Prefix + "/" + Uri.EscapeDataString(filename);
    }
}
