using DAL_Celebrity;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace Controllers;

public sealed class CelebritiesController(
    IRepository<Celebrity, Lifeevent> repository,
    CountryCodes countryCodes,
    CelebrityTitles titles) : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = titles.Home;
        return View(repository.GetAllCelebrities());
    }

    [InfoOfCelebrityAsyncActionFilter("WIKI FACEBOOK")]
    public IActionResult Human(int id)
    {
        var celebrity = repository.GetCelebrityById(id);
        if (celebrity is null) return NotFound();
        var wiki = HttpContext.Items.TryGetValue(InfoOfCelebrityAsyncActionFilter.Wikipedia, out var references)
            ? references as IReadOnlyDictionary<string, string>
            : null;
        var facebook = HttpContext.Items.TryGetValue(InfoOfCelebrityAsyncActionFilter.Facebook, out var face)
            ? face as string
            : null;
        ViewData["Title"] = celebrity.FullName;
        return View(new CelebrityDetailsViewModel
        {
            Celebrity = celebrity,
            Lifeevents = repository.GetLifeeventsByCelebrityId(id),
            WikiReferences = wiki ?? new Dictionary<string, string>(),
            FacebookInfo = facebook,
        });
    }

    [HttpGet]
    public IActionResult NewHumanForm()
    {
        ViewData["Title"] = "Новая знаменитость";
        return View(new CelebrityFormViewModel { CountryCodes = countryCodes.AsSelectList() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CelebrityFormViewModel model)
    {
        ViewData["Title"] = "Подтверждение добавления";
        if (!ModelState.IsValid)
        {
            model.CountryCodes = countryCodes.AsSelectList(model.Nationality);
            return View("NewHumanForm", model);
        }
        model.CountryCodes = countryCodes.AsSelectList(model.Nationality);
        return View("ConfirmCreate", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ConfirmCreate(CelebrityFormViewModel model, bool confirm)
    {
        if (!confirm) return RedirectToAction(nameof(Index));
        if (!ModelState.IsValid)
        {
            model.CountryCodes = countryCodes.AsSelectList(model.Nationality);
            return View("NewHumanForm", model);
        }

        var celebrity = new Celebrity
        {
            FullName = model.FullName.Trim(),
            Nationality = model.Nationality.ToUpperInvariant(),
            ReqPhotoPath = NormalizePhotoName(model.ReqPhotoPath),
        };
        if (!repository.AddCelebrity(celebrity))
        {
            ModelState.AddModelError(string.Empty, "Не удалось сохранить запись.");
            model.CountryCodes = countryCodes.AsSelectList(model.Nationality);
            return View("NewHumanForm", model);
        }
        TempData["Notice"] = "Знаменитость добавлена.";
        return RedirectToAction(nameof(Human), new { id = celebrity.Id });
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var celebrity = repository.GetCelebrityById(id);
        if (celebrity is null) return NotFound();
        ViewData["Title"] = $"Изменить: {celebrity.FullName}";
        return View(new CelebrityFormViewModel
        {
            Id = celebrity.Id,
            FullName = celebrity.FullName,
            Nationality = celebrity.Nationality,
            ReqPhotoPath = celebrity.ReqPhotoPath,
            CountryCodes = countryCodes.AsSelectList(celebrity.Nationality),
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(CelebrityFormViewModel model)
    {
        if (model.Id is null || model.Id < 1) return BadRequest();
        if (!ModelState.IsValid)
        {
            model.CountryCodes = countryCodes.AsSelectList(model.Nationality);
            return View("Edit", model);
        }
        var updated = new Celebrity
        {
            Id = model.Id.Value,
            FullName = model.FullName.Trim(),
            Nationality = model.Nationality.ToUpperInvariant(),
            ReqPhotoPath = NormalizePhotoName(model.ReqPhotoPath),
        };
        if (!repository.UpdCelebrity(updated.Id, updated)) return NotFound();
        TempData["Notice"] = "Изменения сохранены.";
        return RedirectToAction(nameof(Human), new { id = updated.Id });
    }

    [HttpGet]
    public IActionResult DeleteConfirmation(int id)
    {
        var celebrity = repository.GetCelebrityById(id);
        if (celebrity is null) return NotFound();
        ViewData["Title"] = "Подтверждение удаления";
        return View("DeleteConfirmation", celebrity);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (!repository.DelCelebrity(id)) return NotFound();
        TempData["Notice"] = "Запись удалена.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult AllLifeEvents()
    {
        ViewData["Title"] = titles.LifeEvents;
        var celebrities = repository.GetAllCelebrities().ToDictionary(item => item.Id, item => item.FullName);
        return View(new AllLifeEventsViewModel
        {
            Lifeevents = repository.GetAllLifeevents(),
            CelebritiesById = celebrities,
        });
    }

    [HttpGet]
    public IActionResult LifeEvents(int id)
    {
        var celebrity = repository.GetCelebrityById(id);
        if (celebrity is null) return NotFound();
        ViewData["Title"] = $"События: {celebrity.FullName}";
        return View(new CelebrityEventsViewModel
        {
            Celebrity = celebrity,
            Lifeevents = repository.GetLifeeventsByCelebrityId(id),
        });
    }

    private static string? NormalizePhotoName(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;
        var fileName = Path.GetFileName(path.Trim());
        return string.Equals(fileName, path.Trim(), StringComparison.Ordinal) ? fileName : null;
    }
}
