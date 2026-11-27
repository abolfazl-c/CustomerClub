using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace myclub.Models
{
    public class tbl_ContactMethod
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public ICollection<tbl_SupportTicket> tbl_SupportTicket { get; set; }


    }
}
