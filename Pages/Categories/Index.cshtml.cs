using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Laslo_Andrei_Lab2.Data;
using Laslo_Andrei_Lab2.Models;
using Laslo_Andrei_Lab2.Models.ViewModels;

namespace Laslo_Andrei_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Laslo_Andrei_Lab2Context _context;

        public IndexModel(Laslo_Andrei_Lab2Context context)
        {
            _context = context;
        }

        public CategoryIndexData CategoryData { get; set; }
        public int CategoryID { get; set; }
        public int BookID { get; set; }

        public async Task OnGetAsync(int? id, int? bookID)
        {
            CategoryData = new CategoryIndexData();

            // Include relațiile BookCategories → Book → Author
            CategoryData.Categories = await _context.Category
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Author)
                .OrderBy(c => c.CategoryName)
                .AsNoTracking()
                .ToListAsync();

            // Când selectăm o categorie, încărcăm cărțile din acea categorie
            if (id != null)
            {
                CategoryID = id.Value;
                Category category = CategoryData.Categories
                    .Where(c => c.ID == id.Value)
                    .Single();
                CategoryData.Books = category.BookCategories.Select(bc => bc.Book);
            }
        }
    }
}
