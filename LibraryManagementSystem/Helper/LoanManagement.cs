using LibraryManagementSystem.Context;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace LibraryManagementSystem.Helper
{
    internal static class LoanManagement
    {
        // Borrow a book
        public static bool BorrowingBook(int memberId, int bookId, int borrowDays, LibraryDbContext dbContext)
        {
            try
            {
                // Check if member exists
                var member = dbContext.Members.FirstOrDefault(m => m.Id == memberId);
                if (member == null)
                    return false;

                // Check if book exists and is available
                var book = dbContext.Books.FirstOrDefault(b => b.Id == bookId);
                if (book == null || book.AvailableCopies <= 0)
                    return false;

                // Create loan
                var loan = new Loan
                {
                    MemberId = memberId,
                    BookId = bookId,
                    LoanDate = DateTime.Now,
                    DueDate = DateTime.Now.AddDays(borrowDays),
                    Status = LoanStatus.Active
                };

                // Reduce available copies
                book.AvailableCopies--;

                dbContext.Loans.Add(loan);
                dbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in BorrowingBook: {ex.Message}");
                return false;
            }
        }

        // Return a book
        public static bool ReturnBook(int memberId, int bookId, LibraryDbContext dbContext)
        {
            try
            {
                // Find active loan for member and book
                var loan = dbContext.Loans
                    .Include(l => l.Book)
                    .FirstOrDefault(l => l.MemberId == memberId &&
                                         l.BookId == bookId &&
                                         l.Status == LoanStatus.Active);

                if (loan == null)
                    return false;

                // Set return date
                loan.ReturnDate = DateTime.Now;
                loan.Status = LoanStatus.Returned;

                // Restore available copies
                loan.Book.AvailableCopies++;

                dbContext.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ReturnBook: {ex.Message}");
                return false;
            }
        }
    }
}
