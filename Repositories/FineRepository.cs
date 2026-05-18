using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories
{
    public class FineRepository : AbstractRepository<int, Fine>
    {
        public override Fine? Get(int key)
        {
            return _context.Fines
                .Include(f => f.Member)
                .Include(f => f.Borrowing)
                .FirstOrDefault(f => f.Id == key);
        }

        public override List<Fine>? GetAll()
        {
            return _context.Fines
                .Include(f => f.Member)
                .Include(f => f.Borrowing)
                .ToList();
        }
    }
}
