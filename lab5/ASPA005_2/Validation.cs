using DAL004;

namespace Validation;

public sealed class InvalidCelebrityException(string message) : Exception($"Value:{message}");

public sealed class SurnameFilter : IEndpointFilter
{
    public static IRepository Repository = null!;

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var celebrity = context.GetArgument<Celebrity?>(0)
            ?? throw new ArgumentNullException("celebrity", "POST /Celebrities error, Celebrity is null");
        if (celebrity.Surname is null || celebrity.Surname.Length < 2)
            throw new InvalidCelebrityException("POST /Celebrities error, Surname is wrong");
        if (Repository.getCelebritiesBySurname(celebrity.Surname).Length > 0)
            throw new InvalidCelebrityException("POST /Celebrities error, Surname is doubled");
        return await next(context);
    }
}

public sealed class PhotoExistFilter : IEndpointFilter
{
    public static IRepository Repository = null!;

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var celebrity = context.GetArgument<Celebrity?>(0)
            ?? throw new ArgumentNullException("celebrity", "POST /Celebrities error, Celebrity is null");
        var photoName = Path.GetFileName(celebrity.PhotoPath);
        if (string.IsNullOrEmpty(photoName) || !File.Exists(Path.Combine(Repository.BasePath, photoName)))
            context.HttpContext.Response.Headers["X-Celebrity"] = $"NotFound={photoName}";
        return await next(context);
    }
}

public sealed class DeleteFilter : IEndpointFilter
{
    public static IRepository Repository = null!;

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var id = context.GetArgument<int>(0);
        if (Repository.getCelebrityById(id) is null)
            return Results.NotFound($"Delete by Id:DELETE /Celebrities error, Id = {id}");
        return await next(context);
    }
}

public sealed class PutFilter : IEndpointFilter
{
    public static IRepository Repository = null!;

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var id = context.GetArgument<int>(0);
        if (Repository.getCelebrityById(id) is null)
            return Results.NotFound($"Update by Id:PUT /Celebrities error, Id = {id}");
        return await next(context);
    }
}
