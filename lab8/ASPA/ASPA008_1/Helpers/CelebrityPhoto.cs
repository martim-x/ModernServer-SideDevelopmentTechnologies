using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Models;

namespace Helpers;

public static class CelebrityPhoto
{
    public static IHtmlContent CelebrityPhotoTag(
        this IHtmlHelper html,
        string? photoName,
        string? alt = null,
        string cssClass = "celebrity-photo"
    )
    {
        var config = html
            .ViewContext.HttpContext.RequestServices.GetRequiredService<
                IOptions<CelebritiesConfig>
            >()
            .Value;
        var contentRoot = html
            .ViewContext.HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>()
            .ContentRootPath;
        var photoRoot = Path.GetFullPath(config.PhotosFolder, contentRoot);
        var fileName = Path.GetFileName(photoName ?? string.Empty);
        var isValidName =
            !string.IsNullOrWhiteSpace(fileName)
            && string.Equals(fileName, photoName, StringComparison.Ordinal);
        var filePath = isValidName ? Path.GetFullPath(fileName, photoRoot) : string.Empty;
        var exists =
            isValidName
            && filePath.StartsWith(
                photoRoot + Path.DirectorySeparatorChar,
                StringComparison.Ordinal
            )
            && File.Exists(filePath);

        var tag = new TagBuilder("img");
        var prefix = html.ViewContext.HttpContext.Request.PathBase.Value ?? string.Empty;
        tag.Attributes["src"] = exists
            ? $"{prefix}{config.PhotosRequestPath.TrimEnd('/')}/{Uri.EscapeDataString(fileName)}"
            : $"{prefix}/images/no-photo.svg";
        tag.Attributes["alt"] = alt ?? string.Empty;
        tag.Attributes["loading"] = "lazy";
        if (!string.IsNullOrWhiteSpace(cssClass))
            tag.AddCssClass(cssClass);
        return tag;
    }
}
