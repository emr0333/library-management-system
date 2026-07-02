using StajLibrarySystem.Core;

namespace StajLibrarySystem.Business.Services
{
    public interface IBorrowingService
    {
        IEnumerable<Borrowing> GetAll();

        Borrowing? GetById(int id);

        void BorrowBook(int memberId, int bookId);

        void ReturnBook(int bookId);

        decimal CalculateFine(DateTime dueDate, DateTime returnDate);
    }
}