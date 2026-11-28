using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneBook.Data;
using PhoneBook.Models;

namespace PhoneBook.Controllers
{
    public class ExamPhoneBookController : Controller
    {
        private readonly ExamPhoneBookDbContext _context;
        public ExamPhoneBookController(ExamPhoneBookDbContext context)
        {
            _context = context;
        }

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
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var users = await _context.Users
                .AsNoTracking()
                .Where(x => x.FirstName != null && x.LastName != null)
                .OrderBy(x => x.FirstName)
                .ThenBy(x => x.LastName)
                .ToListAsync();
            var units = await _context.Units
                .AsNoTracking()
                .Where(x => x.Title != null || x.FullName != null)
                .OrderBy(x => x.Title)
                .ToListAsync();
            ViewBag.Users = users;
            ViewBag.Units = units;

            return View(new ExamCreatePhoneBookEntryViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExamCreatePhoneBookEntryViewModel model)
        {
            // ۱. بررسی فیلدهای [Required] در ViewModel
            if (!ModelState.IsValid)
            {
                await LoadCreateOptionsAsync();
                return View(model);
            }

            // ۲. بررسی انتخاب‌ها با دادهٔ واقعی دیتابیس
            var user = await _context.Users
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.Id == model.UserId);

            var unit = await _context.Units
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.Id == model.UnitId.Value);

            if (user == null || unit == null ||
                string.IsNullOrWhiteSpace(user.FirstName) ||
                string.IsNullOrWhiteSpace(user.LastName))
            {
                ModelState.AddModelError("", "کاربر یا واحد انتخاب‌شده معتبر نیست.");
                await LoadCreateOptionsAsync();
                return View(model);
            }

            // ۳. در این تمرین شناسهٔ رکورد دفترچه همان شناسهٔ کاربر است
            var alreadyExists = await _context.Entries
                .AnyAsync(x => x.Id == user.Id);

            if (alreadyExists)
            {
                ModelState.AddModelError("", "این کاربر قبلاً در دفترچه ثبت شده است.");
                await LoadCreateOptionsAsync();
                return View(model);
            }

            var unitName = string.IsNullOrWhiteSpace(unit.Title)
                ? unit.FullName
                : unit.Title;

            // ۴. بررسی اندازه‌ها مطابق ستون‌های جدول
            if (string.IsNullOrWhiteSpace(unitName) ||
                user.FirstName.Length > 100 ||
                user.LastName.Length > 100 ||
                unitName.Length > 150 ||
                string.IsNullOrWhiteSpace(model.InternalPhone) ||
                model.InternalPhone.Trim().Length > 20 ||
                model.PhoneNumber?.Trim().Length > 30 ||
                model.MobileNumber?.Trim().Length > 30)
            {
                ModelState.AddModelError("", "اطلاعات واردشده با محدودیت‌های دفترچه تلفن سازگار نیست.");
                await LoadCreateOptionsAsync();
                return View(model);
            }

            // ۵. تبدیل دادهٔ فرم و جدول‌های انتخابی به رکورد دفترچه
            var entry = new ExamPhoneBookEntry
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

            // ۶. ثبت در دیتابیس
            _context.Entries.Add(entry);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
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