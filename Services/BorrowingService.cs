using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Contexts;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Repositories;
using LibraryManagementSystem.Exceptions;

namespace LibraryManagementSystem.Services
{
    public class BorrowingService : IBorrowingService
    {
        private readonly LibraryContext _context;
        private readonly IFineService _fineService;
        private readonly IRepository<int, Borrowing> _borrowingRepository;

        public BorrowingService(LibraryContext context, IFineService fineService)
        {
            _context = context;
            _fineService = fineService;
            _borrowingRepository = new BorrowingRepository();
        }

        public bool BorrowBook(int memberId, int bookId)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var member = _context.Members.Find(memberId);
                if (member == null || member.Status != MemberStatus.Active)
                    throw new MemberValidationException("Member not found or account is inactive.");

                decimal totalFine = _fineService.GetTotalUnpaidFine(memberId);
                if (totalFine > 500)
                    throw new MemberValidationException("Unpaid fines exceed the Rs.500 limit. Please pay your fines first.");

                int activeCount = _context.Borrowings.Count(b => b.MemberId == memberId && b.Status == BorrowingStatus.Active);
                int limit = member.MembershipType switch
                {
                    MembershipType.Basic => 2,
                    MembershipType.Student => 3,
                    MembershipType.Premium => 5,
                    _ => 0
                };

                if (activeCount >= limit)
                    throw new BorrowingLimitException($"Borrowing limit reached for {member.MembershipType} members.");

                bool alreadyHasBook = _context.Borrowings
                    .Any(b => b.MemberId == memberId && b.Status == BorrowingStatus.Active && b.BookCopy.BookId == bookId);
                if (alreadyHasBook)
                    throw new BorrowingLimitException("You already borrowed this book and haven't returned it yet.");

                var copy = _context.BookCopies.FirstOrDefault(c => c.BookId == bookId && c.Status == BookStatus.Available);
                if (copy == null)
                    throw new BookUnavailableException("No copies of this book are available right now.");

                int borrowDays = member.MembershipType switch
                {
                    MembershipType.Basic => 7,
                    MembershipType.Student => 10,
                    MembershipType.Premium => 15,
                    _ => 7
                };

                var borrowing = new Borrowing
                {
                    MemberId = memberId,
                    BookCopyId = copy.Id,
                    BorrowDate = DateTime.UtcNow,
                    DueDate = DateTime.UtcNow.AddDays(borrowDays),
                    Status = BorrowingStatus.Active
                };

                _borrowingRepository.Create(borrowing);
                copy.Status = BookStatus.Borrowed;

                _context.SaveChanges();
                transaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public bool ReturnBook(int borrowingId)
        {
            var borrowing = _borrowingRepository[borrowingId];

            if (borrowing == null || borrowing.Status != BorrowingStatus.Active)
            {
                Console.WriteLine("No active borrowing found with this ID.");
                return false;
            }

            borrowing.ReturnDate = DateTime.UtcNow;
            borrowing.Status = BorrowingStatus.Returned;
            borrowing.BookCopy.Status = BookStatus.Available;

            int delayDays = (borrowing.ReturnDate.Value.Date - borrowing.DueDate.Date).Days;
            if (delayDays > 0)
            {
                decimal fineAmount = delayDays * 10;
                var fine = new Fine
                {
                    BorrowingId = borrowing.Id,
                    MemberId = borrowing.MemberId,
                    Amount = fineAmount,
                    IsPaid = false,
                    CreatedDate = DateTime.UtcNow
                };
                _context.Fines.Add(fine);
                Console.WriteLine($"\n[Alert] Book returned late by {delayDays} days. A fine of ₹{fineAmount} has been added.");
            }

            _borrowingRepository.Update(borrowingId, borrowing);
            return true;
        }

        public List<Borrowing> GetActiveBorrowings()
        {
            return _borrowingRepository.GetAll()?.Where(b => b.Status == BorrowingStatus.Active).ToList() ?? new List<Borrowing>();
        }

        public List<Borrowing> GetOverdueBorrowings()
        {
            return _borrowingRepository.GetAll()?.Where(b => b.Status == BorrowingStatus.Active && DateTime.UtcNow > b.DueDate).ToList() ?? new List<Borrowing>();
        }

        public List<Borrowing> GetMemberActiveBorrowings(int memberId)
        {
            return _context.Borrowings
                .Include(b => b.BookCopy.Book)
                .Where(b => b.MemberId == memberId && b.Status == BorrowingStatus.Active)
                .ToList();
        }
    }
}