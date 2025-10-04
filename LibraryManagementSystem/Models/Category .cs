using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models
{
    public class Category : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; }

        public string? Description { get; set; }

        // Relations
        public ICollection<Book> CategoryBooks { get; set; } = new List<Book>();
    }
}
