using Microsoft.AspNetCore.Mvc;
using StajLibrarySystem.Business.Services;

namespace StajLibrarySystem.Application.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMemberService _memberService;
        private readonly IBookService _bookService;
        private readonly IBorrowingService _borrowingService;

        public HomeController(
            ILogger<HomeController> logger,
            IMemberService memberService,
            IBookService bookService,
            IBorrowingService borrowingService)
        {
            _logger = logger;
            _memberService = memberService;
            _bookService = bookService;
            _borrowingService = borrowingService;
        }

        public IActionResult Index()
        {
            var members = _memberService.GetAll();
            var books = _bookService.GetAll();
            var borrowings = _borrowingService.GetAll();

            ViewBag.TotalMembers = members.Count();
            ViewBag.TotalBooks = books.Count();
            ViewBag.ActiveBorrowings = borrowings.Count(borrowing => !borrowing.IsReturned);
            ViewBag.ReturnedBorrowings = borrowings.Count(borrowing => borrowing.IsReturned);

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}