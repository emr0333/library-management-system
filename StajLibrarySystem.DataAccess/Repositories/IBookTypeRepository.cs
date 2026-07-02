using StajLibrarySystem.Core;

namespace StajLibrarySystem.DataAccess.Repositories
{
    public interface IBookTypeRepository
    {
        IEnumerable<BookType> GetAll();

        BookType? GetById(int id);

        void Add(BookType bookType);

        void Update(BookType bookType);

        void Delete(BookType bookType);
    }
}