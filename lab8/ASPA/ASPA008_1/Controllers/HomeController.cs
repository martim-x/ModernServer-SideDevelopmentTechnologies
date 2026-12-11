using Microsoft.AspNetCore.Mvc;

namespace Controllers;

public sealed class HomeController : Controller
{
    [Route("Home/Error")]
    public IActionResult Error() => View();
}
