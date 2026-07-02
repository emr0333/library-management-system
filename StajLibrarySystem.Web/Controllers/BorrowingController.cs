using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StajLibrarySystem.Business.Services;

namespace StajLibrarySystem.Application.Controllers
{
    public class BorrowingController : Controller
    {
        private readonly IBorrowingService _borrowingService;
        private readonly IMemberService _memberService;
        private readonly IBookService _bookService;

        public BorrowingController(
            IBorrowingService borrowingService,
            IMemberService memberService,
            IBookService bookService)
        {
            _borrowingService = borrowingService;
            _memberService = memberService;
            _bookService = bookService;
        }

        public IActionResult Index()
        {
            var borrowings = _borrowingService.GetAll();

            return View(borrowings);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadDropdowns();

            return View();
        }

       
        [HttpPost]
        public IActionResult Create(int memberId, int bookId)
        {
            try
            {
                _borrowingService.BorrowBook(memberId, bookId);


                TempData["SuccessMessage"] = "Book borrowed successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                LoadDropdowns();

                return View();
            }
        }

        
        [HttpPost]
        
        public IActionResult Return(int bookId)
        {
            try
            {
                _borrowingService.ReturnBook(bookId);

                TempData["SuccessMessage"] = "Book returned successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }

        private void LoadDropdowns()
        {
            ViewBag.Members = new SelectList(
                _memberService.GetAll(),
                "Id",
                "LastName"
            );

            ViewBag.Books = new SelectList(
                _bookService.GetAll(),
                "Id",
                "Name"
            );
        }
    }
}