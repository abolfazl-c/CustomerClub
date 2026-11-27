using myClub.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace myclub.Models
{
    public class tbl_SupportTicket
    {
        [Key]
        public int TicketID { get; set; }
        [Required]
        [MaxLength(50)]
        public string Title { get; set; }
        public int ContactMethod_FK { get; set; }
        [MaxLength(2000)]
        [Required]
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public int Admin_FK { get; set; }
        [ForeignKey("Admin_FK")]
        public tbl_admin tbl_admin { get; set; }
        [ForeignKey("ContactMethod_FK")]
        public tbl_ContactMethod tbl_ContactMethod { get; set; }

    }
}
