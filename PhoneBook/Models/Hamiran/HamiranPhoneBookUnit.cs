using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace PhoneBook.Models.Hamiran
{
    [Table("TM_AllJobs", Schema="dbo")]
    public class HamiranPhoneBookUnit
    {
        [Key]
        [Column("Job_Id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Column("Job_Title")]
        public string Title { get; set; }
        [Column("Job_Full_Name")]
        public string FullName { get; set; }
    }
}
