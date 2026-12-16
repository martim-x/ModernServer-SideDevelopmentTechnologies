using DAL_Celebrity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public sealed class PhotoModel(IRepository<Celebrity, Lifeevent> repository, PhotoSettings photos)
    : PageModel
{
    public PhotoSettings Photos { get; } = photos;
    public Celebrity Person { get; private set; } = null!;

    public IActionResult OnGet(int id)
    {
        var person = repository.GetCelebrityById(id);
        if (person is null)
            return NotFound();

        Person = person;
        return Page();
    }
}
