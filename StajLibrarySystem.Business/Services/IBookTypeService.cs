using StajLibrarySystem.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StajLibrarySystem.Business.Services
{
    public interface IBookTypeService
    {
        IEnumerable<BookType> GetAll();

        BookType? GetById(int id);

        void Add(BookType bookType);

        void Update(BookType bookType);

        void Delete(int id);

    }
}
