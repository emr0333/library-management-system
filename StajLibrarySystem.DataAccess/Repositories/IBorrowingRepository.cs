using StajLibrarySystem.Core;

namespace StajLibrarySystem.DataAccess.Repositories
{
    public interface IBorrowingRepository
    {
        IEnumerable<Borrowing> GetAll();

        Borrowing? GetById(int id);

        IEnumerable<Borrowing> GetActiveBorrowingsByMemberId(int memberId);

        Borrowing? GetActiveBorrowingByBookId(int bookId);

        void Add(Borrowing borrowing);

        void Update(Borrowing borrowing);

        void Delete(Borrowing borrowing);
    }
}