using Microsoft.EntityFrameworkCore;
using StajLibrarySystem.Core;

namespace StajLibrarySystem.DataAccess.Repositories
{
    public class BorrowingRepository : IBorrowingRepository
    {
        private readonly AppDbContext _context;

        public BorrowingRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Borrowing> GetAll()
        {
            return _context.Borrowings
                .Include(borrowing => borrowing.Book)
                .Include(borrowing => borrowing.Member)
                .ToList();
        }

        public Borrowing? GetById(int id)
        {
            return _context.Borrowings
                .Include(borrowing => borrowing.Book)
                .Include(borrowing => borrowing.Member)
                .FirstOrDefault(borrowing => borrowing.Id == id);
        }

        public IEnumerable<Borrowing> GetActiveBorrowingsByMemberId(int memberId)
        {
            return _context.Borrowings
                .Include(borrowing => borrowing.Book)
                .Include(borrowing => borrowing.Member)
                .Where(borrowing => borrowing.MemberId == memberId && !borrowing.IsReturned)
                .ToList();
        }
        
        public Borrowing? GetActiveBorrowingByBookId(int bookId)
        {
            return _context.Borrowings
                .Include(borrowing => borrowing.Book)
                .Include(borrowing => borrowing.Member)
                .FirstOrDefault(borrowing => borrowing.BookId == bookId && !borrowing.IsReturned);
        }

        public void Add(Borrowing borrowing)
        {
            _context.Borrowings.Add(borrowing);
            _context.SaveChanges();
        }

        public void Update(Borrowing borrowing)
        {
            _context.Borrowings.Update(borrowing);
            _context.SaveChanges();
        }

        public void Delete(Borrowing borrowing)
        {
            _context.Borrowings.Remove(borrowing);
            _context.SaveChanges();
        }

    }
}
