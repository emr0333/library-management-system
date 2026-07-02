using StajLibrarySystem.Core;
using StajLibrarySystem.DataAccess.Repositories;

namespace StajLibrarySystem.Business.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IAuthorRepository _authorRepository;
        private readonly IBookTypeRepository _bookTypeRepository;

        public BookService(
            IBookRepository bookRepository,
            IAuthorRepository authorRepository,
            IBookTypeRepository bookTypeRepository)
        {
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
            _bookTypeRepository = bookTypeRepository;
        }

        public IEnumerable<Book> GetAll()
        {
            return _bookRepository.GetAll();
        }

        public Book? GetById(int id)
        {
            return _bookRepository.GetById(id);
        }

        
            public IEnumerable<Book> SearchByName(string? searchTerm)
        {
            var books = _bookRepository.GetAll();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return books;
            }

            searchTerm = searchTerm.Trim();

            if (searchTerm.Length == 1)
            {
                return books
                    .Where(book => book.Name.StartsWith(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return books
                .Where(book => book.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        

        public void Add(Book book)
        {
            ValidateBook(book);

            _bookRepository.Add(book);
        }

        public void Update(Book book)
        {
            ValidateBook(book);

            _bookRepository.Update(book);
        }

        public void Delete(int id)
        {
            var book = _bookRepository.GetById(id);

            if (book == null)
            {
                throw new InvalidOperationException("Book not found.");
            }

            _bookRepository.Delete(book);
        }

        private void ValidateBook(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Name))
            {
                throw new InvalidOperationException("Book name cannot be empty.");
            }

            if (book.PageCount <= 0)
            {
                throw new InvalidOperationException("Page count must be greater than zero.");
            }

            var author = _authorRepository.GetById(book.AuthorId);

            if (author == null)
            {
                throw new InvalidOperationException("Author not found.");
            }

            var bookType = _bookTypeRepository.GetById(book.BookTypeId);

            if (bookType == null)
            {
                throw new InvalidOperationException("Book type not found.");
            }
        }
    }
}