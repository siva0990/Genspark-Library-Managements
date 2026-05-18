using System;
using System.Collections.Generic;

namespace LibraryManagementSystem.Models
{
    public partial class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
