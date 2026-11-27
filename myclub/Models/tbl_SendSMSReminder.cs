using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_SendSMSReminder
    {
        [Key]
        public int ID { get; set; }

        public int? Customer_FK{ get; set; }
        public int? Product_FK{ get; set; }
        public int? SMSReminder_FK { get; set; }
        public int? Buy_FK { get; set; }
        public int SentCount { get; set; }
        public string Date { get; set; }
        public bool IsActive { get; set; }
        [ForeignKey("Customer_FK")]
        public tbl_Customer tbl_Customer { get; set; }
        [ForeignKey("Product_FK")]
        public tbl_Product tbl_Product { get; set; }
        [ForeignKey("SMSReminder_FK")]
        public tbl_SMSReminder tbl_SMSReminder { get; set; }
        [ForeignKey("Buy_FK")]
        public tbl_Buy tbl_Buy { get; set; }
    }
}
