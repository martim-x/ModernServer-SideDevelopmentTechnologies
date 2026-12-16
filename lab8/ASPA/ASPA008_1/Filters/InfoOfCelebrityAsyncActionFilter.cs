using DAL_Celebrity;
using Microsoft.AspNetCore.Mvc.Filters;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public sealed class InfoOfCelebrityAsyncActionFilter(string infoType = "")
    : Attribute,
        IAsyncActionFilter
{
    public const string Wikipedia = "WIKI";
    public const string Facebook = "FACE";
    private readonly string _infoType = infoType.ToUpperInvariant();

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next
    )
    {
        if (context.ActionArguments.TryGetValue("id", out var value) && value is int id)
        {
            var repository = context.HttpContext.RequestServices.GetService<
                IRepository<Celebrity, Lifeevent>
            >();
            var celebrity = repository?.GetCelebrityById(id);
            if (celebrity is not null)
            {
                if (_infoType.Contains(Wikipedia, StringComparison.Ordinal))
                    context.HttpContext.Items[Wikipedia] = await WikiInfoCelebrity.GetReferences(
                        celebrity.FullName
                    );
                if (_infoType.Contains(Facebook, StringComparison.Ordinal))
                    context.HttpContext.Items[Facebook] = "Info from Face";
            }
        }
        await next();
    }
}
