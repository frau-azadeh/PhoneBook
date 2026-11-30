using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PhoneBook.Models
{
    public class PhoneBookHamiranCreateViewModel
    {
        [Required(ErrorMessage="شخص را انتخاب کنید.")]
        public string UserId { get; set; }
        [Required(ErrorMessage ="واحد را انتخاب کنید.")]
        public int? UnitId { get; set; }
        [Required(ErrorMessage ="شماره داخلی را وارد کنید.")]
        [MaxLength(20,ErrorMessage ="تلفن حداکثر 20 کاراکتر است")]
        public string PhoneNumber { get; set; }

        [MaxLength(30, ErrorMessage = "موبایل حداکثر 30 کاراکتر است")]
        public string MobileNumber { get; set; }
    }
}
