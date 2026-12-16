using DAL004;

namespace Validation;

public class InvalidCelebrityException(string message) : Exception($"Value:{message}");

public class SurnameFilter : IEndpointFilter
{
    public static IRepository Repository = null!;

    public ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next
    )
    {
        var celebrity =
            context.GetArgument<Celebrity?>(0)
            ?? throw new ArgumentNullException(
                "celebrity",
                "POST /Celebrities error, Celebrity is null"
            );
        if (celebrity.Surname == null || celebrity.Surname.Length < 2)
            throw new InvalidCelebrityException("POST /Celebrities error, Surname is wrong");
        if (Repository.getCelebritiesBySurname(celebrity.Surname).Length > 0)
            throw new InvalidCelebrityException("POST /Celebrities error, Surname is doubled");
        return next(context);
    }
}

public class PhotoExistFilter : IEndpointFilter
{
    public static IRepository Repository = null!;

    public ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next
    )
    {
        var celebrity = context.GetArgument<Celebrity>(0);
        var photoName = Path.GetFileName(celebrity.PhotoPath) ?? "";
        if (!File.Exists(Path.Combine(Repository.BasePath, photoName)))
            context.HttpContext.Response.Headers["X-Celebrity"] = $"NotFound={photoName}";
        return next(context);
    }
}

public class DeleteFilter : IEndpointFilter
{
    public static IRepository Repository = null!;

    public ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next
    )
    {
        var id = context.GetArgument<int>(0);
        if (Repository.getCelebrityById(id) is null)
            throw new DeleteByIdException($"/Celebrities error, Id = {id}");
        return next(context);
    }
}

public class PutFilter : IEndpointFilter
{
    public static IRepository Repository = null!;

    public ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next
    )
    {
        var id = context.GetArgument<int>(0);
        if (Repository.getCelebrityById(id) is null)
            throw new UpdateByIdException($"/Celebrities error, Id = {id}");
        return next(context);
    }
}
