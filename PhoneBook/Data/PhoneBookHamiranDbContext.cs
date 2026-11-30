using Microsoft.EntityFrameworkCore;
using PhoneBook.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PhoneBook.Data
{
    public class PhoneBookHamiranDbContext:DbContext
    {
        public PhoneBookHamiranDbContext(DbContextOptions<PhoneBookHamiranDbContext> options) : base(options)
        { }
            public DbSet<PhoneBookHamiranUser> Users { get; set; }
            public DbSet<PhoneBookHamiranEntry> Entries { get; set; }
            public DbSet<PhoneBookHamiranUnit> Units { get; set; }
    }
}
