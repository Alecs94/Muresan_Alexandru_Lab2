using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Muresan_Alexandru_Lab2.Models;

namespace Muresan_Alexandru_Lab2.Pages.BorrowingPages;

public class CreateModel : PageModel
{
    private readonly Muresan_Alexandru_Lab2Context _context;

    public CreateModel(Muresan_Alexandru_Lab2Context context)
    {
        _context = context;
    }

    [BindProperty]
    public Borrowing Borrowing { get; set; } = default!;

    public IActionResult OnGet()
    {
        var bookList = _context.Book
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .Select(x => new { 
                x.ID,
                BookFullName = $"{x.Title} - {x.Author.FullName}, {x.Publisher.PublisherName}"
            });
        
        ViewData["BookID"] = new SelectList(bookList, "ID", "BookFullName");
        ViewData["MemberID"] = new SelectList(_context.Member, "ID", "FullName");
        
        return Page();
    }
    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Borrowing.Add(Borrowing);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}