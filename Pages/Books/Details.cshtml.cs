using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Isachi_Vladut_Iulian_Lab2.Data;
using Isachi_Vladut_Iulian_Lab2.Models;

namespace Isachi_Vladut_Iulian_Lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Isachi_Vladut_Iulian_Lab2.Data.Isachi_Vladut_Iulian_Lab2Context _context;

        public DetailsModel(Isachi_Vladut_Iulian_Lab2.Data.Isachi_Vladut_Iulian_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Book = await _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .FirstOrDefaultAsync(m => m.ID == id);

            // AICI ERA EROAREA: Se folosea "book" în loc de "Book"
            if (Book == null)
            {
                return NotFound();
            }

            // Blocul "else" a fost eliminat complet pentru că era inutil.

            return Page();
        }
    }
}
