using DAL_Celebrity;
using Microsoft.AspNetCore.Mvc.RazorPages;

public sealed class GalleryModel(IRepository<Celebrity, Lifeevent> repository, PhotoSettings photos)
    : PageModel
{
    public PhotoSettings Photos { get; } = photos;
    public IReadOnlyList<Celebrity> People { get; private set; } = [];

    public void OnGet() => People = repository.GetAllCelebrities();
}
