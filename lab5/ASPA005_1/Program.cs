using CelebrityExceptions;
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

// ---

app.MapGet("/Celebrities", () => repository.getAllCelebrities());

// МОЕЕ

var test = app.MapGet(
    "/test0",
    () =>
    {
        Console.WriteLine("test controller");
    }
);

test.AddEndpointFilter(
    (context, next) =>
    {
        Console.WriteLine("filter1 entered");
        var res = next(context);
        Console.WriteLine("filter1 finished");
        return res;
    }
);

test.AddEndpointFilter(
    (context, next) =>
    {
        Console.WriteLine("filter2 entered");
        var res = next(context);
        Console.WriteLine("filter2 finished");
        return res;
    }
);

var test2 = app.MapGet(
    "/test1",
    () =>
    {
        Console.WriteLine("test controller");
    }
);

test2.AddEndpointFilter(
    (context, next) =>
    {
        Console.WriteLine("filter1 entered");
        Console.WriteLine("filter1 finished");
        return next(context);
    }
);

test2.AddEndpointFilter(
    (context, next) =>
    {
        Console.WriteLine("filter2 entered");
        Console.WriteLine("filter2 finished");
        return next(context);
    }
);

// ---

app.MapGet(
    "/Celebrities/{id:int}",
    (int id) =>
        repository.getCelebrityById(id)
        ?? throw new FoundByIdException($"/Celebrities, Celebrity Id = {id}")
);

var endpoint = app.MapPost(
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

// ---

endpoint.AddEndpointFilter(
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

endpoint.AddEndpointFilter(
    (context, next) =>
    {
        var celebrity = context.GetArgument<Celebrity>(0);
        if (repository.hasSurname(celebrity.Surname))
            throw new InvalidCelebrityException("POST /Celebrities error, Surname is doubled");
        return next(context);
    }
);

endpoint.AddEndpointFilter(
    (context, next) =>
    {
        var celebrity = context.GetArgument<Celebrity>(0);
        var photoName = Path.GetFileName(celebrity.PhotoPath) ?? "";
        if (!File.Exists(Path.Combine(repository.BasePath, photoName)))
            context.HttpContext.Response.Headers["X-Celebrity"] = $"NotFound={photoName}";
        return next(context);
    }
);

// ---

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
        throw new SaveException("/Celebrities error, no changes saved");
}
