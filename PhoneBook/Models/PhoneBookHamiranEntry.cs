using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace PhoneBook.Models
{[Table("TM_PhoneBookEntry", Schema="dbo")]
    public class PhoneBookHamiranEntry
    {
        [Key]
        [Column("PBE_Id")]
        [Required]
        [MaxLength(450)]
        public string Id { get; set; }

        [Column("PBE_FirstName")]
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }

        [Column("PBE_LastName")]
        [Required]
        [MaxLength(100)]
        public string LastName { get; set; }

        [Column("PBE_Unit")]
        [MaxLength(150)]
        public string Unit { get; set; }

        [Column("PBE_InternalPhone")]
        [Required]
        [MaxLength(20)]
        public string InternalPhone { get; set; }

        [Column("PBE_PhoneNumber")]
        [MaxLength(30)]
        public string PhoneNumber { get; set; }

        [Column("PBE_MobileNumber")]
        [MaxLength(30)]
        public string MobileNumber { get; set; }

        [Column("PBE_Is_deleted")]
        public string IsDeleted { get; set; }

        [Column("PBE_Version")]
        public long Version { get; set; }

        [Column("PBE_CreatedAt")]
        public DateTime CreatedAt { get; set; }

        [Column("PBE_CreatedByUserId_Fk")]
        [MaxLength(450)]
        public string CreatedByUserId { get; set; }
    }
}
