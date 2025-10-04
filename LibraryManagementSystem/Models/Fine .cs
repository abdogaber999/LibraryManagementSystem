using LibraryManagementSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models
{
    public class Fine : BaseEntity
    {
        [Range(0, 999999.99)]
        public decimal Amount { get; set; }

        public DateTime IssuedDate { get; set; } = DateTime.Now;

        public DateTime? PaidDate { get; set; }

        public FineStatus Status { get; set; } = FineStatus.Pending;

        // Relations
        public int LoanId { get; set; }
        public Loan Loan { get; set; }
    }
}
