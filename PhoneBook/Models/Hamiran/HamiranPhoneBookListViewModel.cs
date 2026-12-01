using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PhoneBook.Models.Hamiran
{
    public class HamiranPhoneBookListViewModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Unit { get; set; }
        public string InternalPhone { get; set; }
        public string PhoneNumber { get; set; }
        public string MobileNumber { get; set; }
        public string Sort { get; set; } = "last_asc";
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public int TotalCount { get; set; }
        public int TotalPages => Math.Max(1, (int)Math.Ceiling((double)TotalCount / PageSize));
        public List<PhoneBookHamiranEntry> Entries { get; set; } = new List<PhoneBookHamiranEntry>();

    }
}
