using System;
using System.Collections.Generic;

namespace LibraryManagementSystem.Models
{
    public partial class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
    }
}
