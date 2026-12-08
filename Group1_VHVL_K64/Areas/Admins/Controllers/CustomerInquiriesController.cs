using Group1_VHVL_K64.Areas.Admins.Models;
using Group1_VHVL_K64.Models.DBModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Group1_VHVL_K64.Areas.Admins.Controllers
{
    public class CustomerInquiriesController : AdminBaseController
    {
        private readonly HoangHoanFurnitureContext _context;

        public CustomerInquiriesController(HoangHoanFurnitureContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search)
        {
            IQueryable<CustomerInquiry> query = _context.CustomerInquiries.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                string keyword = search.Trim();
                query = query.Where(i =>
                    i.FullName.Contains(keyword) ||
                    i.Email.Contains(keyword) ||
                    i.Phone.Contains(keyword) ||
                    i.Content.Contains(keyword));

                ViewData["SearchKeyword"] = keyword;
            }

            List<CustomerInquiry> inquiries = await query
                .OrderByDescending(i => i.CreatedAt)
                .ThenByDescending(i => i.Id)
                .ToListAsync();

            return View(inquiries);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            CustomerInquiry? inquiry = await _context.CustomerInquiries.FindAsync(id);
            if (inquiry == null)
            {
                return NotFound();
            }

            return View(inquiry);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new AdminCustomerInquiryFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdminCustomerInquiryFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            CustomerInquiry inquiry = new CustomerInquiry
            {
                FullName = model.FullName.Trim(),
                Email = model.Email.Trim(),
                Phone = model.Phone.Trim(),
                Content = model.Content.Trim(),
                CreatedAt = DateTime.Now
            };

            _context.CustomerInquiries.Add(inquiry);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã thêm thông tin liên hệ thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            CustomerInquiry? inquiry = await _context.CustomerInquiries.FindAsync(id);
            if (inquiry == null)
            {
                return NotFound();
            }

            AdminCustomerInquiryFormViewModel model = MapEntityToForm(inquiry);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AdminCustomerInquiryFormViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            CustomerInquiry? inquiry = await _context.CustomerInquiries.FindAsync(id);
            if (inquiry == null)
            {
                return NotFound();
            }

            inquiry.FullName = model.FullName.Trim();
            inquiry.Email = model.Email.Trim();
            inquiry.Phone = model.Phone.Trim();
            inquiry.Content = model.Content.Trim();

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã cập nhật thông tin liên hệ thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            CustomerInquiry? inquiry = await _context.CustomerInquiries.FindAsync(id);
            if (inquiry == null)
            {
                return NotFound();
            }

            return View(inquiry);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            CustomerInquiry? inquiry = await _context.CustomerInquiries.FindAsync(id);
            if (inquiry == null)
            {
                return RedirectToAction(nameof(Index));
            }

            _context.CustomerInquiries.Remove(inquiry);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã xóa thông tin liên hệ.";
            return RedirectToAction(nameof(Index));
        }

        private static AdminCustomerInquiryFormViewModel MapEntityToForm(CustomerInquiry inquiry)
        {
            return new AdminCustomerInquiryFormViewModel
            {
                Id = inquiry.Id,
                FullName = inquiry.FullName,
                Email = inquiry.Email,
                Phone = inquiry.Phone,
                Content = inquiry.Content,
                CreatedAt = inquiry.CreatedAt
            };
        }
    }
}
