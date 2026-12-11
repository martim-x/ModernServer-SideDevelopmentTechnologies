using DAL004;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
Repository.JSONFileName = "Celebrities.json";
using IRepository repository = Repository.Create(Path.Combine(AppContext.BaseDirectory, "Celebrities"));
var app = builder.Build();
app.UseExceptionHandler("/Celebrities/Error");

Validation.SurnameFilter.Repository = repository;
Validation.PhotoExistFilter.Repository = repository;
Validation.DeleteFilter.Repository = repository;
Validation.PutFilter.Repository = repository;
// П. 14: до группировки PUT и DELETE регистрировались на app:
// app.MapDelete("/Celebrities/{id:int}", DeleteCelebrity).AddEndpointFilter<Validation.DeleteFilter>();
// app.MapPut("/Celebrities/{id:int}", UpdateCelebrity).AddEndpointFilter<Validation.PutFilter>();

// П. 15: общий префикс маршрутов.
var api = app.MapGroup("/Celebrities");
api.MapGet("", () => repository.getAllCelebrities());
api.MapGet("/{id:int}", (int id) => repository.getCelebrityById(id) is { } item
    ? Results.Ok(item) : Results.NotFound($"Found by Id: /Celebrities, Celebrity Id = {id}"));
// П. 10: перенесённый POST из ASPA005_1. В п. 11 inline-фильтры заменены классами.
/*
var add = app.MapPost("/Celebrities", (Celebrity? celebrity) => AddCelebrity(celebrity!));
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
*/

// Пп. 11–13: два класса сохраняют поведение трёх inline-фильтров.
api.MapPost("", (Celebrity? celebrity) => AddCelebrity(celebrity!))
    .AddEndpointFilter<Validation.SurnameFilter>()
    .AddEndpointFilter<Validation.PhotoExistFilter>();
api.MapDelete("/{id:int}", DeleteCelebrity).AddEndpointFilter<Validation.DeleteFilter>();
api.MapPut("/{id:int}", UpdateCelebrity).AddEndpointFilter<Validation.PutFilter>();

IResult AddCelebrity(Celebrity celebrity)
{
    int? id = repository.addCelebrity(celebrity);
    if (id is null) throw new AddCelebrityException("POST /Celebrities error, id == null");
    if (repository.SaveChanges() <= 0) throw new SaveException("/Celebrities error, SaveChanges() <= 0");
    return Results.Ok(new Celebrity(id.Value, celebrity.Firstname, celebrity.Surname, celebrity.PhotoPath));
}

IResult DeleteCelebrity(int id)
{
    if (!repository.delCelebrityById(id)) return Results.NotFound($"Delete by Id:DELETE /Celebrities error, Id = {id}");
    if (repository.SaveChanges() <= 0) throw new SaveException("/Celebrities error, SaveChanges() <= 0");
    return Results.Ok($"Celebrity with Id = {id} deleted");
}

IResult UpdateCelebrity(int id, Celebrity celebrity)
{
    int? newId = repository.updCelebrityById(id, celebrity);
    if (newId is null) return Results.NotFound($"Update by Id:PUT /Celebrities error, Id = {id}");
    if (repository.SaveChanges() <= 0) throw new SaveException("/Celebrities error, SaveChanges() <= 0");
    return Results.Ok(new Celebrity(newId.Value, celebrity.Firstname, celebrity.Surname, celebrity.PhotoPath));
}

app.MapFallback((HttpContext ctx) => Results.NotFound(new { error = $"path {ctx.Request.Path} not supported" }));
app.Map("/Celebrities/Error", (HttpContext ctx) =>
{
    Exception? ex = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;
    return ex switch
    {
        Validation.InvalidCelebrityException => Results.Conflict(ex.Message),
        BadHttpRequestException => Results.BadRequest(ex.Message),
        SaveException => Results.Problem(title: "ASPA005/SaveChanges", detail: ex.Message, instance: app.Environment.EnvironmentName, statusCode: 500),
        AddCelebrityException => Results.Problem(title: "ASPA005/addCelebrity", detail: ex.Message, instance: app.Environment.EnvironmentName, statusCode: 500),
        _ => Results.Problem(title: "ASPA005", detail: ex?.Message ?? "Panic", instance: app.Environment.EnvironmentName, statusCode: 500)
    };
});
app.Run();

public sealed class SaveException(string message) : Exception(message);
public sealed class AddCelebrityException(string message) : Exception(message);
