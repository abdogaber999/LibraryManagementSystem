using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Book : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Range(0, 9999.99)]
        public decimal Price { get; set; }

        public int PublicationYear { get; set; }

        public int AvailableCopies { get; set; }

        public int TotalCopies { get; set; }

        // Relations
        public int AuthorId { get; set; }
        public Author BookAuthor { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category BookCategory { get; set; } = null!;

        public ICollection<MemberLoans> BookLoans { get; set; } = new HashSet<MemberLoans>();
    }
}
