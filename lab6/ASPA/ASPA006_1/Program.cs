using DAL_Celebrity;
using DAL_Celebrity_MSSQL;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("Celebrities.config.json", optional: false, reloadOnChange: true);
builder.Configuration.AddEnvironmentVariables();
builder.Services.Configure<CelebritiesConfig>(builder.Configuration.GetSection("Celebrities"));
builder.Services.AddScoped<IRepository>(services =>
{
    var settings = services.GetRequiredService<IOptions<CelebritiesConfig>>().Value;
    if (string.IsNullOrWhiteSpace(settings.ConnectionString))
        throw new InvalidOperationException(
            "Set Celebrities:ConnectionString in Celebrities.config.json or Celebrities__ConnectionString environment variable."
        );
    return (IRepository)Repository.Create(settings.ConnectionString);
});

var app = builder.Build();
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseDefaultFiles();
app.UseStaticFiles();
var photoSettings = app.Services.GetRequiredService<IOptions<CelebritiesConfig>>().Value;
var photoRoot = Path.GetFullPath(photoSettings.PhotosFolder, app.Environment.ContentRootPath);
app.UseStaticFiles(
    new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(photoRoot),
        RequestPath = photoSettings.PhotosRequestPath,
    }
);
app.MapCelebrityApi();
app.Run();

public sealed class CelebritiesConfig
{
    public string PhotosRequestPath { get; set; } = "/Photos";
    public string PhotosFolder { get; set; } = "Photos";
    public string ConnectionString { get; set; } = string.Empty;
}
