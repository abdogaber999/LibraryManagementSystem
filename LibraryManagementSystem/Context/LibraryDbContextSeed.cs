using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Context
{
    public static class LibraryDbContextSeed
    {
        public static bool Seed(LibraryDbContext dbContext)
        {
            try
            {
                // Apply migrations
                dbContext.Database.Migrate();

                string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SeedData");

                Console.WriteLine("Clearing old data...");

                // Delete dependent tables first (to satisfy FK constraints)
                dbContext.MemberLoans.RemoveRange(dbContext.MemberLoans);
                dbContext.Loans.RemoveRange(dbContext.Loans);
                dbContext.Fines.RemoveRange(dbContext.Fines);
                dbContext.SaveChanges();

                // Delete main tables
                dbContext.Books.RemoveRange(dbContext.Books);
                dbContext.Authors.RemoveRange(dbContext.Authors);
                dbContext.Categories.RemoveRange(dbContext.Categories);
                dbContext.Members.RemoveRange(dbContext.Members);
                dbContext.SaveChanges();

                // Seed Authors
                Console.WriteLine("Seeding Authors...");
                var authors = Helper.JsonSeeder.LoadSeedData<Author>(
                    Path.Combine(basePath, "authors.json"));
                dbContext.Authors.AddRange(authors);
                dbContext.SaveChanges();

                // Seed Categories
                Console.WriteLine("Seeding Categories...");
                var categories = Helper.JsonSeeder.LoadSeedData<Category>(
                    Path.Combine(basePath, "categories.json"));
                dbContext.Categories.AddRange(categories);
                dbContext.SaveChanges();

                // Seed Books (Authors and Categories must exist)
                Console.WriteLine("Seeding Books...");
                var books = Helper.JsonSeeder.LoadSeedData<Book>(
                    Path.Combine(basePath, "books.json"));

                // Validate FK: AuthorId and CategoryId exist
                var validBooks = books
                    .Where(b => dbContext.Authors.Any(a => a.Id == b.AuthorId)
                             && dbContext.Categories.Any(c => c.Id == b.CategoryId))
                    .ToList();

                dbContext.Books.AddRange(validBooks);
                dbContext.SaveChanges();

                // Seed Members and split Name into FirstName and LastName
                Console.WriteLine("Seeding Members...");
                var members = Helper.JsonSeeder.LoadSeedData<Member>(
                    Path.Combine(basePath, "members.json"))
                    .Select(m =>
                    {
                        if (!string.IsNullOrEmpty(m.Name))
                        {
                            var parts = m.Name.Split(' ', 2);
                            m.FirstName = parts[0];
                            m.LastName = parts.Length > 1 ? parts[1] : "Unknown";
                        }
                        return m;
                    }).ToList();

                dbContext.Members.AddRange(members);
                dbContext.SaveChanges();

                Console.WriteLine("Seeding completed successfully.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Failed: {ex.Message}");
                if (ex.InnerException != null)
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                return false;
            }
        }
    }
}
