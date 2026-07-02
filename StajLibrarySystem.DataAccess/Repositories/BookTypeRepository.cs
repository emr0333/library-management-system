using Microsoft.EntityFrameworkCore;
using StajLibrarySystem.Core;

namespace StajLibrarySystem.DataAccess.Repositories
{
    public class BookTypeRepository : IBookTypeRepository
    {
        private readonly AppDbContext _context;

        public BookTypeRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<BookType> GetAll()
        {
            return _context.BookTypes
                .Include(bt => bt.Books)
                .ToList();
        }

        public BookType? GetById(int id)
        {
            return _context.BookTypes
                .Include(bt => bt.Books)
                .FirstOrDefault(bt => bt.Id == id);
        }

        public void Add(BookType bookType)
        {
            _context.BookTypes.Add(bookType);
            _context.SaveChanges();
        }

        public void Update(BookType bookType)
        {
            _context.BookTypes.Update(bookType);
            _context.SaveChanges();
        }

        public void Delete(BookType bookType)
        {
            _context.BookTypes.Remove(bookType);
            _context.SaveChanges();
        }
    }
}