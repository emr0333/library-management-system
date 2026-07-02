using System.Collections.Generic;

namespace StajLibrarySystem.Core
{
    public class Book
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int PageCount { get; set; }

        public int AuthorId { get; set; }

        public Author Author { get; set; } = null!; // Navigation property

        public int BookTypeId { get; set; }

        public BookType BookType { get; set; } = null!; // Navigation property

        public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>(); // Navigation property, 1-N ilişki
    }
}