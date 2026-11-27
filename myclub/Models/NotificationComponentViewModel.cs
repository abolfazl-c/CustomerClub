using myClub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class NotificationComponentViewModel
    {
        public bool NewNotif { get; set; }
        public List<tbl_NotificationsToCustomer> tbl_NotificationsToCustomer { get; set; }
        public tbl_Customer Customer { get; set; }
    }
}
