using Microsoft.AspNetCore.Mvc;
using SLib23t1080073.BusinessLayer;
using SLib23t1080073.Models.Constant;
using SLib23t1080073.WebApp.Models;
using System.Diagnostics;

namespace SLib23t1080073.WebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly BookService _bookService;
        private readonly AuthorService _authorService;
        private readonly PublisherService _publisherService;
        private readonly LoanService _loanService;

        public HomeController(
            BookService bookService,
            AuthorService authorService,
            PublisherService publisherService,
            LoanService loanService)
        {
            _bookService = bookService;
            _authorService = authorService;
            _publisherService = publisherService;
            _loanService = loanService;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _bookService.ListAsync();
            var authors = await _authorService.ListAsync();
            var publishers = await _publisherService.ListAsync();
            var loans = await _loanService.ListAsync();
            var availableCopies = await _loanService.ListAvailableBookCopiesAsync();

            ViewBag.TotalBooks = books.Count;
            ViewBag.TotalAuthors = authors.Count;
            ViewBag.TotalPublishers = publishers.Count;
            ViewBag.AvailableCopiesCount = availableCopies.Count;
            ViewBag.ActiveLoansCount = loans.Count(l => l.LoanStatus == DatabaseConstant.LOANS_LOANSTATUS_ACTIVE);
            ViewBag.OverdueItemsCount = loans.Sum(l => l.OverdueItems);
            ViewBag.RecentLoans = loans.Take(6).ToList();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
