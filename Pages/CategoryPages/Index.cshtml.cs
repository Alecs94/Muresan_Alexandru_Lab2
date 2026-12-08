using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Muresan_Alexandru_Lab2.Models;

namespace Muresan_Alexandru_Lab2.Pages.CategoryPages;

public class IndexModel : PageModel
{
    private readonly Muresan_Alexandru_Lab2Context _context;

    public IndexModel(Muresan_Alexandru_Lab2Context context)
    {
        _context = context;
    }

    public IList<Category> Category { get; set; } = default!;
    public IList<Book> Books { get; set; } = [];
    public int? SelectedCategoryId { get; set; }

    public async Task OnGetAsync(int? id)
    {
        Category = await _context.Category.ToListAsync();

        SelectedCategoryId = id;

        Books = await _context.Book
            .Where(book => book.BookCategories.Any(link => link.CategoryID == id))
            .Include(book => book.Author)
            .ToListAsync();
    }
}
