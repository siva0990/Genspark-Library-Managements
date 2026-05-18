using System;

namespace LibraryManagementSystem.Models
{
    public partial class Borrowing
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;
        public int BookCopyId { get; set; }
        public BookCopy BookCopy { get; set; } = null!;
        public DateTime BorrowDate { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public BorrowingStatus Status { get; set; } = BorrowingStatus.Active;

        public Fine? Fine { get; set; }
    }
}
