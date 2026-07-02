using StajLibrarySystem.Core;
using StajLibrarySystem.DataAccess.Repositories;

namespace StajLibrarySystem.Business.Services
{
    public class BorrowingService : IBorrowingService
    {
        private const int MaxActiveBorrowLimit = 5;
        private const decimal DailyFineAmount = 10;

        private readonly IBorrowingRepository _borrowingRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IMemberRepository _memberRepository;

        public BorrowingService(
            IBorrowingRepository borrowingRepository,
            IBookRepository bookRepository,
            IMemberRepository memberRepository)
        {
            _borrowingRepository = borrowingRepository;
            _bookRepository = bookRepository;
            _memberRepository = memberRepository;
        }

        public void BorrowBook(int memberId, int bookId)
        {
            var member = _memberRepository.GetById(memberId);

            if (member == null)
            {
                throw new InvalidOperationException("Member not found.");
            }

            var book = _bookRepository.GetById(bookId);

            if (book == null)
            {
                throw new InvalidOperationException("Book not found.");
            }

            var activeBorrowingForBook = _borrowingRepository.GetActiveBorrowingByBookId(bookId);

            if (activeBorrowingForBook != null)
            {
                throw new InvalidOperationException("This book is currently borrowed by another member.");
            }

            int activeBorrowCount = _borrowingRepository
                .GetActiveBorrowingsByMemberId(memberId)
                .Count();

            if (activeBorrowCount >= MaxActiveBorrowLimit)
            {
                throw new InvalidOperationException("A member can borrow a maximum of 5 books at the same time. One of the currently borrowed books must be returned before borrowing a new book.");
            }

            var borrowing = new Borrowing
            {
                BookId = bookId,
                MemberId = memberId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14),
                IsReturned = false,
                FineAmount = 0
            };

            _borrowingRepository.Add(borrowing);
        }

        public void ReturnBook(int bookId)
        {
            var borrowing = _borrowingRepository.GetActiveBorrowingByBookId(bookId);

            if (borrowing == null)
            {
                throw new InvalidOperationException("No active borrowing record was found for this book.");
            }

            DateTime returnDate = DateTime.Now;

            borrowing.ReturnDate = returnDate;
            borrowing.IsReturned = true;
            borrowing.FineAmount = CalculateFine(borrowing.DueDate, returnDate);

            _borrowingRepository.Update(borrowing);
        }

        public decimal CalculateFine(DateTime dueDate, DateTime returnDate)
        {
            if (returnDate.Date <= dueDate.Date)
            {
                return 0;
            }

            int lateDays = (returnDate.Date - dueDate.Date).Days;

            return lateDays * DailyFineAmount;
        }
        public IEnumerable<Borrowing> GetAll()
        {
            return _borrowingRepository.GetAll();
        }

        public Borrowing? GetById(int id)
        {
            return _borrowingRepository.GetById(id);
        }
    }
}