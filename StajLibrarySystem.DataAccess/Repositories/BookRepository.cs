using Microsoft.EntityFrameworkCore;
using StajLibrarySystem.Core;

namespace StajLibrarySystem.DataAccess.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;

        public BookRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Book> GetAll()
        {
            return _context.Books
                .Include(b => b.Author)
                .Include(b => b.BookType)
                .ToList();
        }

        public Book? GetById(int id)
        {
            return _context.Books
                .Include(b => b.Author)
                .Include(b => b.BookType)
                .FirstOrDefault(b => b.Id == id);
        }

        public void Add(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void Update(Book book)
        {
            var existingBook = _context.Books.FirstOrDefault(b => b.Id == book.Id);

            if (existingBook == null)
            {
                throw new InvalidOperationException("Book not found.");
            }

            existingBook.Name = book.Name;
            existingBook.PageCount = book.PageCount;
            existingBook.AuthorId = book.AuthorId;
            existingBook.BookTypeId = book.BookTypeId;

            _context.SaveChanges();
        }

        public void Delete(Book book)
        {
            _context.Books.Remove(book);
            _context.SaveChanges();
        }
    }
}