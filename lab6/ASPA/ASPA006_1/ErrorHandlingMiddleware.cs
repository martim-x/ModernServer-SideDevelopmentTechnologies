using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;

public sealed class ErrorHandlingMiddleware(
    RequestDelegate next,
    ILogger<ErrorHandlingMiddleware> logger
)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Request failed: {Method} {Path}",
                context.Request.Method,
                context.Request.Path
            );
            if (context.Response.HasStarted)
                throw;

            var error = exception switch
            {
                NotFoundApiException missing => new ApiProblem(
                    "https://tools.ietf.org/html/rfc7231#section-6.5.4",
                    "Not Found",
                    404,
                    missing.Message,
                    "ANC25"
                ),
                ArgumentException invalid => new ApiProblem(
                    "https://tools.ietf.org/html/rfc7231#section-6.5.1",
                    "Bad Request",
                    400,
                    invalid.Message,
                    "ANC25"
                ),
                _ => new ApiProblem(
                    "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                    "Internal Server Error",
                    500,
                    "The request could not be completed.",
                    "ANC25"
                ),
            };

            context.Response.Clear();
            context.Response.StatusCode = error.Status;
            context.Response.ContentType = "application/problem+json";
            await JsonSerializer.SerializeAsync(
                context.Response.Body,
                error,
                JsonOptions,
                context.RequestAborted
            );
        }
    }

    private sealed record ApiProblem(
        string Type,
        string Title,
        int Status,
        string Detail,
        string Instance
    );
}
