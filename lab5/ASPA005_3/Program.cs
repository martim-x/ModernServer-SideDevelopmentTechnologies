using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<RouteOptions>(options =>
{
    options.ConstraintMap["alphaName"] = typeof(AlphaNameConstraint);
    options.ConstraintMap["byEmail"] = typeof(ByEmailConstraint);
    options.ConstraintMap["floatPair"] = typeof(FloatPairConstraint);
});
var app = builder.Build();
app.UseExceptionHandler("/Error");

// A: integers and numeric bounds are checked by route constraints.
app.MapGet("/A/{x:int:max(100)}", (HttpContext ctx, int x) => Results.Ok(new { path = ctx.Request.Path.Value, x }));
app.MapPost("/A/{x:int:min(0):max(100)}", (HttpContext ctx, int x) => Results.Ok(new { path = ctx.Request.Path.Value, x }));
app.MapPut("/A/{x:int:min(1)}/{y:int:min(1)}", (HttpContext ctx, int x, int y) => Results.Ok(new { path = ctx.Request.Path.Value, x, y }));
app.MapDelete("/A/{x:int:min(1)}-{y:int:min(1):max(100)}", (HttpContext ctx, int x, int y) => Results.Ok(new { path = ctx.Request.Path.Value, x, y }));

// B: invariant-culture floating-point route constraints.
app.MapGet("/B/{x:float}", (HttpContext ctx, float x) => Results.Ok(new { path = ctx.Request.Path.Value, x }));
app.MapPost("/B/{x:float}/{y:float}", (HttpContext ctx, float x, float y) => Results.Ok(new { path = ctx.Request.Path.Value, x, y }));
// Прежний шаблон не различал разделитель и минус перед отрицательным y:
// app.MapDelete("/B/{x:float}-{y:float}", (HttpContext ctx, float x, float y) => Results.Ok(new { path = ctx.Request.Path.Value, x, y }));
app.MapDelete("/B/{pair:floatPair}", (HttpContext ctx, string pair) =>
{
    FloatPairConstraint.TryParse(pair, out float x, out float y);
    return Results.Ok(new { path = ctx.Request.Path.Value, x, y });
});

// C: boolean route constraint.
app.MapGet("/C/{x:bool}", (HttpContext ctx, bool x) => Results.Ok(new { path = ctx.Request.Path.Value, x }));
app.MapPost("/C/{x:bool},{y:bool}", (HttpContext ctx, bool x, bool y) => Results.Ok(new { path = ctx.Request.Path.Value, x, y }));

// D: date/time route constraint, represented as an invariant date in the path.
app.MapGet("/D/{x:datetime}", (HttpContext ctx, DateTime x) => Results.Ok(new { path = ctx.Request.Path.Value, x }));
app.MapPost("/D/{x:datetime}|{y:datetime}", (HttpContext ctx, DateTime x, DateTime y) => Results.Ok(new { path = ctx.Request.Path.Value, x, y }));

// E/F: custom constraints express the assignment's alphabetic-name and .by-email rules.
app.MapGet("/E/12-{x:required}", (HttpContext ctx, string x) => Results.Ok(new { path = ctx.Request.Path.Value, x }));
app.MapPut("/E/{x:alphaName}", (HttpContext ctx, string x) => Results.Ok(new { path = ctx.Request.Path.Value, x }));
// П. 19: в примере указан GET, но таблица п. 18 требует PUT.
// app.MapGet("/F/{x:byEmail}", (HttpContext ctx, string x) => Results.Ok(new { path = ctx.Request.Path.Value, x }));
app.MapPut("/F/{x:byEmail}", (HttpContext ctx, string x) => Results.Ok(new { path = ctx.Request.Path.Value, x }));

app.MapFallback((HttpContext ctx) => Results.NotFound(new { message = $"path {ctx.Request.Path} not supported" }));
app.Map("/Error", (HttpContext ctx) => Results.Json(
    new { message = ctx.Features.Get<IExceptionHandlerFeature>()?.Error.Message },
    statusCode: StatusCodes.Status500InternalServerError));
app.Run();

public sealed class AlphaNameConstraint : IRouteConstraint
{
    private static readonly Regex Pattern = new(@"\A\p{L}{2,12}\z", RegexOptions.CultureInvariant | RegexOptions.Compiled);
    public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection) =>
        values.TryGetValue(routeKey, out var value) && value is not null && Pattern.IsMatch(Convert.ToString(value, CultureInfo.InvariantCulture) ?? "");
}

public sealed class ByEmailConstraint : IRouteConstraint
{
    private static readonly Regex Pattern = new(
        @"\A[A-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[A-Z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[A-Z0-9](?:[A-Z0-9-]*[A-Z0-9])?\.)+by\z",
        RegexOptions.CultureInvariant | RegexOptions.Compiled | RegexOptions.IgnoreCase);
    public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection) =>
        values.TryGetValue(routeKey, out var value) && value is not null && Pattern.IsMatch(Convert.ToString(value, CultureInfo.InvariantCulture) ?? "");
}


public sealed class FloatPairConstraint : IRouteConstraint
{
    public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection) =>
        values.TryGetValue(routeKey, out var value) && value is string pair && TryParse(pair, out _, out _);

    public static bool TryParse(string pair, out float x, out float y)
    {
        for (int separator = 1; separator < pair.Length - 1; separator++)
        {
            if (pair[separator] == '-'
                && float.TryParse(pair.AsSpan(0, separator), NumberStyles.Float, CultureInfo.InvariantCulture, out x)
                && float.TryParse(pair.AsSpan(separator + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out y)
                && float.IsFinite(x) && float.IsFinite(y))
                return true;
        }

        x = y = default;
        return false;
    }
}
