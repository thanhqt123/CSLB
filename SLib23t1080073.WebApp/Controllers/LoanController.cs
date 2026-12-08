using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SLib23t1080073.BusinessLayer;
using SLib23t1080073.Models.DTOs;

namespace SLib23t1080073.WebApp.Controllers
{
    public class LoanController : Controller
    {
        private readonly LoanService _loanService;

        public LoanController(LoanService loanService)
        {
            _loanService = loanService;
        }

        private async Task LoadCreateViewDataAsync()
        {
            ViewBag.Members = await _loanService.ListMembersForLoanAsync();
            ViewBag.AvailableCopies = await _loanService.ListAvailableBookCopiesAsync();
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search = null, string? status = null)
        {
            ViewBag.Search = search;
            ViewBag.Status = status;

            var loans = await _loanService.ListAsync(search, status);
            return View(loans);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCreateViewDataAsync();
            return View(new CreateLoanRequestDto
            {
                BorrowedAt = DateTime.Now
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateLoanRequestDto request)
        {
            try
            {
                var employeeIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(employeeIdClaim, out var employeeId) && employeeId > 0)
                {
                    request.EmployeeId = employeeId;
                }

                var loanId = await _loanService.CreateLoanAsync(request);
                TempData["Success"] = "Lập phiếu mượn sách thành công!";
                return RedirectToAction(nameof(Details), new { id = loanId });
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                await LoadCreateViewDataAsync();
                return View(request);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var detail = await _loanService.GetDetailAsync(id);
                if (detail == null)
                    return NotFound();

                return View(detail);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                await _loanService.CancelLoanAsync(id);
                TempData["Success"] = "Hủy phiếu mượn thành công và đã hoàn trả trạng thái bản sao sách!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
