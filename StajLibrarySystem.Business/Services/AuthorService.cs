using StajLibrarySystem.Core;
using StajLibrarySystem.DataAccess.Repositories;

namespace StajLibrarySystem.Business.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;

        public AuthorService(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        public IEnumerable<Author> GetAll()
        {
            return _authorRepository.GetAll();
        }

        public Author? GetById(int id)
        {
            return _authorRepository.GetById(id);
        }

        public void Add(Author author)
        {
            ValidateAuthor(author);

            _authorRepository.Add(author);
        }

        public void Update(Author author)
        {
            ValidateAuthor(author);

            _authorRepository.Update(author);
        }

        public void Delete(int id)
        {
            var author = _authorRepository.GetById(id);

            if (author == null)
            {
                throw new InvalidOperationException("Author not found.");
            }

            _authorRepository.Delete(author);
        }

        private static void ValidateAuthor(Author author)
        {
            if (string.IsNullOrWhiteSpace(author.FirstName))
            {
                throw new InvalidOperationException("Author first name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(author.LastName))
            {
                throw new InvalidOperationException("Author last name cannot be empty.");
            }
        }
    }
}