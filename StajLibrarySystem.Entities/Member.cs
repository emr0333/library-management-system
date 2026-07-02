using System.Collections.Generic;

namespace StajLibrarySystem.Core
{
    public class Member
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>(); // Navigation property, 1-N ilişki
    }
}