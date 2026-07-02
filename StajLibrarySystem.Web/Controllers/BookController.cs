using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StajLibrarySystem.Business.Services;
using StajLibrarySystem.Core;

namespace StajLibrarySystem.Application.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IAuthorService _authorService;
        private readonly IBookTypeService _bookTypeService;

        public BookController(
            IBookService bookService,
            IAuthorService authorService,
            IBookTypeService bookTypeService)
        {
            _bookService = bookService;
            _authorService = authorService;
            _bookTypeService = bookTypeService;
        }

        public IActionResult Index(string? searchTerm)
        {
            var books = _bookService.SearchByName(searchTerm);

            ViewBag.SearchTerm = searchTerm;

            return View(books);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadDropdowns();

            return View();
        }

        [HttpPost]
        
        public IActionResult Create(Book book)
        {
            ModelState.Remove("Author");
            ModelState.Remove("BookType");
            ModelState.Remove("Borrowings");

            if (!ModelState.IsValid)
            {
                LoadDropdowns();

                return View(book);
            }

            _bookService.Add(book);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var book = _bookService.GetById(id);

            if (book == null)
            {
                return NotFound();
            }

            LoadDropdowns();

            return View(book);
        }

        [HttpPost]
        public IActionResult Edit(Book book)
        {
            ModelState.Remove("Author");
            ModelState.Remove("BookType");
            ModelState.Remove("Borrowings");

            if (!ModelState.IsValid)
            {
                LoadDropdowns();

                return View(book);
            }

            _bookService.Update(book);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var book = _bookService.GetById(id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _bookService.Delete(id);

            return RedirectToAction(nameof(Index));
        }

        private void LoadDropdowns()
        {
            ViewBag.Authors = new SelectList(
                _authorService.GetAll(),
                "Id",
                "LastName"
            );

            ViewBag.BookTypes = new SelectList(
                _bookTypeService.GetAll(),
                "Id",
                "Name"
            );
        }
    }
}