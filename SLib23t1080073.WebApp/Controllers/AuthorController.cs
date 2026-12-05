
using Microsoft.AspNetCore.Mvc;
using SLib23t1080073.BusinessLayer;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.WebApp.Controllers
{
    public class AuthorController : Controller
    {
        private readonly AuthorService _authorService;

        public AuthorController(AuthorService authorService)
        {
            _authorService = authorService;
        }

        public async Task<IActionResult> Index()
        {
            var authors = await _authorService.ListAsync();
            return View(authors);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Author author)
        {
            try
            {
                await _authorService.AddAsync(author);
                TempData["Success"] = "Thêm tác giả thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(author);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var authors = await _authorService.ListAsync();
            var author = authors.FirstOrDefault(x => x.AuthorId == id);

            if (author == null)
                return NotFound();

            return View(author);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Author author)
        {
            try
            {
                await _authorService.UpdateAsync(author);
                TempData["Success"] = "Cập nhật tác giả thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(author);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var authors = await _authorService.ListAsync();
            var author = authors.FirstOrDefault(x => x.AuthorId == id);

            if (author == null)
                return NotFound();

            return View(author);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _authorService.DeleteAsync(id);
                TempData["Success"] = "Xóa tác giả thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
