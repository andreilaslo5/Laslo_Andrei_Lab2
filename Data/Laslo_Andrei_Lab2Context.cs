using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Laslo_Andrei_Lab2.Models;

namespace Laslo_Andrei_Lab2.Data
{
    public class Laslo_Andrei_Lab2Context : DbContext
    {
        public Laslo_Andrei_Lab2Context (DbContextOptions<Laslo_Andrei_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Laslo_Andrei_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Laslo_Andrei_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Laslo_Andrei_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Laslo_Andrei_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Laslo_Andrei_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Laslo_Andrei_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
