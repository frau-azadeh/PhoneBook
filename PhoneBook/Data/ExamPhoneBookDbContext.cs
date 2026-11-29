using Microsoft.EntityFrameworkCore;
using PhoneBook.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PhoneBook.Data
{
    public class ExamPhoneBookDbContext: DbContext
    {
        public ExamPhoneBookDbContext(DbContextOptions<ExamPhoneBookDbContext> options) : base(options) { }
        public DbSet<ExamPhoneBookEntry> Entries { get; set; }
        public DbSet<ExamPhoneBookUnit> Units { get; set; }
        public DbSet<ExamPhoneBookUser> Users { get; set; }
    }
}
