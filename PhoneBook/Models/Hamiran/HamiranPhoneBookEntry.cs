using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace PhoneBook.Models.Hamiran
{
    [Table("TM_PhoneBookEntry", Schema="dbo")]
    public class HamiranPhoneBookEntry
    {
        [Key,Column("PBE_Id"), MaxLength(450)]
        public string Id { get; set; }
        [Required, Column("PBE_FirstName"), MaxLength(100)]
        public string FirstName { get; set; }
        [Required, Column("PBE_LastName"), MaxLength(100)]
        public string LastName { get; set; }
        [Column("PBE_Unit"), MaxLength(150)]
        public string Unit { get; set; }
        [Required, Column("PBE_InternalPhone"), MaxLength(20)]
        public string InternalPhone { get; set; }
        [Column("PBE_PhoneNumber"),MaxLength(30)]
        public string PhoneNumber { get; set; }
        [Column("PBE_MobileNumber"), MaxLength(30)]
        public string MobileNumber { get; set; }
        [Column("PBE_Is_deleted")]
        public bool IsDeleted { get; set; }
        [ConcurrencyCheck, Column("PBE_Version")]
        public long Version { get; set; }
        [Column("PBE_CreatedAt")]
        public DateTime CreatedAt { get; set; }
        [Column("pbe_CreatedByUserId_Fk"),MaxLength(450)]
        public string CreatedByUserId { get; set; }
    }
}
