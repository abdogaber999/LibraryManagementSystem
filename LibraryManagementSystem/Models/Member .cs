using LibraryManagementSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models
{
    public class Member : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string PhoneNumber { get; set; }

        public string? Address { get; set; }

        public DateTime MembershipDate { get; set; } = DateTime.Now;

        public MemberStatus Status { get; set; } = MemberStatus.Active;

        // Relations
        public ICollection<MemberLoans> MemberLoans { get; set; } = new HashSet<MemberLoans>();

        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
        public string FirstName { get; internal set; }
        public string LastName { get; internal set; }
        
    }
}
