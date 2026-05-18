using System;

namespace LibraryManagementSystem.Models
{
    public partial class Fine
    {
        public int Id { get; set; }
        public int BorrowingId { get; set; }
        public Borrowing Borrowing { get; set; } = null!;
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
        public decimal Amount { get; set; }
        public bool IsPaid { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
