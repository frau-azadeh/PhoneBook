using System.ComponentModel.DataAnnotations;

namespace PhoneBook.Models
{
    public class PhoneBookHamiranCreateViewModel
    {
        [Required(ErrorMessage = "شخص را انتخاب کنید.")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "واحد را انتخاب کنید.")]
        public int? UnitId { get; set; }

        [Required(ErrorMessage = "شماره داخلی را وارد کنید.")]
        [MaxLength(20, ErrorMessage = "شماره داخلی حداکثر ۲۰ کاراکتر است.")]
        public string InternalPhone { get; set; }

        [MaxLength(30, ErrorMessage = "تلفن حداکثر ۳۰ کاراکتر است.")]
        public string PhoneNumber { get; set; }

        [MaxLength(30, ErrorMessage = "موبایل حداکثر ۳۰ کاراکتر است.")]
        public string MobileNumber { get; set; }
    }
}