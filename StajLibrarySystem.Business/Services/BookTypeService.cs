using StajLibrarySystem.Core;
using StajLibrarySystem.DataAccess.Repositories;

namespace StajLibrarySystem.Business.Services
{
    public class BookTypeService : IBookTypeService
    {
        private readonly IBookTypeRepository _bookTypeRepository;

        public BookTypeService(IBookTypeRepository bookTypeRepository)
        {
            _bookTypeRepository = bookTypeRepository;
        }

        public IEnumerable<BookType> GetAll()
        {
            return _bookTypeRepository.GetAll();
        }

        public BookType? GetById(int id)
        {
            return _bookTypeRepository.GetById(id);
        }

        public void Add(BookType bookType)
        {
            ValidateBookType(bookType);

            _bookTypeRepository.Add(bookType);
        }

        public void Update(BookType bookType)
        {
            ValidateBookType(bookType);

            _bookTypeRepository.Update(bookType);
        }

        public void Delete(int id)
        {
            var bookType = _bookTypeRepository.GetById(id);

            if (bookType == null)
            {
                throw new InvalidOperationException("Book type not found.");
            }

            _bookTypeRepository.Delete(bookType);
        }

        private static void ValidateBookType(BookType bookType)
        {
            if (string.IsNullOrWhiteSpace(bookType.Name))
            {
                throw new InvalidOperationException("Book type name cannot be empty.");
            }
        }
    }
}