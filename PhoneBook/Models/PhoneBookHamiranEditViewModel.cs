using System.ComponentModel.DataAnnotations;

namespace PhoneBook.Models
{
    // ۲. فرم ویرایش فقط شماره ها را تغییر می دهد.
    public class PhoneBookHamiranEditViewModel
    {
        [Required] public string Id { get; set; }
        [Required] public long? Version { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Unit { get; set; }
        [Required(ErrorMessage = "شماره داخلی الزامی است.")]
        [MaxLength(20, ErrorMessage = "شماره داخلی حداکثر ۲۰ کاراکتر است.")]
        public string InternalPhone { get; set; }
        [MaxLength(30)] public string PhoneNumber { get; set; }
        [MaxLength(30)] public string MobileNumber { get; set; }
    }
}
