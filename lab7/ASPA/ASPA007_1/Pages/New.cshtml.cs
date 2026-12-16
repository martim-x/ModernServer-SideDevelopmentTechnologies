using System.ComponentModel.DataAnnotations;
using DAL_Celebrity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Caching.Memory;

[RequestSizeLimit(5 * 1024 * 1024 + 65536)]
public sealed class NewModel(
    IRepository<Celebrity, Lifeevent> repository,
    PhotoSettings photos,
    IMemoryCache pending
) : PageModel
{
    private const int MaxPhotoSize = 5 * 1024 * 1024;

    [BindProperty, Required, StringLength(200)]
    public string FullName { get; set; } = "";

    [BindProperty, Required, RegularExpression("[A-Za-z]{2}")]
    public string Nationality { get; set; } = "";

    [BindProperty]
    public IFormFile? Photo { get; set; }

    public string? Token { get; private set; }
    public PendingPhoto? Preview { get; private set; }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (Photo is null || Photo.Length is <= 0 or > MaxPhotoSize)
            ModelState.AddModelError(nameof(Photo), "Выбери фотографию размером до 5 МБ.");
        if (!ModelState.IsValid || Photo is null)
            return Page();

        using var buffer = new MemoryStream();
        await Photo.CopyToAsync(buffer, cancellationToken);
        var bytes = buffer.ToArray();
        var format = GetImageFormat(bytes);
        if (format is null)
        {
            ModelState.AddModelError(nameof(Photo), "Поддерживаются JPEG и PNG.");
            return Page();
        }

        Preview = new PendingPhoto(
            FullName.Trim(),
            Nationality.ToUpperInvariant(),
            bytes,
            format.Value.Extension,
            format.Value.MediaType
        );
        Token = Guid.NewGuid().ToString("N");
        pending.Set(Token, Preview, TimeSpan.FromMinutes(5));
        return Page();
    }

    public async Task<IActionResult> OnPostConfirmAsync(
        string token,
        CancellationToken cancellationToken
    )
    {
        PendingPhoto? draft;
        lock (pending)
        {
            pending.TryGetValue(token ?? "", out draft);
            if (draft is not null)
                pending.Remove(token!);
        }
        if (draft is null)
            return BadRequest("Предпросмотр истёк или уже подтверждён.");

        var filename = Guid.NewGuid().ToString("N") + draft.Extension;
        var path = Path.Combine(photos.Directory, filename);
        var saved = false;
        try
        {
            await System.IO.File.WriteAllBytesAsync(path, draft.Photo, cancellationToken);
            saved = repository.AddCelebrity(
                new Celebrity
                {
                    FullName = draft.FullName,
                    Nationality = draft.Nationality,
                    ReqPhotoPath = filename,
                }
            );
            if (!saved)
                return StatusCode(500, "Не удалось добавить запись.");

            return RedirectToPage("Index");
        }
        finally
        {
            if (!saved)
                System.IO.File.Delete(path);
        }
    }

    private static (string Extension, string MediaType)? GetImageFormat(ReadOnlySpan<byte> bytes)
    {
        if (bytes.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }))
            return (".jpg", "image/jpeg");
        if (bytes.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }))
            return (".png", "image/png");
        return null;
    }

    public sealed record PendingPhoto(
        string FullName,
        string Nationality,
        byte[] Photo,
        string Extension,
        string MediaType
    );
}
