using System.Globalization;
using Microsoft.AspNetCore.Routing.Constraints;

public class AlphaNameConstraint() : RegexRouteConstraint(@"\A\p{L}{2,12}\z");

public class ByEmailConstraint()
    : RegexRouteConstraint(
        @"\A[A-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[A-Z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[A-Z0-9](?:[A-Z0-9-]*[A-Z0-9])?\.)+by\z"
    );

public class FloatPairConstraint : IRouteConstraint
{
    public bool Match(
        HttpContext? httpContext,
        IRouter? route,
        string routeKey,
        RouteValueDictionary values,
        RouteDirection routeDirection
    ) => values[routeKey] is string pair && TryParse(pair, out _, out _);

    public static bool TryParse(string pair, out float x, out float y)
    {
        // Минус может быть знаком числа или показателя степени: 1e-2-2e-2.
        for (int separator = 1; separator < pair.Length - 1; separator++)
        {
            if (
                pair[separator] == '-'
                && TryReadFloat(pair[..separator], out x)
                && TryReadFloat(pair[(separator + 1)..], out y)
            )
                return true;
        }

        x = y = default;
        return false;
    }

    private static bool TryReadFloat(string text, out float number) =>
        float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number)
        && float.IsFinite(number);
}
