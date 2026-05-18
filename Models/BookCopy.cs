using System;
using System.Collections.Generic;

namespace LibraryManagementSystem.Models
{
    public partial class BookCopy
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
        public string Barcode { get; set; } = string.Empty;
        public BookStatus Status { get; set; } = BookStatus.Available;

        public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
    }
}
