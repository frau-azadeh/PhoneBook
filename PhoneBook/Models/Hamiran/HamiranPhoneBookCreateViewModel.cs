using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PhoneBook.Models.Hamiran
{
    public class HamiranPhoneBookCreateViewModel
    {
        [Required(ErrorMessage="شخص را انتخاب کنید.")]
        public string UserId { get; set; }
        [Required(ErrorMessage ="واحد را انتخاب کنید")]
        public int? UintId { get; set; }
        [Required(ErrorMessage ="شماره داخلی را وارد کنید")]
        [MaxLength(20, ErrorMessage ="داخلی حداکثر 20 کاراکتر است")]
        public string InternalPhone { get; set; }
        [MaxLength(30, ErrorMessage ="تلفن حداکثر 30 کاراکتر است")]
        public string PhoneNumber { get; set; }
        [MaxLength(30, ErrorMessage ="موبایل حداکثر 30 کاراکتر است")]
        public string MobileNumber { get; set; }
    }
}
