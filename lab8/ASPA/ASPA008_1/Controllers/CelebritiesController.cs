using DAL_Celebrity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Models;

namespace Controllers;

public sealed class CelebritiesController(
    IRepository<Celebrity, Lifeevent> repository,
    CelebrityTitles titles,
    IMemoryCache previews,
    IOptions<CelebritiesConfig> settings,
    IWebHostEnvironment environment
) : Controller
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
        if (celebrity is null)
            return NotFound();
        var wiki = HttpContext.Items.TryGetValue(
            InfoOfCelebrityAsyncActionFilter.Wikipedia,
            out var references
        )
            ? references as IReadOnlyDictionary<string, string>
            : null;
        var facebook = HttpContext.Items.TryGetValue(
            InfoOfCelebrityAsyncActionFilter.Facebook,
            out var face
        )
            ? face as string
            : null;
        ViewData["Title"] = celebrity.FullName;
        return View(
            new CelebrityDetailsViewModel
            {
                Celebrity = celebrity,
                Lifeevents = repository.GetLifeeventsByCelebrityId(id),
                WikiReferences = wiki ?? new Dictionary<string, string>(),
                FacebookInfo = facebook,
            }
        );
    }

    [HttpGet]
    public IActionResult NewHumanForm()
    {
        ViewData["Title"] = "Новая знаменитость";
        return View(new CelebrityFormViewModel());
    }

    private const int MaxPhotoSize = 5 * 1024 * 1024;

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxPhotoSize + 65536)]
    public async Task<IActionResult> Create(
        CelebrityFormViewModel model,
        IFormFile? upload,
        CancellationToken cancellationToken
    )
    {
        if (upload is null || upload.Length is <= 0 or > MaxPhotoSize)
            ModelState.AddModelError(nameof(upload), "Выберите JPEG-фотографию размером до 5 МБ.");
        if (!ModelState.IsValid || upload is null)
            return View("NewHumanForm", model);

        using var buffer = new MemoryStream();
        await upload.CopyToAsync(buffer, cancellationToken);
        var photo = buffer.ToArray();
        if (photo.Length < 3 || photo[0] != 0xff || photo[1] != 0xd8 || photo[2] != 0xff)
        {
            ModelState.AddModelError(nameof(upload), "Фотография должна быть в формате JPEG.");
            return View("NewHumanForm", model);
        }

        // Пп. 6 и 13: до подтверждения данные остаются в черновике, а не в БД или Photos.
        var token = Guid.NewGuid().ToString("N");
        var preview = new CelebrityCreatePreview(
            token,
            model.FullName.Trim(),
            model.Nationality.ToUpperInvariant(),
            photo
        );
        previews.Set(token, preview, TimeSpan.FromMinutes(5));
        return View("ConfirmCreate", preview);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmCreate(
        string? token,
        bool confirm,
        CancellationToken cancellationToken
    )
    {
        CelebrityCreatePreview? preview = null;
        if (token is not null)
        {
            lock (previews)
            {
                if (previews.TryGetValue(token, out preview))
                    previews.Remove(token);
            }
        }
        if (!confirm)
            return RedirectToAction(nameof(Index));
        if (preview is null)
            return BadRequest("Предпросмотр истёк или уже подтверждён.");

        var filename = Guid.NewGuid().ToString("N") + ".jpg";
        var folder = Path.GetFullPath(settings.Value.PhotosFolder, environment.ContentRootPath);
        var path = Path.Combine(folder, filename);
        var celebrity = new Celebrity
        {
            FullName = preview.FullName,
            Nationality = preview.Nationality,
            ReqPhotoPath = filename,
        };

        bool saved = false;
        try
        {
            await System.IO.File.WriteAllBytesAsync(path, preview.Photo, cancellationToken);
            saved = repository.AddCelebrity(celebrity);
            if (!saved)
                return StatusCode(500, "Не удалось сохранить запись.");
        }
        finally
        {
            if (!saved)
                System.IO.File.Delete(path);
        }

        TempData["Notice"] = "Знаменитость добавлена.";
        return RedirectToAction(nameof(Human), new { id = celebrity.Id });
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var celebrity = repository.GetCelebrityById(id);
        if (celebrity is null)
            return NotFound();
        ViewData["Title"] = $"Изменить: {celebrity.FullName}";
        return View(
            new CelebrityFormViewModel
            {
                Id = celebrity.Id,
                FullName = celebrity.FullName,
                Nationality = celebrity.Nationality,
                ReqPhotoPath = celebrity.ReqPhotoPath,
            }
        );
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(CelebrityFormViewModel model)
    {
        if (model.Id is null || model.Id < 1)
            return BadRequest();
        if (!ModelState.IsValid)
            return View("Edit", model);
        var updated = new Celebrity
        {
            Id = model.Id.Value,
            FullName = model.FullName.Trim(),
            Nationality = model.Nationality.ToUpperInvariant(),
            ReqPhotoPath = NormalizePhotoName(model.ReqPhotoPath),
        };
        if (!repository.UpdCelebrity(updated.Id, updated))
            return NotFound();
        TempData["Notice"] = "Изменения сохранены.";
        return RedirectToAction(nameof(Human), new { id = updated.Id });
    }

    [HttpGet]
    public IActionResult DeleteConfirmation(int id)
    {
        var celebrity = repository.GetCelebrityById(id);
        if (celebrity is null)
            return NotFound();
        ViewData["Title"] = "Подтверждение удаления";
        return View("DeleteConfirmation", celebrity);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (!repository.DelCelebrity(id))
            return NotFound();
        TempData["Notice"] = "Запись удалена.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult AllLifeEvents()
    {
        ViewData["Title"] = titles.LifeEvents;
        var celebrities = repository
            .GetAllCelebrities()
            .ToDictionary(item => item.Id, item => item.FullName);
        return View(
            new AllLifeEventsViewModel
            {
                Lifeevents = repository.GetAllLifeevents(),
                CelebritiesById = celebrities,
            }
        );
    }

    [HttpGet]
    public IActionResult LifeEvents(int id)
    {
        var celebrity = repository.GetCelebrityById(id);
        if (celebrity is null)
            return NotFound();
        ViewData["Title"] = $"События: {celebrity.FullName}";
        return View(
            new CelebrityEventsViewModel
            {
                Celebrity = celebrity,
                Lifeevents = repository.GetLifeeventsByCelebrityId(id),
            }
        );
    }

    private static string? NormalizePhotoName(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return null;
        var fileName = Path.GetFileName(path.Trim());
        return string.Equals(fileName, path.Trim(), StringComparison.Ordinal) ? fileName : null;
    }
}
