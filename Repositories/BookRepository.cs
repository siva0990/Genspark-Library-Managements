using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories
{
    public class BookRepository : AbstractRepository<int, Book>
    {
        public override Book? Get(int key)
        {
            return _context.Books.Include(b => b.Category).Include(b => b.Copies).FirstOrDefault(b => b.Id == key);
        }

        public override List<Book>? GetAll()
        {
            return _context.Books.Include(b => b.Category).Include(b => b.Copies).ToList();
        }
    }
}
