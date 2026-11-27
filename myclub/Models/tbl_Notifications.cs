using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_Notifications
    {
        [Key]
        public int Id { get; set; }
        public string Text { get; set; }
        public int? Admin_FK { get; set; }
        public bool IsBigAdminSend { get; set; }
        public bool IsGroup { get; set; }
        public bool SendToAll { get; set; }
        public DateTime DateSend { get; set; }
        public string HTML { get; set; }
        public bool IsActive { get; set; }

        [ForeignKey("Admin_FK")]
        public tbl_admin tbl_admin { get; set; }
        public List<tbl_NotificationsToCustomer> tbl_NotificationsToCustomer { get; set; }
    }
}
