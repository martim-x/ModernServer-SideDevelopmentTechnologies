using DAL003;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder();

Repository.JSONFileName = "Celebrities.json";

var celebritiesPath = Path.Combine(builder.Environment.ContentRootPath, "Celebrities");

using (IRepository repository = Repository.Create("Celebrities"))
{
    var app = builder.Build();

    app.MapGet("/Celebrities", () => repository.getAllCelebrities());

    app.MapGet("/Celebrities/{id:int}", (int id) => repository.getCelebrityById(id));

    app.MapGet(
        "/Celebrities/BySurname/{surname}",
        (string surname) => repository.getCelebritiesBySurname(surname)
    );

    app.MapGet(
        "/Celebrities/PhotoPathById/{id:int}",
        (int id) => repository.getPhotoPathById(id) ?? string.Empty
    );

    app.MapGet("/", () => "Hello World!");

    app.UseStaticFiles(
        new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(celebritiesPath),
            RequestPath = "/Photo",
        }
    );

    app.UseStaticFiles(
        new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(celebritiesPath),
            RequestPath = "/Celebrities/download",
            OnPrepareResponse = ctx =>
                ctx.Context.Response.Headers.Append(
                    "Content-Disposition",
                    $"attachment; filename=\"{ctx.File.Name}\""
                ),
            // Content-Disposition: attachment; filename="Chomsky.jpg"
            // Сontent-Disposition: attachment; filename="Codd.jpg"
        }
    );

    app.UseDirectoryBrowser(
        new DirectoryBrowserOptions
        {
            FileProvider = new PhysicalFileProvider(celebritiesPath),
            RequestPath = "/Celebrities/download",
        }
    );

    app.Run();
}
