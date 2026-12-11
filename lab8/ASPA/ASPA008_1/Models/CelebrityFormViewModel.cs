namespace Models;

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

public sealed class CelebrityFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Укажите имя знаменитости.")]
    [StringLength(200, MinimumLength = 2)]
    [Display(Name = "Полное имя")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Выберите код страны.")]
    [RegularExpression("^[A-Za-z]{2}$", ErrorMessage = "Код страны должен содержать две латинские буквы.")]
    [Display(Name = "Гражданство (ISO alpha-2)")]
    public string Nationality { get; set; } = string.Empty;

    [StringLength(260)]
    [Display(Name = "Имя файла фотографии")]
    public string? ReqPhotoPath { get; set; }

    public IReadOnlyList<SelectListItem> CountryCodes { get; set; } = [];
}
