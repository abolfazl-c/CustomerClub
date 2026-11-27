using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_NotificationsToCustomer
    {
        [Key]
        public int Id { get; set; }
        public int? CustomerGroup_FK { get; set; }
        public int? Customer_FK { get; set; }
        public int? SendToAdmin_FK { get; set; }
        public int? Notifications_FK { get; set; }
        
        public bool SendToAll { get; set; }

        [ForeignKey("CustomerGroup_FK")]
        public tbl_CustomerGroup tbl_CustomerGroup { get; set; }
        [ForeignKey("Customer_FK")]
        public tbl_Customer tbl_Customer { get; set; }
        [ForeignKey("Notifications_FK")]
        public tbl_Notifications tbl_Notifications { get; set; }
        [ForeignKey("SendToAdmin_FK")]
        public tbl_admin tbl_admin { get; set; }
    }
}
