using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder();
builder.Services.Configure<RouteOptions>(options =>
{
    options.ConstraintMap["alphaName"] = typeof(AlphaNameConstraint);
    options.ConstraintMap["byEmail"] = typeof(ByEmailConstraint);
    options.ConstraintMap["floatPair"] = typeof(FloatPairConstraint);
});
var app = builder.Build();
app.UseExceptionHandler("/Error");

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

app.MapGet("/B/{x:float}", (HttpContext ctx, float x) => Answer(ctx, x));
app.MapPost("/B/{x:float}/{y:float}", (HttpContext ctx, float x, float y) => Answer(ctx, x, y));

app.MapDelete(
    "/B/{pair:floatPair}",
    (HttpContext ctx, string pair) =>
    {
        FloatPairConstraint.TryParse(pair, out float x, out float y);
        return Answer(ctx, x, y);
    }
);

app.MapGet("/C/{x:bool}", (HttpContext ctx, bool x) => Answer(ctx, x));
app.MapPost("/C/{x:bool},{y:bool}", (HttpContext ctx, bool x, bool y) => Answer(ctx, x, y));

app.MapGet("/D/{x:datetime}", (HttpContext ctx, DateTime x) => Answer(ctx, x));
app.MapPost(
    "/D/{x:datetime}|{y:datetime}",
    (HttpContext ctx, DateTime x, DateTime y) => Answer(ctx, x, y)
);

app.MapGet("/E/12-{x:required}", (HttpContext ctx, string x) => Answer(ctx, x));
app.MapPut("/E/{x:alphaName}", (HttpContext ctx, string x) => Answer(ctx, x));

app.MapPut("/F/{x:byEmail}", (HttpContext ctx, string x) => Answer(ctx, x));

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
