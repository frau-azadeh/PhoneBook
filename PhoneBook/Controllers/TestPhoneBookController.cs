using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneBook.Data;
using PhoneBook.Models;

namespace PhoneBook.Controllers
{
    public class TestPhoneBookController : Controller
    {
        private readonly TestPhoneBookDbContext _context;

        public TestPhoneBookController(TestPhoneBookDbContext context)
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
            await LoadCreateOptionsAsync();
            return View(new TestCreatePhoneBookEntryViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TestCreatePhoneBookEntryViewModel model)
        {
            if (!ModelState.IsValid)
                return await ShowCreateFormAsync(model);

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
                ModelState.AddModelError("", "شخص یا واحد انتخاب‌شده معتبر نیست.");
                return await ShowCreateFormAsync(model);
            }

            // در این تمرین، Id رکورد دفترچه برابر Id کاربر است.
            if (await _context.Entries.AnyAsync(x => x.Id == user.Id))
            {
                ModelState.AddModelError("", "این شخص قبلاً در دفترچه ثبت شده است.");
                return await ShowCreateFormAsync(model);
            }

            string unitName = string.IsNullOrWhiteSpace(unit.Title)
                ? unit.FullName
                : unit.Title;

            string internalPhone = model.InternalPhone?.Trim();
            string phoneNumber = model.PhoneNumber?.Trim();
            string mobileNumber = model.MobileNumber?.Trim();

            if (!FitsDatabaseColumns(
                user, unitName, internalPhone, phoneNumber, mobileNumber))
            {
                ModelState.AddModelError("", "نام، واحد یا شماره‌ها با محدودیت‌های جدول سازگار نیستند.");
                return await ShowCreateFormAsync(model);
            }

            var entry = new TestPhoneBookEntry
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Unit = unitName,
                InternalPhone = internalPhone,
                PhoneNumber = phoneNumber,
                MobileNumber = mobileNumber,
                IsDeleted = false,
                Version = 1,
                CreatedAt = DateTime.UtcNow,
                CreatedByUserId = null
            };

            _context.Entries.Add(entry);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private static bool FitsDatabaseColumns(
            TestPhoneBookUser user,
            string unitName,
            string internalPhone,
            string phoneNumber,
            string mobileNumber)
        {
            return user.FirstName.Length <= 100
                && user.LastName.Length <= 100
                && !string.IsNullOrWhiteSpace(unitName)
                && unitName.Length <= 150
                && !string.IsNullOrWhiteSpace(internalPhone)
                && internalPhone.Length <= 20
                && (phoneNumber == null || phoneNumber.Length <= 30)
                && (mobileNumber == null || mobileNumber.Length <= 30);
        }

        private async Task<IActionResult> ShowCreateFormAsync(
            TestCreatePhoneBookEntryViewModel model)
        {
            await LoadCreateOptionsAsync();
            return View("Create", model);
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