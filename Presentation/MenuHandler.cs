using System;
using System.Linq;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Contexts;

namespace LibraryManagementSystem.UI
{
    public class MenuHandler
    {
        private readonly MemberService _memberService;
        private readonly BookService _bookService;
        private readonly BorrowingService _borrowingService;
        private readonly FineService _fineService;
        private readonly ReportService _reportService;
        private Member? _currentMember;

        public MenuHandler(LibraryContext context)
        {
            _memberService = new MemberService();
            _fineService = new FineService(context);
            _bookService = new BookService();
            _borrowingService = new BorrowingService(context, _fineService);
            _reportService = new ReportService(context);

            _fineService.EnsureFineFunctionExists();
        }

        public void Run()
        {
            while (true)
            {
                if (_currentMember == null)
                {
                    ShowAuthMenu();
                }
                else
                {
                    ShowMainMenu();
                }
            }
        }

        private void ShowAuthMenu()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("   COMMUNITY LIBRARY - WELCOME         ");
            Console.WriteLine("========================================");
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Register");
            Console.WriteLine("0. Exit");
            Console.Write("\nSelect an option: ");

            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1": Login(); break;
                case "2": Register(); break;
                case "0": Environment.Exit(0); break;
                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    Console.ReadKey();
                    break;
            }
        }

        private void Login()
        {
            Console.WriteLine("\n--- Login ---");
            Console.Write("Username: ");
            string username = Console.ReadLine() ?? "";
            Console.Write("Password: ");
            string password = Console.ReadLine() ?? "";

            var member = _memberService.Login(username, password);
            if (member != null)
            {
                if (member.Status == MemberStatus.Deactivated)
                {
                    Console.WriteLine("Your account is deactivated. Please contact admin.");
                    Console.ReadKey();
                }
                else
                {
                    _currentMember = member;
                }
            }
            else
            {
                Console.WriteLine("Invalid username or password.");
                Console.ReadKey();
            }
        }

        private void Register()
        {
            Console.WriteLine("\n--- Register ---");
            var m = new Member();
            m.FullName = GetValidatedInput("Full Name: ", s => !string.IsNullOrEmpty(s), "Please enter the name.");
            m.Username = GetValidatedInput("Username: ", s => !string.IsNullOrEmpty(s), "Please enter a username.");
            m.Password = GetValidatedInput("Password: ", s => s.Length >= 6, "Password must be at least 6 characters.");
            m.PhoneNumber = GetValidatedInput("Phone (10 digits): ", s => s.Length == 10 && s.All(char.IsDigit), "Please enter a valid 10 digit phone number.");
            m.Email = GetValidatedInput("Email: ", s => s.Contains("@"), "Please enter a valid email containing '@'.");
            m.MembershipType = (MembershipType)GetValidatedInt("Type (0:Basic, 1:Student, 2:Premium): ", 0, 2);
            m.Role = UserRole.User;

            try
            {
                _memberService.AddMember(m);
                Console.WriteLine("Registration successful! You can now login.");
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                Console.WriteLine($"Registration failed: {msg}");
            }
            Console.ReadKey();
        }

        private void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine($"   LIBRARY SYSTEM - Welcome {_currentMember?.FullName} ({_currentMember?.Role}) ");
            Console.WriteLine("========================================");
            
            if (_currentMember?.Role == UserRole.Admin)
            {
                Console.WriteLine("1. Member Management");
                Console.WriteLine("2. Book Management");
                Console.WriteLine("3. Fine Management (All Fines)");
                Console.WriteLine("4. Reports");
                Console.WriteLine("5. Logout");
            }
            else
            {
                Console.WriteLine("1. Book Management (Search)");
                Console.WriteLine("2. Borrow Book");
                Console.WriteLine("3. Return Book");
                Console.WriteLine("4. Fine Management (My Fines)");
                Console.WriteLine("5. Logout");
            }
            
            Console.Write("\nSelect an option: ");
            var choice = Console.ReadLine();

            if (_currentMember?.Role == UserRole.Admin)
            {
                switch (choice)
                {
                    case "1": MemberMenu(); break;
                    case "2": BookMenu(); break;
                    case "3": FineMenu(); break;
                    case "4": ReportMenu(); break;
                    case "5": _currentMember = null; break;
                    default: Console.WriteLine("Invalid choice."); Console.ReadKey(); break;
                }
            }
            else
            {
                switch (choice)
                {
                    case "1": BookMenu(); break;
                    case "2": BorrowMenu(); break;
                    case "3": ReturnMenu(); break;
                    case "4": FineMenu(); break;
                    case "5": _currentMember = null; break;
                    default: Console.WriteLine("Invalid choice."); Console.ReadKey(); break;
                }
            }
        }

        private void Unauthorized()
        {
            Console.WriteLine("Error: Unauthorized Access.");
            Console.ReadKey();
        }

        private string GetValidatedInput(string prompt, Func<string, bool> validator, string errorMessage)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim() ?? "";
                if (validator(input)) return input;
                Console.WriteLine(errorMessage);
            }
        }

        private int GetValidatedInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int result) && result >= min && result <= max)
                    return result;
                Console.WriteLine($"Please enter a number between {min} and {max}.");
            }
        }

        private Member? FindMemberBySearch()
        {
            string search = GetValidatedInput("Enter Member Phone or Email: ", s => !string.IsNullOrEmpty(s), "Input cannot be empty.");
            var member = search.Contains("@") ? _memberService.GetMemberByEmail(search) : _memberService.GetMemberByPhone(search);
            if (member == null)
            {
                Console.WriteLine("Error: Member not found with that information.");
            }
            return member;
        }

        private void MemberMenu()
        {
            if (_currentMember?.Role != UserRole.Admin) { Unauthorized(); return; }

            while (true)
            {
                Console.WriteLine("\n--- Member Management ---");
            Console.WriteLine("1. View All Members");
            Console.WriteLine("2. Search Member");
            Console.WriteLine("3. Deactivate Member");
            Console.WriteLine("4. Back");
            Console.Write("Choice: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "4": return;
                case "1":
                    var members = _memberService.GetAllMembers();
                    foreach (var mem in members) Console.WriteLine(mem);
                    break;
                case "2":
                    var found = FindMemberBySearch();
                    if (found != null) Console.WriteLine(found);
                    break;
                case "3":
                    var toDeactivate = FindMemberBySearch();
                    if (toDeactivate != null)
                    {
                        _memberService.DeactivateMember(toDeactivate.Id);
                        Console.WriteLine("Member account deactivated.");
                    }
                    break;
                }
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        private void BookMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Book Management ---");
            
            if (_currentMember?.Role == UserRole.Admin)
            {
                Console.WriteLine("1. Add New Book");
                Console.WriteLine("2. Add Copies");
                Console.WriteLine("3. Search Books");
                Console.WriteLine("4. Update Copy Status");
                Console.WriteLine("5. View Available Books");
                Console.WriteLine("6. Back");
                Console.Write("Choice: ");
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "6": return;
                    case "1":
                        var b = new Book();
                        b.Title = GetValidatedInput("Title: ", s => !string.IsNullOrEmpty(s), "Please enter the book title.");
                        b.Author = GetValidatedInput("Author: ", s => !string.IsNullOrEmpty(s), "Please enter the author name.");
                        b.CategoryId = GetValidatedInt("Category ID (1:Fiction, 2:Science, 3:History, 4:Biography): ", 1, 4);
                        _bookService.AddBook(b);
                        Console.WriteLine("Book added!");
                        break;
                    case "2":
                        string searchQ = GetValidatedInput("Enter book title or author to search: ", s => !string.IsNullOrEmpty(s), "Query cannot be empty.");
                        var searchResults = _bookService.SearchBooks(searchQ);
                        if (!searchResults.Any())
                        {
                            Console.WriteLine("No books found matching that query.");
                            break;
                        }
                        Console.WriteLine("\nMatching Books:");
                        foreach (var r in searchResults)
                        {
                            Console.WriteLine($"ID: {r.Id} | Title: {r.Title} | Author: {r.Author}");
                        }
                        
                        int bid = GetValidatedInt("\nEnter the Book ID from the list above: ", 1, int.MaxValue);
                        var selectedBook = searchResults.FirstOrDefault(b => b.Id == bid);
                        if (selectedBook == null)
                        {
                            Console.WriteLine("Invalid Book ID selected. Please try again.");
                            break;
                        }

                        Console.WriteLine($"\nSelected Book: {selectedBook.Title}");
                        int count = GetValidatedInt("Number of copies to add: ", 1, 100);
                        _bookService.AddBookCopies(bid, count);
                        Console.WriteLine("Copies added successfully!");
                        break;
                    case "3":
                        string q = GetValidatedInput("Search query: ", s => !string.IsNullOrEmpty(s), "Query cannot be empty.");
                        var results = _bookService.SearchBooks(q);
                        foreach (var r in results) Console.WriteLine(r);
                        break;
                    case "4":
                        string searchStr = GetValidatedInput("Enter Book Title, Author, or Barcode to update: ", s => !string.IsNullOrEmpty(s), "Input cannot be empty.");
                        var copy = _bookService.GetCopyByBarcode(searchStr);
                        if (copy == null)
                        {
                            var matchingBooks = _bookService.SearchBooks(searchStr);
                            if (!matchingBooks.Any())
                            {
                                Console.WriteLine("No books or barcodes found matching your search.");
                                break;
                            }
                            Console.WriteLine("\nMatching Book Copies:");
                            Console.WriteLine(string.Format("{0,-10} | {1,-16} | {2,-30} | {3,-15}", "Copy ID", "Barcode", "Book Title", "Current Status"));
                            Console.WriteLine(new string('-', 80));
                            foreach (var book in matchingBooks)
                            {
                                foreach (var cp in book.Copies)
                                {
                                    Console.WriteLine(string.Format("{0,-10} | {1,-16} | {2,-30} | {3,-15}", 
                                        cp.Id, 
                                        cp.Barcode, 
                                        book.Title.Length > 30 ? book.Title.Substring(0, 27) + "..." : book.Title, 
                                        cp.Status));
                                }
                            }
                            int copyId = GetValidatedInt("\nEnter the Copy ID from the list above to update: ", 1, int.MaxValue);
                            copy = _bookService.GetCopyById(copyId);
                        }
                        if (copy == null)
                        {
                            Console.WriteLine("Invalid copy selection.");
                            break;
                        }
                        Console.WriteLine($"\nSelected Copy: {copy.Barcode} ({copy.Book.Title})");
                        Console.WriteLine("Status: 0:Available, 1:Borrowed, 2:Damaged, 3:Unavailable");
                        int newStatus = GetValidatedInt("Select New Status: ", 0, 3);
                        _bookService.UpdateCopyStatus(copy.Id, (BookStatus)newStatus);
                        Console.WriteLine("Copy status successfully updated!");
                        break;
                    case "5":
                        var available = _bookService.GetAvailableBooks();
                        if (!available.Any()) Console.WriteLine("No available books right now.");
                        foreach (var bk in available) Console.WriteLine(bk);
                        break;
                }
            }
            else
            {
                Console.WriteLine("1. Search Books");
                Console.WriteLine("2. View Available Books");
                Console.WriteLine("3. Back");
                Console.Write("Choice: ");
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "3": return;
                    case "1":
                        string q = GetValidatedInput("Search query: ", s => !string.IsNullOrEmpty(s), "Query cannot be empty.");
                        var results = _bookService.SearchBooks(q);
                        foreach (var r in results) Console.WriteLine(r);
                        break;
                    case "2":
                        var available = _bookService.GetAvailableBooks();
                        if (!available.Any()) Console.WriteLine("No available books right now.");
                        foreach (var bk in available) Console.WriteLine(bk);
                        break;
                }
            }
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }

        private void BorrowMenu()
        {
            if (_currentMember == null) return;

            string searchQ = GetValidatedInput("Enter book title or author to search: ", s => !string.IsNullOrEmpty(s), "Query cannot be empty.");
            var searchResults = _bookService.SearchBooks(searchQ);
            if (!searchResults.Any())
            {
                Console.WriteLine("No books found matching that query.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\nMatching Books:");
            foreach (var r in searchResults)
            {
                Console.WriteLine($"ID: {r.Id} | Title: {r.Title} | Author: {r.Author}");
            }

            int bid = GetValidatedInt("\nEnter the Book ID from the list above to borrow: ", 1, int.MaxValue);
            var selectedBook = searchResults.FirstOrDefault(b => b.Id == bid);
            if (selectedBook == null)
            {
                Console.WriteLine("Invalid Book ID selected. Please try again.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nBorrowing: {selectedBook.Title}...");
            if (_borrowingService.BorrowBook(_currentMember.Id, bid))
                Console.WriteLine("Book borrowed successfully!");
            
            Console.ReadKey();
        }

        private void ReturnMenu()
        {
            if (_currentMember == null) return;

            var activeBorrowings = _borrowingService.GetMemberActiveBorrowings(_currentMember.Id);
            if (!activeBorrowings.Any())
            {
                Console.WriteLine("You do not have any active borrowings to return.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("\n--- Your Active Borrowings ---");
            foreach (var b in activeBorrowings)
            {
                Console.WriteLine($"Borrowing ID: {b.Id} | Title: {b.BookCopy.Book.Title} | Borrowed On: {b.BorrowDate:d} | Due: {b.DueDate:d}");
            }

            int brid = GetValidatedInt("\nEnter the Borrowing ID from the list above to return: ", 1, int.MaxValue);
            
            var selectedBorrowing = activeBorrowings.FirstOrDefault(b => b.Id == brid);
            if (selectedBorrowing == null)
            {
                Console.WriteLine("Invalid Borrowing ID selected. Please try again.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nReturning: {selectedBorrowing.BookCopy.Book.Title}...");
            if (_borrowingService.ReturnBook(brid))
                Console.WriteLine("Book returned!");
            else
                Console.WriteLine("Invalid borrowing ID or already returned.");
            
            Console.ReadKey();
        }

        private void FineMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Fine Management ---");
            if (_currentMember?.Role == UserRole.Admin)
            {
                Console.WriteLine("1. View Member Fine History");
                Console.WriteLine("2. Pay Fine");
                Console.WriteLine("3. View All Pending Fines");
                Console.WriteLine("4. Back");
                Console.Write("Choice: ");
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "4": return;
                    case "1":
                        var member = FindMemberBySearch();
                        if (member != null)
                        {
                            var history = _fineService.GetFineHistory(member.Id);
                            foreach (var f in history) Console.WriteLine($"ID: {f.Id} | Amount: ₹{f.Amount} | Paid: {f.IsPaid}");
                        }
                        break;
                    case "2":
                        int fid = GetValidatedInt("Fine ID to pay: ", 1, int.MaxValue);
                        _fineService.PayFine(fid);
                        Console.WriteLine("Fine marked as paid.");
                        break;
                    case "3":
                        var allPending = _fineService.GetAllPendingFines();
                        if (!allPending.Any())
                        {
                            Console.WriteLine("No pending fines found.");
                        }
                        else
                        {
                            foreach (var f in allPending) 
                                Console.WriteLine($"ID: {f.Id} | Member: {f.Member.FullName} | Amount: ₹{f.Amount}");
                        }
                        break;
                }
            }
            else
            {
                Console.WriteLine("1. View My Fines");
                Console.WriteLine("2. Pay My Fine");
                Console.WriteLine("3. Back");
                Console.Write("Choice: ");
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "3": return;
                    case "1":
                        var history = _fineService.GetFineHistory(_currentMember!.Id);
                        if (!history.Any()) Console.WriteLine("No fines found.");
                        foreach (var f in history) Console.WriteLine($"ID: {f.Id} | Amount: ₹{f.Amount} | Paid: {f.IsPaid}");
                        break;
                    case "2":
                        int fid = GetValidatedInt("Fine ID to pay: ", 1, int.MaxValue);
                        _fineService.PayFine(fid);
                        Console.WriteLine("Fine marked as paid.");
                        break;
                }
            }
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }

       private void ReportMenu()
        {
            if (_currentMember?.Role != UserRole.Admin) { Unauthorized(); return; }

            while (true)
            {
                Console.WriteLine("\n--- Reports ---");
            Console.WriteLine("1. Currently Borrowed");
            Console.WriteLine("2. Overdue Books");
            Console.WriteLine("3. Pending Fines");
            Console.WriteLine("4. Most Borrowed");
            Console.WriteLine("5. Available Books by Category");
            Console.WriteLine("6. Member Borrowing History");
            Console.WriteLine("7. Back");
            Console.Write("Choice: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "7": return;
                case "1": _reportService.ShowBooksCurrentlyBorrowed(); break;
                case "2": _reportService.ShowOverdueBooks(); break;
                case "3": _reportService.ShowMembersWithPendingFines(); break;
                case "4": _reportService.ShowMostBorrowedBooks(); break;
                case "5": 
                    int catId = GetValidatedInt("Category ID (1:Fiction, 2:Science, 3:History, 4:Biography): ", 1, 4);
                    _reportService.ShowAvailableBooksByCategory(catId); 
                    break;
                case "6":
                    var mem = FindMemberBySearch();
                    if (mem != null) _reportService.ShowMemberBorrowingHistory(mem.Id);
                    break;
            }
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
    }
}
