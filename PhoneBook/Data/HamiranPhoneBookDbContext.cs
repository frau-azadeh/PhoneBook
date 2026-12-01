using Microsoft.EntityFrameworkCore;
using PhoneBook.Models.Hamiran;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PhoneBook.Data
{
    public class HamiranPhoneBookDbContext:DbContext
    {   public HamiranPhoneBookDbContext(DbContextOptions<HamiranPhoneBookDbContext> options): base(options) { }
        public DbSet<HamiranPhoneBookUser> Users { get; set; }
        public DbSet<HamiranPhoneBookUnit> Units { get; set; }
        public DbSet<HamiranPhoneBookEntry> Entries { get; set; }


    }
}
