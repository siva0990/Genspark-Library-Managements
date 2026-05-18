using System;

namespace LibraryManagementSystem.Exceptions
{
    public class BookUnavailableException : LibraryException
    {
        public BookUnavailableException(string message) : base(message)
        {
        }
    }
}
