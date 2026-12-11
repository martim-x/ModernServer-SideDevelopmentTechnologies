using DAL004;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
Repository.JSONFileName = "Celebrities.json";
using IRepository repository = Repository.Create(Path.Combine(AppContext.BaseDirectory, "Celebrities"));
var app = builder.Build();
app.UseExceptionHandler("/Celebrities/Error");

app.MapGet("/Celebrities", () => repository.getAllCelebrities());
app.MapGet("/Celebrities/{id:int}", (int id) =>
    repository.getCelebrityById(id) is { } celebrity
        ? Results.Ok(celebrity)
        : Results.NotFound($"Found by Id: /Celebrities, Celebrity Id = {id}"));

// П. 4: унаследованный POST без фильтров до выполнения п. 5.
// app.MapPost("/Celebrities", AddCelebrity);

var add = app.MapPost("/Celebrities", (Celebrity? celebrity) => AddCelebrity(celebrity!));

// П. 5: три последовательных inline-фильтра.
add.AddEndpointFilter(async (context, next) =>
{
    var celebrity = context.GetArgument<Celebrity?>(0)
        ?? throw new ArgumentNullException("celebrity", "POST /Celebrities error, Celebrity is null");
    if (celebrity.Surname is null || celebrity.Surname.Length < 2)
        throw new InvalidCelebrityException("POST /Celebrities error, Surname is wrong");
    return await next(context);
});
add.AddEndpointFilter(async (context, next) =>
{
    var celebrity = context.GetArgument<Celebrity?>(0)
        ?? throw new ArgumentNullException("celebrity", "POST /Celebrities error, Celebrity is null");
    if (repository.getCelebritiesBySurname(celebrity.Surname).Length > 0)
        throw new InvalidCelebrityException("POST /Celebrities error, Surname is doubled");
    return await next(context);
});
add.AddEndpointFilter(async (context, next) =>
{
    var celebrity = context.GetArgument<Celebrity?>(0)
        ?? throw new ArgumentNullException("celebrity", "POST /Celebrities error, Celebrity is null");
    var photoName = Path.GetFileName(celebrity.PhotoPath);
    if (string.IsNullOrEmpty(photoName) || !File.Exists(Path.Combine(repository.BasePath, photoName)))
        context.HttpContext.Response.Headers["X-Celebrity"] = $"NotFound={photoName}";
    return await next(context);
});

IResult AddCelebrity(Celebrity celebrity)
{
    int? id = repository.addCelebrity(celebrity);
    if (id is null) throw new AddCelebrityException("POST /Celebrities error, id == null");
    if (repository.SaveChanges() <= 0) throw new SaveException("/Celebrities error, SaveChanges() <= 0");
    return Results.Ok(new Celebrity(id.Value, celebrity.Firstname, celebrity.Surname, celebrity.PhotoPath));
}

app.MapDelete("/Celebrities/{id:int}", (int id) =>
{
    if (!repository.delCelebrityById(id)) return Results.NotFound($"Delete by Id:DELETE /Celebrities error, Id = {id}");
    if (repository.SaveChanges() <= 0) throw new SaveException("/Celebrities error, SaveChanges() <= 0");
    return Results.Ok($"Celebrity with Id = {id} deleted");
});
app.MapPut("/Celebrities/{id:int}", (int id, Celebrity celebrity) =>
{
    int? newId = repository.updCelebrityById(id, celebrity);
    if (newId is null) return Results.NotFound($"Update by Id:PUT /Celebrities error, Id = {id}");
    if (repository.SaveChanges() <= 0) throw new SaveException("/Celebrities error, SaveChanges() <= 0");
    return Results.Ok(new Celebrity(newId.Value, celebrity.Firstname, celebrity.Surname, celebrity.PhotoPath));
});
app.MapFallback((HttpContext ctx) => Results.NotFound(new { error = $"path {ctx.Request.Path} not supported" }));
app.Map("/Celebrities/Error", (HttpContext ctx) => ErrorResponse(ctx, app.Environment.EnvironmentName));
app.Run();

static IResult ErrorResponse(HttpContext ctx, string environment)
{
    Exception? ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;
    return ex switch
    {
        InvalidCelebrityException => Results.Conflict(ex.Message),
        BadHttpRequestException => Results.BadRequest(ex.Message),
        SaveException => Results.Problem(title: "ASPA005/SaveChanges", detail: ex.Message, instance: environment, statusCode: 500),
        AddCelebrityException => Results.Problem(title: "ASPA005/addCelebrity", detail: ex.Message, instance: environment, statusCode: 500),
        _ => Results.Problem(title: "ASPA005", detail: ex?.Message ?? "Panic", instance: environment, statusCode: 500)
    };
}

public sealed class InvalidCelebrityException(string message) : Exception($"Value:{message}");
public sealed class SaveException(string message) : Exception(message);
public sealed class AddCelebrityException(string message) : Exception(message);
