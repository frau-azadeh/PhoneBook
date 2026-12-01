using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace PhoneBook.Models.Hamiran
{
    [Table("AspNetUser", Schema="dbo")]
    public class HamiranPhoneBookUser
    {
        [Key]
        [Column("Id")]
        [MaxLength(450)]
        public string Id { get; set; }
        [Column("FirstName")]
        public string FirstName { get; set; }
        [Column("LastName")]
        public string LastName { get; set; }
        
    }
}
