using System;

namespace LibraryManagementSystem.Exceptions
{
    public class MemberValidationException : LibraryException
    {
        public MemberValidationException(string message) : base(message)
        {
        }
    }
}
