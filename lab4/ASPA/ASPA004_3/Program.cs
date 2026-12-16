using DAL004;
using Microsoft.AspNetCore.Diagnostics;

var app = WebApplication.CreateBuilder().Build();
using var repository = Repository.Create("Celebrities");

app.UseExceptionHandler("/Celebrities/Error");

if (app.Environment.IsDevelopment())
    app.MapPost("/test/reset", () => repository.Reset());

app.MapGet("/Celebrities", () => repository.getAllCelebrities());

app.MapGet(
    "/Celebrities/{id:int}",
    (int id) =>
        repository.getCelebrityById(id)
        ?? throw new FoundByIdException($"/Celebrities, Celebrity Id = {id}")
);

app.MapPost(
    "/Celebrities",
    (Celebrity celebrity) =>
    {
        int id =
            repository.addCelebrity(celebrity)
            ?? throw new AddCelebrityException("/Celebrities error, id == null");
        Save();
        return celebrity with { Id = id };
    }
);

app.MapDelete(
    "/Celebrities/{id:int}",
    (int id) =>
    {
        if (!repository.delCelebrityById(id))
            throw new DeleteByIdException($"/Celebrities error, Id = {id}");
        Save();
        return Results.Json($"Celebrity with Id = {id} deleted");
    }
);

app.MapPut(
    "/Celebrities/{id:int}",
    (int id, Celebrity celebrity) =>
    {
        int newId =
            repository.updCelebrityById(id, celebrity)
            ?? throw new UpdateByIdException($"/Celebrities error, Id = {id}");
        Save();
        return celebrity with { Id = newId };
    }
);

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
            BadHttpRequestException => Results.BadRequest(error.Message),
            SaveException => Problem("ASPA004/SaveChanges", error.Message),
            AddCelebrityException => Problem("ASPA004/addCelebrity", error.Message),
            FileNotFoundException => Problem("ASPA004", error.Message),
            _ => Problem("ASPA004", "Panic"),
        };
    }
);

app.Run();

void Save()
{
    if (repository.SaveChanges() <= 0)
        throw new SaveException("/Celebrities error, SaveChanges() <= 0");
}

IResult Problem(string title, string detail) =>
    Results.Problem(
        title: title,
        detail: detail,
        instance: app.Environment.EnvironmentName,
        statusCode: 500
    );
