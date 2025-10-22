using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Isachi_Vladut_Iulian_Lab2.Data;
using Isachi_Vladut_Iulian_Lab2.Models;
using Isachi_Vladut_Iulian_Lab2.Models.ViewModels; 

namespace Isachi_Vladut_Iulian_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Isachi_Vladut_Iulian_Lab2.Data.Isachi_Vladut_Iulian_Lab2Context _context;

        public IndexModel(Isachi_Vladut_Iulian_Lab2.Data.Isachi_Vladut_Iulian_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get; set; }

        public CategoryIndexData CategoryData { get; set; }
        public int CategoryID { get; set; }
        public int BookID { get; set; }

        public async Task OnGetAsync(int? id, int? bookID)
        {
            CategoryData = new CategoryIndexData();

            CategoryData.Categories = await _context.Category
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Author) 
                .OrderBy(i => i.CategoryName)
                .ToListAsync();

            if (id != null)
            {
                CategoryID = id.Value;
                Category category = CategoryData.Categories
                    .Where(i => i.ID == id.Value).Single();

                CategoryData.Books = category.BookCategories.Select(bc => bc.Book);
            }
        }
    }
}