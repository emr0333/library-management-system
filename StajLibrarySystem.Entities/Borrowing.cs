using System;

namespace StajLibrarySystem.Core
{
    public class Borrowing
    {
        public int Id { get; set; }

        public int BookId { get; set; }

        public Book Book { get; set; } = null!; // Navigation property

        public int MemberId { get; set; }

        public Member Member { get; set; } = null!; // Navigation property

        public DateTime BorrowDate { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public bool IsReturned { get; set; }

        public decimal FineAmount { get; set; }
    }
}