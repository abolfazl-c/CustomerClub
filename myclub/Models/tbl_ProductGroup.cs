using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using myclub.Models;

namespace myClub.Models
{
    public class tbl_ProductGroup
    {
        [Key]
        public int ProductGroupID { get; set; }

        public string Name { get; set; }
        public int PercentOff { get; set; }
        public string Date { get; set; }
        public int Admin_FK { get; set; }
        public bool DateActive { get; set; }
        public bool IsActive { get; set; }
        public List<tbl_Product> tbl_Product { get; set; }
        public int? SMSReminder_FK { get; set; }
        [ForeignKey("Admin_FK")]
        public tbl_admin tbl_admin { get; set; }
        [ForeignKey("SMSReminder_FK")]
        public tbl_SMSReminder tbl_SMSReminder { get; set; }
    }
}