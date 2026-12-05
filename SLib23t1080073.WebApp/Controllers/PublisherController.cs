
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
            return View();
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
    }
}
