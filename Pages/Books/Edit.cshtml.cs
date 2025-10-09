using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Isachi_Vladut_Iulian_Lab2.Data;
using Isachi_Vladut_Iulian_Lab2.Models;

namespace Isachi_Vladut_Iulian_Lab2.Pages.Books
{
    public class EditModel : PageModel
    {
        private readonly Isachi_Vladut_Iulian_Lab2.Data.Isachi_Vladut_Iulian_Lab2Context _context;

        public EditModel(Isachi_Vladut_Iulian_Lab2.Data.Isachi_Vladut_Iulian_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        // Acesta este codul corect pentru fișierul Pages/Books/Edit.cshtml.cs

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Aici se încarcă datele cărții, inclusiv autorul și editura
            Book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null)
            {
                return NotFound();
            }

            // Aici se populează listele dropdown pentru Author și Publisher
            ViewData["AuthorID"] = new SelectList(_context.Authors, "ID", "FullName");
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "ID", "PublisherName");

            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Book).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookExists(Book.ID))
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
            return _context.Book.Any(e => e.ID == id);
        }
    }
}
