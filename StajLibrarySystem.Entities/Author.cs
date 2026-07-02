using System.Collections.Generic;

namespace StajLibrarySystem.Core
{
    public class Author
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public ICollection<Book> Books { get; set; } = new List<Book>(); // Navigation property, 1-N ilişki
    }
}