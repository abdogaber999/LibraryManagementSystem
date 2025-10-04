using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.Property(x => x.Title)
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(x => x.Price)
                   .HasPrecision(6, 2);

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("PublicationYearCheck", "PublicationYear BETWEEN 1950 AND YEAR(GETDATE())");
                tb.HasCheckConstraint("BookAvailableCopiesCheck", "AvailableCopies <= TotalCopies");
            });

            // Book → Category (many-to-one)
            builder.HasOne(x => x.BookCategory)
                   .WithMany(x => x.CategoryBooks)
                   .HasForeignKey(x => x.CategoryId);

            // Book → Author (many-to-one)
            builder.HasOne(x => x.BookAuthor)
                   .WithMany(a => a.AuthorBooks)
                   .HasForeignKey(b => b.AuthorId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
