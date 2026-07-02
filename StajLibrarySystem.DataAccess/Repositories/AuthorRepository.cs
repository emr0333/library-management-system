using Microsoft.EntityFrameworkCore;
using StajLibrarySystem.Core;

namespace StajLibrarySystem.DataAccess.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly AppDbContext _context;

        public AuthorRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Author> GetAll()
        {
            return _context.Authors
                .Include(a => a.Books)
                .ToList();
        }

        public Author? GetById(int id)
        {
            return _context.Authors
                .Include(a => a.Books)
                .FirstOrDefault(a => a.Id == id);
        }

        public void Add(Author author)
        {
            _context.Authors.Add(author);
            _context.SaveChanges();
        }

        public void Update(Author author)
        {
            _context.Authors.Update(author);
            _context.SaveChanges();
        }

        public void Delete(Author author)
        {
            _context.Authors.Remove(author);
            _context.SaveChanges();
        }
    }
}