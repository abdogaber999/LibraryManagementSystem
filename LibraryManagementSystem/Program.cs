using LibraryManagementSystem.Context;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Initialization and Seeding

            //Console.WriteLine("Library Management System - Starting...");
            //try
            //{
            //    using (var dbContext = new LibraryDbContext())
            //    {
            //        Console.WriteLine("Applying migrations (if needed)...");
            //        dbContext.Database.Migrate();
            //        Console.WriteLine("Seeding initial data...");
            //        bool seeded = LibraryDbContextSeed.Seed(dbContext);
            //        Console.WriteLine(seeded ? "Database seeding completed successfully." : "Database already seeded or no new data was added.");
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"An error occurred during initialization: {ex.Message}");
            //}

            #endregion

            #region Q1 - Retrieve book title, category title, and author’s full name for all books whose price is greater than 300
            using (var dbContext = new LibraryDbContext())
            {
                var booksInfo = dbContext.Books
                    .Include(b => b.BookCategory)
                    .Include(b => b.BookAuthor)
                    .Where(b => b.Price > 300)
                    .Select(b => new
                    {
                        BookTitle = b.Title,
                        CategoryTitle = b.BookCategory.Title,
                        AuthorFullName = b.BookAuthor.FirstName + " " + b.BookAuthor.LastName
                    })
                    .ToList();

                Console.WriteLine("\nQ1: Books with Price > 300:\n");

                if (booksInfo.Any())
                {
                    foreach (var book in booksInfo)
                    {
                        Console.WriteLine($"Book: {book.BookTitle}");
                        Console.WriteLine($"Category: {book.CategoryTitle}");
                        Console.WriteLine($"Author: {book.AuthorFullName}");
                        Console.WriteLine(new string('-', 40));
                    }
                }
                else
                {
                    Console.WriteLine("No books found with price greater than 300.");
                }
            }
            #endregion

            #region Q2 - Retrieve All Authors And His/Her Books if Exists. 
            using (var dbContext = new LibraryDbContext())
            {
                var authorsWithBooks = dbContext.Authors
                    .Include(a => a.AuthorBooks)
                    .Select(a => new
                    {
                        AuthorName = a.FirstName + " " + a.LastName,
                        Books = a.AuthorBooks.Select(b => b.Title).ToList()
                    })
                    .ToList();

                Console.WriteLine("\nQ2: All Authors and Their Books:\n");

                if (authorsWithBooks.Any())
                {
                    foreach (var author in authorsWithBooks)
                    {
                        Console.WriteLine($"Author: {author.AuthorName}");
                        if (author.Books.Any())
                        {
                            foreach (var title in author.Books)
                            {
                                Console.WriteLine($" - {title}");
                            }
                        }
                        else
                        {
                            Console.WriteLine(" - No books found for this author.");
                        }
                        Console.WriteLine(new string('-', 40));
                    }
                }
                else
                {
                    Console.WriteLine("No authors found in the database.");
                }
            }
            #endregion

            #region Q3 - Member with id 5 Want To Borrow The Book With Id 2 And He Will Return it After 5 Days 
            using (var context = new LibraryDbContext())
            {
                var member = context.Members.Find(5);
                var book = context.Books.Find(2);

                if (member != null && book != null)
                {
                    var loan = new Loan
                    {
                        MemberId = member.Id,
                        BookId = book.Id,
                        LoanDate = DateTime.Now,
                        DueDate = DateTime.Now.AddDays(5),
                        Status = LoanStatus.Borrowed
                    };

                    context.Loans.Add(loan);
                    context.SaveChanges();

                    Console.WriteLine($"\nQ3: Member {member.Id} borrowed Book {book.Id}, due on {loan.DueDate:yyyy-MM-dd}");
                }
            }
            #endregion

            #region Q4 - After 10 Days Member with id 1 Returned The Book
            using (var context = new LibraryDbContext())
            {
                var loan = context.Loans
                    .FirstOrDefault(l => l.MemberId == 1 && l.BookId == 2 && l.Status == LoanStatus.Borrowed);

                if (loan != null)
                {
                    loan.ReturnDate = loan.LoanDate.AddDays(10);
                    loan.Status = LoanStatus.Returned;

                    context.SaveChanges();

                    Console.WriteLine($"\nQ4: Member {loan.MemberId} returned Book {loan.BookId} on {loan.ReturnDate:yyyy-MM-dd}");
                }
            }
            #endregion

            #region Q5 - Retrieve all members who currently have active loans
            using (var context = new LibraryDbContext())
            {
                var activeMembers = context.Loans
                    .Include(l => l.Member)
                    .Where(l => l.Status == LoanStatus.Borrowed)
                    .Select(l => l.Member)
                    .Distinct()
                    .ToList();

                Console.WriteLine("\nQ5: Members with active loans:\n");

                if (activeMembers.Any())
                {
                    foreach (var member in activeMembers)
                    {
                        Console.WriteLine($"- Member {member.Id} - {member.FirstName} {member.LastName}");
                    }
                }
                else
                {
                    Console.WriteLine("No members currently have active loans.");
                }
            }
            #endregion

            Console.WriteLine("\nProgram finished execution.");
            Console.ReadKey();

        }
    }
}
