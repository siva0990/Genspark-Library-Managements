namespace LibraryManagementSystem.Models
{
    public enum MembershipType
    {
        Basic,
        Student,
        Premium
    }

    public enum MemberStatus
    {
        Active,
        Inactive,
        Deactivated
    }

    public enum BookStatus
    {
        Available,
        Borrowed,
        Damaged,
        Unavailable
    }

    public enum BorrowingStatus
    {
        Active,
        Returned
    }

    public enum UserRole
    {
        Admin,
        User
    }
}
