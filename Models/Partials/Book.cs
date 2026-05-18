namespace LibraryManagementSystem.Models
{
    public partial class Book
    {
        public override string ToString()
        {
            return $"[Book] ID: {Id} | Title: {Title} | Author: {Author}";
        }
    }
}
