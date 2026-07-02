using StajLibrarySystem.Core;

namespace StajLibrarySystem.Business.Services
{
    public interface IBookService
    {
        IEnumerable<Book> GetAll();

        Book? GetById(int id);

        IEnumerable<Book> SearchByName(string? searchTerm);

        void Add(Book book);

        void Update(Book book);

        void Delete(int id);
    }
}