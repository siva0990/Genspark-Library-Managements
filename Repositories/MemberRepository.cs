using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Repositories
{
    public class MemberRepository : AbstractRepository<int, Member>
    {
        public override Member? Get(int key)
        {
            return _context.Members.Find(key);
        }
    }
}
