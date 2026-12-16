using Microsoft.Extensions.FileProviders;
using Models;

var builder = WebApplication.CreateBuilder(args);
builder.AddCelebritiesConfiguration();
builder.AddCelebritiesServices();
builder.Services.AddControllersWithViews();

var app = builder.Build();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCelebritiesErrorHandler("ANC28");

// П. 3: те же endpoint-ы знаменитостей, событий и фото, что и в ЛР6.
app.MapCelebrityApi();
app.UseAuthorization();

var celebrityOptions = app
    .Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<CelebritiesConfig>>()
    .Value;
var photosPath = Path.GetFullPath(celebrityOptions.PhotosFolder, app.Environment.ContentRootPath);
Directory.CreateDirectory(photosPath);
app.UseStaticFiles(
    new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(photosPath),
        RequestPath = celebrityOptions.PhotosRequestPath,
        OnPrepareResponse = context =>
            context.Context.Response.Headers["X-Content-Type-Options"] = "nosniff",
    }
);

app.MapControllerRoute(
    name: "new-celebrity",
    pattern: "0",
    defaults: new { controller = "Celebrities", action = "NewHumanForm" }
);
app.MapControllerRoute(
    name: "celebrity",
    pattern: "{id:int:min(1)}",
    defaults: new { controller = "Celebrities", action = "Human" }
);
app.MapControllerRoute(name: "default", pattern: "{controller=Celebrities}/{action=Index}/{id?}");
app.Run();
