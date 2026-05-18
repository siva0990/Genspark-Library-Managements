using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories
{
    public class BorrowingRepository : AbstractRepository<int, Borrowing>
    {
        public override Borrowing? Get(int key)
        {
            return _context.Borrowings
                .Include(b => b.Member)
                .Include(b => b.BookCopy.Book)
                .FirstOrDefault(b => b.Id == key);
        }

        public override List<Borrowing>? GetAll()
        {
            return _context.Borrowings
                .Include(b => b.Member)
                .Include(b => b.BookCopy.Book)
                .ToList();
        }
    }
}
