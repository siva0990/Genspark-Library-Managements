namespace LibraryManagementSystem.Models
{
    public partial class Member
    {
        public override string ToString()
        {
            return $"[Member] ID: {Id} | Name: {FullName} | Status: {Status} | Type: {MembershipType}";
        }
    }
}
