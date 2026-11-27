using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_SentSMSToCustomer
    {
        public int Id { get; set; }
        public int? CustomerGroup_FK { get; set; }
        public int? Customer_FK { get; set; }
        public int? SentSMS_FK { get; set; }

        [ForeignKey("CustomerGroup_FK")]
        public tbl_CustomerGroup tbl_CustomerGroup { get; set; }
        [ForeignKey("Customer_FK")]
        public tbl_Customer tbl_Customer { get; set; }
        [ForeignKey("SentSMS_FK")]
        public tbl_SentSMS tbl_SentSMS { get; set; }


    }
}
