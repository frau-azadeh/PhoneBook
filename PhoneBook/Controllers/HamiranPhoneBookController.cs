using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneBook.Data;
using PhoneBook.Models.Hamiran;

namespace PhoneBook.Controllers
{
    public class HamiranPhoneBookController : Controller
    {
        private readonly HamiranPhoneBookDbContext _db;
        public HamiranPhoneBookController(HamiranPhoneBookDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> Index(HamiranPhoneBookListViewModel filter)
        {
            return View(await ListAsync(filter));
        }
        private async Task<HamiranPhoneBookListViewModel> ListAsync(HamiranPhoneBookListViewModel filter)
        {
            filter.Entries = await _db.Entries
                .Where(x => !x.IsDeleted)
                .ToListAsync();
            filter.TotalCount = filter.Entries.Count;
            return filter;
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Export()
        {
            return Content("Export ok");
        }
    }
}


