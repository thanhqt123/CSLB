using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SLib23t1080073.BusinessLayer;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.WebApp.Controllers
{
    public class BookController : Controller
    {
        private readonly BookService _bookService;

        public BookController(BookService bookService)
        {
            _bookService = bookService;
        }

        private async Task LoadDropDownsAsync(int? selectedPublisherId=null, int? selectedLanguageId = null)
        {
            var publishers = await _bookService.ListPublisherAsync();
            var languages = await _bookService.ListLanguagesAsync();

            ViewBag.Publishers = new SelectList(publishers, "PublisherId", "PublisherName", selectedPublisherId);
            ViewBag.Languages = new SelectList(languages, "LanguageId", "LanguageName", selectedLanguageId);
        }

        public async Task<IActionResult> Index()
        {
            var books = await _bookService.ListAsync();
            return View(books);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropDownsAsync();
            return View(new Book { IsActive=true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            try
            {
                await _bookService.AddAsync(book);
                TempData["Success"] = "Thêm sách mới thành công!";
                TempData["Success"] = "Thêm sách mới thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch(Exception ex)
            {
                ViewBag.Error = ex.Message;
                await LoadDropDownsAsync(book.PublisherId, book.LanguageId);
                return View(book);
            }
        }

    }
}
