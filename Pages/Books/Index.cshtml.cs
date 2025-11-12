using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Laslo_Andrei_Lab2.Data;
using Laslo_Andrei_Lab2.Models;

namespace Laslo_Andrei_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Laslo_Andrei_Lab2Context _context;

        public IndexModel(Laslo_Andrei_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = default!;
        public BookData BookD { get; set; } = default!;
        public int BookID { get; set; }
        public int CategoryID { get; set; }

        public string TitleSort { get; set; } = string.Empty;
        public string AuthorSort { get; set; } = string.Empty;
        public string CurrentFilter { get; set; } = string.Empty; // 🔍 Nou pentru căutare

        public async Task OnGetAsync(int? id, int? categoryID, string sortOrder, string searchString)
        {
            BookD = new BookData();

            // Sortare
            TitleSort = String.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            AuthorSort = sortOrder == "author" ? "author_desc" : "author";

            CurrentFilter = searchString; // salvăm filtrul curent pentru afișare în view

            // Interogare de bază
            var booksIQ = _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories)
                    .ThenInclude(b => b.Category)
                .AsNoTracking();

            // 🔍 Filtrare după titlu sau autor
            if (!String.IsNullOrEmpty(searchString))
            {
                booksIQ = booksIQ.Where(s =>
                    s.Title.Contains(searchString) ||
                    s.Author.FirstName.Contains(searchString) ||
                    s.Author.LastName.Contains(searchString));
            }

            // Obținem lista
            var books = await booksIQ.ToListAsync();

            // Sortare finală
            switch (sortOrder)
            {
                case "title_desc":
                    books = books.OrderByDescending(s => s.Title).ToList();
                    break;
                case "author_desc":
                    books = books.OrderByDescending(s => s.Author.FullName).ToList();
                    break;
                case "author":
                    books = books.OrderBy(s => s.Author.FullName).ToList();
                    break;
                default:
                    books = books.OrderBy(s => s.Title).ToList();
                    break;
            }

            BookD.Books = books;

            // Selectarea unei cărți
            if (id != null)
            {
                BookID = id.Value;
                Book book = BookD.Books.Where(i => i.Id == id.Value).Single();
                BookD.Categories = book.BookCategories.Select(s => s.Category);
            }
        }
    }
}
