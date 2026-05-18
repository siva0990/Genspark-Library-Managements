using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories
{
    public class BookCopyRepository : AbstractRepository<int, BookCopy>
    {
        public override BookCopy? Get(int key)
        {
            return _context.BookCopies.Include(c => c.Book).FirstOrDefault(c => c.Id == key);
        }
    }
}
