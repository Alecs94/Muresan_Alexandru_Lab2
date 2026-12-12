using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Muresan_Alexandru_Lab2.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Muresan_Alexandru_Lab2.Pages.BorrowingPages;

public class EditModel : PageModel
{
    private readonly Muresan_Alexandru_Lab2Context _context;

    public EditModel(Muresan_Alexandru_Lab2Context context)
    {
        _context = context;
    }

    [BindProperty]
    public Borrowing Borrowing { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var borrowing = await _context.Borrowing.FirstOrDefaultAsync(m => m.ID == id);
        if (borrowing is null)
        {
            return NotFound();
        }
        Borrowing = borrowing;
        LoadOptions();
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            LoadOptions();
            return Page();
        }

        _context.Attach(Borrowing).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!BorrowingExists(Borrowing.ID))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool BorrowingExists(int id)
    {
        return _context.Borrowing.Any(e => e.ID == id);
    }

    private void LoadOptions()
{
    var books = _context.Book.Select(book => new
    {
        book.ID,
        Label = book.Author == null
            ? book.Title
            : book.Title + " - " + book.Author.LastName + " " + book.Author.FirstName
    });

    ViewData["MemberID"] = new SelectList(_context.Member, "ID", "FullName");
    ViewData["BookID"] = new SelectList(books, "ID", "Label");
}
}
