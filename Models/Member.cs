using System;
using System.Collections.Generic;

namespace LibraryManagementSystem.Models
{
    public partial class Member
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;
        public MembershipType MembershipType { get; set; }
        public MemberStatus Status { get; set; } = MemberStatus.Active;
        public DateTime JoinedDate { get; set; } = DateTime.UtcNow;

        public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
        public ICollection<Fine> Fines { get; set; } = new List<Fine>();
    }
}
