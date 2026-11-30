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
     
           
     
        //read and show( name and unit ) in page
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

            return View(new PhoneBookHamiranCreateViewModel());
        }

    }
}