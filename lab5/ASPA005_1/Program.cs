using DAL004;
using Microsoft.AspNetCore.Diagnostics;

var app = WebApplication.CreateBuilder().Build();
using var repository = Repository.Create(Path.Combine(AppContext.BaseDirectory, "Celebrities"));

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

var add = app.MapPost(
    "/Celebrities",
    (Celebrity? celebrity) =>
    {
        ArgumentNullException.ThrowIfNull(celebrity);
        int id =
            repository.addCelebrity(celebrity)
            ?? throw new AddCelebrityException("/Celebrities error, id == null");
        Save();
        return celebrity with { Id = id };
    }
);

add.AddEndpointFilter(
    (context, next) =>
    {
        var celebrity =
            context.GetArgument<Celebrity?>(0)
            ?? throw new ArgumentNullException(
                "celebrity",
                "POST /Celebrities error, Celebrity is null"
            );
        if (celebrity.Surname == null || celebrity.Surname.Length < 2)
            throw new InvalidCelebrityException("POST /Celebrities error, Surname is wrong");
        return next(context);
    }
);

add.AddEndpointFilter(
    (context, next) =>
    {
        var celebrity = context.GetArgument<Celebrity>(0);
        if (repository.getCelebritiesBySurname(celebrity.Surname).Length > 0)
            throw new InvalidCelebrityException("POST /Celebrities error, Surname is doubled");
        return next(context);
    }
);

add.AddEndpointFilter(
    (context, next) =>
    {
        var celebrity = context.GetArgument<Celebrity>(0);
        var photoName = Path.GetFileName(celebrity.PhotoPath) ?? "";
        if (!File.Exists(Path.Combine(repository.BasePath, photoName)))
            context.HttpContext.Response.Headers["X-Celebrity"] = $"NotFound={photoName}";
        return next(context);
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
        throw new SaveException("/Celebrities error, SaveChanges() <= 0");
}

IResult Problem(string title, string detail) =>
    Results.Problem(
        title: title,
        detail: detail,
        instance: app.Environment.EnvironmentName,
        statusCode: 500
    );
