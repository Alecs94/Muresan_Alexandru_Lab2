using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Muresan_Alexandru_Lab2.Models;
using Muresan_Alexandru_Lab2.Models.ViewModels;

namespace Muresan_Alexandru_Lab2.Pages_PublisherPages
{
    public class IndexModel : PageModel
    {
        private readonly Muresan_Alexandru_Lab2Context _context;

        public IndexModel(Muresan_Alexandru_Lab2Context context)
        {
            _context = context;
        }

        public IList<Publisher> Publisher { get; set; } = default!;

        public PublisherIndexData PublisherData { get; set; }

        public int PublisherID { get; set; }

        public int BookID { get; set; }

        public async Task OnGetAsync(int? id, int? bookID)
        {
            PublisherData = new PublisherIndexData 
            { 
                Publishers = await _context.Publisher
                    .Include(i => i.Books)
                        .ThenInclude(c => c.Author)
                    .OrderBy(i => i.PublisherName)
                    .ToListAsync()
            };
            
            if (id != null) 
            { 
                PublisherID = id.Value;
                Publisher publisher = PublisherData.Publishers.Single(i => i.ID == id.Value);
                PublisherData.Books = publisher.Books;
            }
        }
    }
}