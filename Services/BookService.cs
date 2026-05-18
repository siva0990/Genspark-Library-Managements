using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Interfaces;
using LibraryManagementSystem.Repositories;

namespace LibraryManagementSystem.Services
{
    public class BookService : IBookService
    {
        IRepository<int, Book> _bookRepository;

        public BookService()
        {
            _bookRepository = new BookRepository();
        }

        public void AddBook(Book book)
        {
            _bookRepository.Create(book);
        }

        public void AddBookCopies(int bookId, int count)
        {
            var book = _bookRepository[bookId];
            if (book == null) return;

            for (int i = 0; i < count; i++)
            {
                var copy = new BookCopy
                {
                    BookId = bookId,
                    Barcode = $"LIB-{bookId}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}",
                    Status = BookStatus.Available
                };
                book.Copies.Add(copy);
            }
            _bookRepository.Update(bookId, book);
        }

        public List<Book> GetAvailableBooks()
        {
            return _bookRepository.GetAll()?.Where(b => b.Copies.Any(c => c.Status == BookStatus.Available)).ToList() ?? new List<Book>();
        }

        public List<Book> SearchBooks(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return new List<Book>();

            query = query.ToLower();
            return _bookRepository.GetAll()?
                .Where(b => 
                    (b.Title != null && b.Title.ToLower().Contains(query)) || 
                    (b.Author != null && b.Author.ToLower().Contains(query)) || 
                    (b.Category != null && b.Category.Name != null && b.Category.Name.ToLower().Contains(query))
                ).ToList() ?? new List<Book>();
        }

        public void UpdateCopyStatus(int copyId, BookStatus status)
        {
            var repo = new BookCopyRepository();
            var copy = repo[copyId];
            if (copy != null)
            {
                copy.Status = status;
                repo.Update(copyId, copy);
            }
        }

        public BookCopy? GetCopyByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode)) return null;
            var repo = new BookCopyRepository();
            return repo.GetAll()?.FirstOrDefault(c => c.Barcode.Equals(barcode, StringComparison.OrdinalIgnoreCase));
        }

        public BookCopy? GetCopyById(int copyId)
        {
            var repo = new BookCopyRepository();
            return repo[copyId];
        }
    }
}
