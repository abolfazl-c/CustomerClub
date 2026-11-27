using myclub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace myClub.Models
{
    public class tbl_Product
    {

        [Key]
        public int ProductID { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }

        public string Code { get; set; }

        public int PercentOff { get; set; }
        public bool IsActive { get; set; }
        public int Admin_Fk { get; set; }
        public bool Reserve { get; set; }
        public bool BuyOnline { get; set; }
        public int ReserveCount { get; set; }
        public int BuyOnlineCount { get; set; }
        public string Description { get; set; }
        public string ImageName { get; set; }
        public int? GroupId { get; set; }
        public int? SMSReminder_FK { get; set; }
        public bool UseGroupSMSReminder { get; set; }
        [ForeignKey("Admin_Fk")]
        public tbl_admin tbl_admin { get; set; }
        [ForeignKey("GroupId")]
        public tbl_ProductGroup tbl_ProductGroup { get; set; }
        [ForeignKey("SMSReminder_FK")]
        public tbl_SMSReminder tbl_SMSReminder { get; set; }
        public List<tbl_ProductToBuy> tbl_ProductToBuy { get; set; }
        public List<tbl_CustomerBuyOnline> tbl_CustomerBuyOnline { get; set; }
        public List<tbl_SendSMSReminder> tbl_SendSMSReminder { get; set; }

    }
}