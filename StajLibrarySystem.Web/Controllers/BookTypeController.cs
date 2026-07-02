using Microsoft.AspNetCore.Mvc;
using StajLibrarySystem.Business.Services;
using StajLibrarySystem.Core;

namespace StajLibrarySystem.Application.Controllers
{
    public class BookTypeController : Controller
    {
        private readonly IBookTypeService _bookTypeService;

        public BookTypeController(IBookTypeService bookTypeService)
        {
            _bookTypeService = bookTypeService;
        }

        public IActionResult Index()
        {
            var bookTypes = _bookTypeService.GetAll();

            return View(bookTypes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(BookType bookType)
        {
            if (!ModelState.IsValid)
            {
                return View(bookType);
            }

            _bookTypeService.Add(bookType);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var bookType = _bookTypeService.GetById(id);

            if (bookType == null)
            {
                return NotFound();
            }

            return View(bookType);
        }

        [HttpPost]
        public IActionResult Edit(BookType bookType)
        {
            if (!ModelState.IsValid)
            {
                return View(bookType);
            }

            _bookTypeService.Update(bookType);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var bookType = _bookTypeService.GetById(id);

            if (bookType == null)
            {
                return NotFound();
            }

            return View(bookType);
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _bookTypeService.Delete(id);

            return RedirectToAction(nameof(Index));
        }
    }
}