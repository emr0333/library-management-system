using StajLibrarySystem.Core;

namespace StajLibrarySystem.DataAccess.Repositories
{
    public interface IAuthorRepository
    {
        IEnumerable<Author> GetAll();

        Author? GetById(int id);

        void Add(Author author);

        void Update(Author author);

        void Delete(Author author);
    }
}