using Microsoft.EntityFrameworkCore;
using PhoneBook.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PhoneBook.Data
{
    public class TestPhoneBookDbContext: DbContext
    {
        public TestPhoneBookDbContext(DbContextOptions<TestPhoneBookDbContext>options): base(options) { }
        public DbSet<TestPhoneBookUser> Users { get; set; }
        public DbSet<TestPhoneBookUnit> Units { get; set; }
        public DbSet<TestPhoneBookEntry>Entries { get; set; }
    }
}
