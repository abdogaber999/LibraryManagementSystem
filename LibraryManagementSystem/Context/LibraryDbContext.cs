using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Context
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext() : base()
        {
        }

        // DbSets will be added as we build models (Book, Author, Member, Loan, Fine, Category)
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Fine> Fines { get; set; }
        public DbSet<MemberLoans> MemberLoans { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Change server/database name if needed
            optionsBuilder.UseSqlServer("Server=ABDELRAHMAN;Database=LibraryManagmentSystem;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Put Fluent API configurations here (we'll add them step-by-step).
            // For now we leave it minimal; we'll configure each entity as we create it.

            modelBuilder.Entity<MemberLoans>()
                .HasKey(ml => new { ml.MemberId, ml.BookId });

            modelBuilder.Entity<MemberLoans>()
                        .HasOne(ml => ml.Member)
                        .WithMany(m => m.MemberLoans)
                        .HasForeignKey(ml => ml.MemberId)
                        .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MemberLoans>()
                .HasOne(ml => ml.Book)
                .WithMany(b => b.BookLoans)
                .HasForeignKey(ml => ml.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }

    }
}
