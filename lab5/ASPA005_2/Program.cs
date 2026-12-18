using CelebrityExceptions;
using CelebrityFilters;
using DAL005;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder();
var app = builder.Build();

IResult Problem(string title, string detail) =>
    Results.Problem(
        title: title,
        detail: detail,
        instance: app.Environment.EnvironmentName,
        statusCode: 500
    );

using var repository = Repository.Create(Path.Combine(AppContext.BaseDirectory, "Celebrities"));

app.UseExceptionHandler("/Celebrities/Error");

if (app.Environment.IsDevelopment())
    app.MapPost("/test/reset", () => repository.Reset());

// --- Все фильтры работают с тем же репозиторием, что и обработчики.
SurnameFilter.Repository = repository;
PhotoExistFilter.Repository = repository;
DeleteFilter.Repository = repository;
PutFilter.Repository = repository;

// ---

var celebrityGroup = app.MapGroup("/Celebrities");
celebrityGroup.MapGet("", () => repository.getAllCelebrities());

celebrityGroup.MapGet(
    "/{id:int}",
    (int id) =>
        repository.getCelebrityById(id)
        ?? throw new FoundByIdException($"/Celebrities, Celebrity Id = {id}")
);

celebrityGroup
    .MapPost(
        "",
        (Celebrity? celebrity) =>
        {
            ArgumentNullException.ThrowIfNull(celebrity);
            int id =
                repository.addCelebrity(celebrity)
                ?? throw new AddCelebrityException("/Celebrities error, id == null");
            Save();
            return celebrity with { Id = id };
        }
    )
    .AddEndpointFilter<SurnameFilter>()
    .AddEndpointFilter<PhotoExistFilter>();

celebrityGroup
    .MapDelete(
        "/{id:int}",
        (int id) =>
        {
            if (!repository.delCelebrityById(id))
                throw new DeleteByIdException($"/Celebrities error, Id = {id}");
            Save();
            return Results.Json($"Celebrity with Id = {id} deleted");
        }
    )
    .AddEndpointFilter<DeleteFilter>();

celebrityGroup
    .MapPut(
        "/{id:int}",
        (int id, Celebrity celebrity) =>
        {
            int newId =
                repository.updCelebrityById(id, celebrity)
                ?? throw new UpdateByIdException($"/Celebrities error, Id = {id}");
            Save();
            return celebrity with { Id = newId };
        }
    )
    .AddEndpointFilter<PutFilter>();

// ---

app.MapFallback(
    (HttpContext ctx) => Results.NotFound(new { error = $"path {ctx.Request.Path} not supported" })
);

app.Map(
    "/Celebrities/Error",
    IResult (HttpContext ctx) =>
    {
        var error = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;
        return error switch
        {
            FoundByIdException or DeleteByIdException or UpdateByIdException => Results.NotFound(
                error.Message
            ),
            InvalidCelebrityException => Results.Conflict(error.Message),
            BadHttpRequestException => Results.BadRequest(error.Message),
            SaveException => Problem("ASPA005/SaveChanges", error.Message),
            AddCelebrityException => Problem("ASPA005/addCelebrity", error.Message),
            ArgumentNullException => Problem("ASPA005", error.Message),
            FileNotFoundException => Problem("ASPA005", error.Message),
            _ => Problem("ASPA005", "Panic"),
        };
    }
);

app.Run();

void Save()
{
    if (repository.SaveChanges() <= 0)
        throw new SaveException("/Celebrities error, no changes saved");
}
