using System.Collections.Generic;

namespace StajLibrarySystem.Core
{
    public class BookType
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<Book> Books { get; set; } = new List<Book>(); // Navigation property, 1-N ilişki
    }
}