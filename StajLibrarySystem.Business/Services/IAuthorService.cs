using StajLibrarySystem.Core;

namespace StajLibrarySystem.Business.Services
{
    public interface IAuthorService
    {
        IEnumerable<Author> GetAll();

        Author? GetById(int id);

        void Add(Author author);

        void Update(Author author);

        void Delete(int id);
    }
}