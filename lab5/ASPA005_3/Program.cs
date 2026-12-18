using System.Globalization;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder();
builder.Services.Configure<RouteOptions>(options =>
    options.ConstraintMap["floatPair"] = typeof(FloatPairConstraint)
);

var app = builder.Build();
app.UseExceptionHandler("/Error");

static IResult Answer(HttpContext ctx, object x, object? y = null)
{
    string? path = ctx.Request.Path.Value;
    return y == null
        ? Results.Ok(new { path, x })
        : Results.Ok(
            new
            {
                path,
                x,
                y,
            }
        );
}

// ---

app.MapGet("/A/{x:int:max(100)}", (HttpContext ctx, int x) => Answer(ctx, x));
app.MapPost("/A/{x:int:range(0,100)}", (HttpContext ctx, int x) => Answer(ctx, x));
app.MapPut(
    "/A/{x:int:min(1)}/{y:int:min(1)}",
    (HttpContext ctx, int x, int y) => Answer(ctx, x, y)
);
app.MapDelete(
    "/A/{x:int:min(1)}-{y:int:range(1,100)}",
    (HttpContext ctx, int x, int y) => Answer(ctx, x, y)
);

// ---

app.MapGet("/B/{x:float}", (HttpContext ctx, float x) => Answer(ctx, x));
app.MapPost("/B/{x:float}/{y:float}", (HttpContext ctx, float x, float y) => Answer(ctx, x, y));
app.MapDelete("/B/{pair:floatPair}", (HttpContext ctx, string pair) =>
{
    FloatPairConstraint.TryParse(pair, out float x, out float y);
    return Answer(ctx, x, y);
});

// ---

app.MapGet("/C/{x:bool}", (HttpContext ctx, bool x) => Answer(ctx, x));
app.MapPost("/C/{x:bool},{y:bool}", (HttpContext ctx, bool x, bool y) => Answer(ctx, x, y));

// ---

app.MapGet("/D/{x:datetime}", (HttpContext ctx, DateTime x) => Answer(ctx, x));
app.MapPost(
    "/D/{x:datetime}|{y:datetime}",
    (HttpContext ctx, DateTime x, DateTime y) => Answer(ctx, x, y)
);

// ---

app.MapGet("/E/12-{x:required}", (HttpContext ctx, string x) => Answer(ctx, x));
app.MapPut("/E/{x:alpha:length(2,12)}", (HttpContext ctx, string x) => Answer(ctx, x));

app.MapPut(
    @"/F/{x:regex(^[a-z0-9._%+-]+@[a-z0-9-]+(\.[a-z0-9-]+)*\.by$)}",
    (HttpContext ctx, string x) => Answer(ctx, x)
);

app.MapFallback(
    (HttpContext ctx) =>
        Results.NotFound(new { message = $"path {ctx.Request.Path} not supported" })
);

app.Map(
    "/Error",
    (HttpContext ctx) =>
        Results.Json(
            new { message = ctx.Features.Get<IExceptionHandlerFeature>()?.Error.Message },
            statusCode: 500
        )
);

app.Run();

public class FloatPairConstraint : IRouteConstraint
{
    public bool Match(
        HttpContext? httpContext,
        IRouter? route,
        string routeKey,
        RouteValueDictionary values,
        RouteDirection routeDirection
    ) => TryParse(values[routeKey]?.ToString() ?? "", out _, out _);

    public static bool TryParse(string pair, out float x, out float y)
    {
        x = y = 0;
        // Пропускаем знак первого числа и минус в показателе степени (1e-2).
        for (int i = 1; i < pair.Length; i++)
        {
            if (pair[i] != '-' || pair[i - 1] == 'e' || pair[i - 1] == 'E')
                continue;

            return float.TryParse(pair[..i], NumberStyles.Float, CultureInfo.InvariantCulture, out x)
                && float.TryParse(pair[(i + 1)..], NumberStyles.Float, CultureInfo.InvariantCulture, out y)
                && float.IsFinite(x) && float.IsFinite(y);
        }
        return false;
    }
}
