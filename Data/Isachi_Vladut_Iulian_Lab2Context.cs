using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Isachi_Vladut_Iulian_Lab2.Models;

namespace Isachi_Vladut_Iulian_Lab2.Data
{
    public class Isachi_Vladut_Iulian_Lab2Context : DbContext
    {
        public Isachi_Vladut_Iulian_Lab2Context (DbContextOptions<Isachi_Vladut_Iulian_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Isachi_Vladut_Iulian_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Isachi_Vladut_Iulian_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Isachi_Vladut_Iulian_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Isachi_Vladut_Iulian_Lab2.Models.Author> Authors { get; set; }
        public DbSet<Isachi_Vladut_Iulian_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Member> Member { get; set; } = default!;
        public DbSet<Isachi_Vladut_Iulian_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
