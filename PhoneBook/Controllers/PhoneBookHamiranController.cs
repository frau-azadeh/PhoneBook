using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneBook.Data;

namespace PhoneBook.Controllers
{
    public class PhoneBookHamiranController : Controller
    {
        private readonly PhoneBookHamiranDbContext _context;
        public PhoneBookHamiranController(PhoneBookHamiranDbContext context)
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
    }
}