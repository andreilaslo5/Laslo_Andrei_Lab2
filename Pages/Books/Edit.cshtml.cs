using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Laslo_Andrei_Lab2.Data;
using Laslo_Andrei_Lab2.Models;

namespace Laslo_Andrei_Lab2.Pages.Books
{
    public class EditModel : PageModel
    {
        private readonly Laslo_Andrei_Lab2Context _context;

        public EditModel(Laslo_Andrei_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (Book == null)
            {
                return NotFound();
            }

            // Populăm dropdown-urile pentru Publisher și Author
            ViewData["PublisherID"] = new SelectList(_context.Publisher, "Id", "PublisherName");
            ViewData["AuthorID"] = new SelectList(_context.Author, "Id", "LastName");

           

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Reîncărcăm listele în caz de eroare
                ViewData["PublisherID"] = new SelectList(_context.Publisher, "Id", "PublisherName", Book.PublisherID);
                ViewData["AuthorID"] = new SelectList(_context.Author, "Id", "LastName", Book.AuthorID);
                return Page();
            }

            _context.Attach(Book).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookExists(Book.Id))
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

        private bool BookExists(int id)
        {
            return _context.Book.Any(e => e.Id == id);
        }
    }
}
