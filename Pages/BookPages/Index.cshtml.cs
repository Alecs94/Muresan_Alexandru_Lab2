using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Muresan_Alexandru_Lab2.Models;

namespace Muresan_Alexandru_Lab2.Pages.BookPages;

public class IndexModel : PageModel
{
    private readonly Muresan_Alexandru_Lab2Context _context;

    public IndexModel(Muresan_Alexandru_Lab2Context context)
    {
        _context = context;
    }

    public IList<Book> Book { get; set; } = default!;
    public BookData BookD { get; set; }
    public int BookID { get; set; }
    public int CategoryID { get; set; }

    public string TitleSort { get; set; }
    public string AuthorSort { get; set; }

    public string CurrentFilter { get; set; }

    public async Task OnGetAsync(int? id, int? categoryID, string sortOrder, string searchString)
    {
        TitleSort = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
        AuthorSort = sortOrder == "author" ? "author_desc" : "author";
        CurrentFilter = searchString;

        BookD = new BookData
        {
            //se va include Author  conform cu sarcina de la lab 2
            Books = await _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories)
                    .ThenInclude(b => b.Category)
                .AsNoTracking()
                .OrderBy(b => b.Title)
                .ToListAsync()
        };

        if (!string.IsNullOrEmpty(searchString))
        {
            BookD.Books = BookD.Books.Where(s => s.Author.FirstName.Contains(searchString)
                                                || s.Author.LastName.Contains(searchString)
                                                || s.Title.Contains(searchString));
        }

        if (id is not null)
        {
            BookID = id.Value;
            Book book = BookD.Books
                .Single(i => i.ID == id.Value);
            BookD.Categories = book.BookCategories.Select(s => s.Category);
        }

        switch (sortOrder)
        {
            case "title_desc": BookD.Books = BookD.Books.OrderByDescending(s => s.Title); break;
            case "author_desc": BookD.Books = BookD.Books.OrderByDescending(s => s.Author.FullName); break;
            case "author": BookD.Books = BookD.Books.OrderBy(s => s.Author.FullName); break;
            default: BookD.Books = BookD.Books.OrderBy(s => s.Title); break;
        }
    }
}