using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;

public static class CelebritiesErrorHandlerExtensions
{
    public static IApplicationBuilder UseCelebritiesErrorHandler(
        this IApplicationBuilder app,
        string instance
    )
    {
        return app.UseExceptionHandler(errorApp =>
            errorApp.Run(async context =>
            {
                var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;
                var status = error switch
                {
                    FileNotFoundException or NotFoundApiException => StatusCodes.Status404NotFound,
                    ArgumentException => StatusCodes.Status400BadRequest,
                    _ => StatusCodes.Status500InternalServerError,
                };
                context.Response.StatusCode = status;
                context.Response.ContentType = "application/problem+json";
                await JsonSerializer.SerializeAsync(
                    context.Response.Body,
                    new
                    {
                        type = status == 404
                            ? "https://tools.ietf.org/html/rfc7231#section-6.5.4"
                            : "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                        title = status == 404 ? "Not Found"
                        : status == 400 ? "Bad Request"
                        : "Internal Server Error",
                        status,
                        detail = status == 500
                            ? "The request could not be completed."
                            : error?.Message,
                        instance,
                    },
                    new JsonSerializerOptions(JsonSerializerDefaults.Web),
                    context.RequestAborted
                );
            })
        );
    }
}
