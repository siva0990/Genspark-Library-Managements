using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Contexts;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class ReportService
    {
        private readonly LibraryContext _context;

        public ReportService(LibraryContext context)
        {
            _context = context;
        }

        private string Truncate(string value, int maxChars)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value.Length <= maxChars ? value : value.Substring(0, maxChars - 3) + "...";
        }

        public void ShowBooksCurrentlyBorrowed()
        {
            var borrowings = _context.Borrowings
                .Include(b => b.Member)
                .Include(b => b.BookCopy.Book)
                .Where(b => b.Status == BorrowingStatus.Active)
                .ToList();

            Console.WriteLine("\n--- Books Currently Borrowed ---");
            Console.WriteLine(string.Format("{0,-30} | {1,-20} | {2,-25} | {3,-15}", "Book Title", "Barcode", "Member Name", "Borrow Date"));
            Console.WriteLine(new string('-', 96));
            foreach (var b in borrowings)
            {
                Console.WriteLine(string.Format("{0,-30} | {1,-20} | {2,-25} | {3,-15}", 
                    Truncate(b.BookCopy.Book.Title, 30), 
                    Truncate(b.BookCopy.Barcode, 20), 
                    Truncate(b.Member.FullName, 25), 
                    b.BorrowDate.ToString("d")));
            }
        }

        public void ShowOverdueBooks()
        {
            var overdue = _context.Borrowings
                .Include(b => b.Member)
                .Include(b => b.BookCopy.Book)
                .Where(b => b.Status == BorrowingStatus.Active && DateTime.UtcNow > b.DueDate)
                .ToList();

            Console.WriteLine("\n--- Overdue Books ---");
            Console.WriteLine(string.Format("{0,-30} | {1,-25} | {2,-15} | {3,-10}", "Book Title", "Member Name", "Due Date", "Est. Fine"));
            Console.WriteLine(new string('-', 86));
            foreach (var b in overdue)
            {
                Console.WriteLine(string.Format("{0,-30} | {1,-25} | {2,-15} | {3,-10}", 
                    Truncate(b.BookCopy.Book.Title, 30), 
                    Truncate(b.Member.FullName, 25), 
                    b.DueDate.ToString("d"), 
                    "₹" + ((DateTime.UtcNow.Date - b.DueDate.Date).Days * 10)));
            }
        }

        public void ShowMembersWithPendingFines()
        {
            var membersWithFines = _context.Fines
                .Include(f => f.Member)
                .Where(f => !f.IsPaid)
                .GroupBy(f => f.Member)
                .Select(g => new { Member = g.Key, Total = g.Sum(f => f.Amount) })
                .ToList();

            Console.WriteLine("\n--- Members with Pending Fines ---");
            Console.WriteLine(string.Format("{0,-10} | {1,-30} | {2,-15}", "Member ID", "Member Name", "Total Fine"));
            Console.WriteLine(new string('-', 61));
            foreach (var m in membersWithFines)
            {
                Console.WriteLine(string.Format("{0,-10} | {1,-30} | {2,-15}", m.Member.Id, Truncate(m.Member.FullName, 30), "₹" + m.Total));
            }
        }

        public void ShowMostBorrowedBooks()
        {
            var mostBorrowed = _context.Borrowings
                .Include(b => b.BookCopy.Book)
                .GroupBy(b => b.BookCopy.Book.Title)
                .Select(g => new { Title = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();

            Console.WriteLine("\n--- Top 5 Most Borrowed Books ---");
            Console.WriteLine(string.Format("{0,-40} | {1,-15}", "Book Title", "Borrow Count"));
            Console.WriteLine(new string('-', 58));
            foreach (var item in mostBorrowed)
            {
                Console.WriteLine(string.Format("{0,-40} | {1,-15}", Truncate(item.Title, 40), item.Count));
            }
        }

        public void ShowAvailableBooksByCategory(int categoryId)
        {
            var category = _context.Categories.Find(categoryId);
            if (category == null) return;

            var available = _context.BookCopies
                .Include(c => c.Book)
                .Where(c => c.Book.CategoryId == categoryId && c.Status == BookStatus.Available)
                .Select(c => c.Book.Title)
                .Distinct()
                .ToList();

            Console.WriteLine($"\n--- Available Books in {category.Name} ---");
            Console.WriteLine(string.Format("{0,-50}", "Book Title"));
            Console.WriteLine(new string('-', 50));
            foreach (var title in available)
            {
                Console.WriteLine(string.Format("{0,-50}", Truncate(title, 50)));
            }
        }

        public void ShowMemberBorrowingHistory(int memberId)
        {
            var history = _context.Borrowings
                .Include(b => b.BookCopy.Book)
                .Where(b => b.MemberId == memberId)
                .OrderByDescending(b => b.BorrowDate)
                .ToList();

            var member = _context.Members.Find(memberId);
            if (member == null)
            {
                Console.WriteLine("Member not found.");
                return;
            }

            Console.WriteLine($"\n--- Borrowing History for {member.FullName} ---");
            if (!history.Any())
            {
                Console.WriteLine("No borrowing history found.");
                return;
            }

            Console.WriteLine(string.Format("{0,-35} | {1,-15} | {2,-30}", "Book Title", "Borrow Date", "Status"));
            Console.WriteLine(new string('-', 86));

            foreach (var b in history)
            {
                string status = b.Status == BorrowingStatus.Returned ? $"Returned on {b.ReturnDate:d}" : $"Due on {b.DueDate:d} (Active)";
                Console.WriteLine(string.Format("{0,-35} | {1,-15} | {2,-30}", Truncate(b.BookCopy.Book.Title, 35), b.BorrowDate.ToString("d"), Truncate(status, 30)));
            }
        }
    }
}
