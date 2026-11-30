using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneBook.Data;
using PhoneBook.Models;

namespace PhoneBook.Controllers
{
    public class PhoneBookHamiranController : Controller
    {
        private readonly PhoneBookHamiranDbContext _context;

        public PhoneBookHamiranController(PhoneBookHamiranDbContext context)
        {
            _context = context;
        }

        // ۱. نمایش لیست: فقط رکوردهای ثبت‌شده و حذف‌نشدهٔ دفترچه
        public async Task<IActionResult> Index()
        {
            var entries = await _context.Entries
                .AsNoTracking()
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.LastName)
                .ThenBy(x => x.FirstName)
                .ToListAsync();

            return View(entries);
        }

        // ۲. بازکردن فرم: نام‌ها و واحدها را برای انتخاب آماده می‌کند
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCreateOptionsAsync();
            return View(new PhoneBookHamiranCreateViewModel());
        }

        // ۳. دریافت فرم و ثبت شماره
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PhoneBookHamiranCreateViewModel model)
        {
            // ۳-۱. بررسی فیلدهای اجباری و طول شماره‌ها در ViewModel
            if (!ModelState.IsValid)
            {
                await LoadCreateOptionsAsync();
                return View(model);
            }

            // ۳-۲. پیدا کردن شخص و واحد با شناسه‌های ارسال‌شده از فرم
            var user = await _context.Users.FindAsync(model.UserId);
            var unit = await _context.Units.FindAsync(model.UnitId.Value);

            if (user == null || unit == null)
            {
                ModelState.AddModelError("", "شخص یا واحد انتخاب‌شده پیدا نشد.");
                await LoadCreateOptionsAsync();
                return View(model);
            }

            // ۳-۳. در این تمرین، شناسهٔ رکورد دفترچه همان شناسهٔ شخص است.
            // بررسی می‌کنیم این شناسه از قبل در جدول دفترچه وجود نداشته باشد.
            if (await _context.Entries.AnyAsync(x => x.Id == user.Id))
            {
                ModelState.AddModelError("", "این شخص قبلاً در دفترچه ثبت شده است.");
                await LoadCreateOptionsAsync();
                return View(model);
            }

            // ۳-۴. داده‌هایی که قرار است در جدول دفترچه ذخیره شوند
            string unitName = string.IsNullOrWhiteSpace(unit.Title)
                ? unit.FullName
                : unit.Title;

            if (string.IsNullOrWhiteSpace(user.FirstName) ||
                string.IsNullOrWhiteSpace(user.LastName) ||
                user.FirstName.Length > 100 ||
                user.LastName.Length > 100 ||
                (!string.IsNullOrWhiteSpace(unitName) && unitName.Length > 150))
            {
                ModelState.AddModelError("", "نام شخص یا نام واحد برای دفترچه معتبر نیست.");
                await LoadCreateOptionsAsync();
                return View(model);
            }

            var entry = new PhoneBookHamiranEntry
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Unit = unitName,
                InternalPhone = model.InternalPhone.Trim(),
                PhoneNumber = model.PhoneNumber?.Trim(),
                MobileNumber = model.MobileNumber?.Trim(),
                IsDeleted = false,
                Version = 1,
                CreatedAt = DateTime.UtcNow,
                CreatedByUserId = null
            };

            // ۳-۵. ذخیرهٔ رکورد در TM_PhoneBookEntry
            _context.Entries.Add(entry);
            await _context.SaveChangesAsync();

            // ۳-۶. بازکردن دوبارهٔ لیست؛ Index رکورد جدید را از جدول می‌خواند
            return RedirectToAction(nameof(Index));
        }

        // ۴. گزینه‌های فرم؛ هم هنگام بازکردن فرم و هم پس از خطا لازم‌اند
        private async Task LoadCreateOptionsAsync()
        {
            ViewBag.Users = await _context.Users
                .AsNoTracking()
                .Where(x => x.FirstName != null && x.LastName != null)
                .OrderBy(x => x.FirstName)
                .ThenBy(x => x.LastName)
                .ToListAsync();

            ViewBag.Units = await _context.Units
                .AsNoTracking()
                .Where(x => x.Title != null || x.FullName != null)
                .OrderBy(x => x.Title)
                .ToListAsync();
        }
    }
}