using Microsoft.AspNetCore.Mvc;
using SLib23t1080073.BusinessLayer;
using SLib23t1080073.Models.Entities;

namespace SLib23t1080073.WebApp.Controllers
{
    public class PublisherController : Controller
    {
        private readonly PublisherService _publisherService;

        public PublisherController(PublisherService publisherService)
        {
            _publisherService = publisherService;
        }

        public async Task<IActionResult> Index()
        {
            var publishers = await _publisherService.ListAsync();
            return View(publishers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Publisher { IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Publisher publisher)
        {
            if (string.IsNullOrWhiteSpace(publisher.PublisherName))
            {
                ViewBag.Error = "Tên nhà xuất bản không được để trống.";
                return View(publisher);
            }

            if (!ModelState.IsValid)
                return View(publisher);

            try
            {
                await _publisherService.AddAsync(publisher);
                TempData["Success"] = "Thêm nhà xuất bản thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(publisher);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var publisher = await _publisherService.GetAsync(id);
            if (publisher == null)
                return NotFound();

            return View(publisher);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Publisher publisher)
        {
            if (string.IsNullOrWhiteSpace(publisher.PublisherName))
            {
                ViewBag.Error = "Tên nhà xuất bản không được để trống.";
                return View(publisher);
            }

            if (!ModelState.IsValid)
                return View(publisher);

            try
            {
                await _publisherService.UpdateAsync(publisher);
                TempData["Success"] = "Cập nhật nhà xuất bản thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(publisher);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var publisher = await _publisherService.GetAsync(id);
            if (publisher == null)
                return NotFound();

            return View(publisher);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _publisherService.DeleteAsync(id);
                TempData["Success"] = "Xóa nhà xuất bản thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
