using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_SMSReminder
    {
        [Key]
        public int ID { get; set; }
        public int Admin_FK { get; set; }
        public string Title { get; set; }
        public string Text { get; set; }
        public bool IsActive { get; set; }
        public int Days { get; set; }
        public int Times { get; set; }

        [ForeignKey("Admin_FK")]
        public tbl_admin tbl_admin { get; set; }
        public List<tbl_ProductGroup> tbl_ProductGroup { get; set; }
        public List<tbl_Product> tbl_Product { get; set; }
        public List<tbl_SendSMSReminder> tbl_SendSMSReminder { get; set; }
    }
}
