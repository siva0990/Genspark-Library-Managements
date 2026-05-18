using System.Collections.Generic;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Interfaces
{
    public interface IRepository<K, T>
    {
        T? this[K key] { get; }
        T Create(T item);
        T? Update(K key, T item);
        T? Delete(K key);
        T? Get(K key);
        List<T>? GetAll();
    }

    public interface IMemberService
    {
        void AddMember(Member member);
        List<Member> GetAllMembers();
        Member? GetMemberByPhone(string phone);
        Member? GetMemberByEmail(string email);
        void UpdateMemberStatus(int memberId, MemberStatus status);
        void DeactivateMember(int memberId);
        Member? Login(string username, string password);
    }

    public interface IBookService
    {
        void AddBook(Book book);
        void AddBookCopies(int bookId, int count);
        List<Book> GetAvailableBooks();
        List<Book> SearchBooks(string query);
        void UpdateCopyStatus(int copyId, BookStatus status);
        BookCopy? GetCopyByBarcode(string barcode);
        BookCopy? GetCopyById(int copyId);
    }

    public interface IBorrowingService
    {
        bool BorrowBook(int memberId, int bookId);
        bool ReturnBook(int borrowingId);
        List<Borrowing> GetActiveBorrowings();
        List<Borrowing> GetOverdueBorrowings();
        List<Borrowing> GetMemberActiveBorrowings(int memberId);
    }

    public interface IFineService
    {
        decimal GetTotalUnpaidFine(int memberId);
        void PayFine(int fineId);
        List<Fine> GetFineHistory(int memberId);
    }
}
