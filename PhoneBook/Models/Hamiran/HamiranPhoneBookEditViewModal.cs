using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PhoneBook.Models.Hamiran
{
    public class HamiranPhoneBookEditViewModal
    {
        [Required]
        public string Id { get; set; }
        [Required]
        public long? Version { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Unit { get; set; }
        [Required(ErrorMessage ="شماره داخلی الزامی است")]
        [MaxLength(20, ErrorMessage ="شماره داخلی حداکثر 20 کاراکتر")]
        public string InternalPhone { get; set; }
        [MaxLength(30)] public string PhoneNumber { get; set; }
        [MaxLength(30)] public string MobileNumber { get; set; }
    }
}
