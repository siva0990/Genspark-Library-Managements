using System;

namespace LibraryManagementSystem.Exceptions
{
    public class BorrowingLimitException : LibraryException
    {
        public BorrowingLimitException(string message) : base(message)
        {
        }
    }
}
