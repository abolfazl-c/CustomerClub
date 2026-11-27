using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_SentSMS
    {
        public int Id { get; set; }
        public string SMSText { get; set; }
        public DateTime DateSend { get; set; }
        public bool IsGroup { get; set; }
        public bool IsAutomatic { get; set; }
        public int? AdminId { get; set; }
        public bool SendToAll { get; set; }
        public List<tbl_SentSMSToCustomer> tbl_SentSMSToCustomer { get; set; }
        [ForeignKey("AdminId")]
        public tbl_admin tbl_admin { get; set; }

    }
}
