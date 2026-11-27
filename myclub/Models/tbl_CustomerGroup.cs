using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using myclub.Models;

namespace myClub.Models
{
    public class tbl_CustomerGroup
    {
        [Key]
        public int Id { get; set; }
        public int AdminId_FK { get; set; }

        public string Name { get; set; }
        public int? UpgradeGroup { get; set; }
        public int BuyPercent { get; set; }

        public int SubPercent { get; set; }

        public int MaxBuyDey { get; set; }
        public bool IsActive { get; set; }
        public int Cycle { get; set; }
        public int PriceToUpgrade { get; set; }
        public int? AutoSMS_FK{ get; set; }

        [ForeignKey("AdminId_FK")]
        public tbl_admin tbl_admin { get; set; }
        [ForeignKey("AutoSMS_FK")]
        public tbl_AutoSMS tbl_AutoSMS { get; set; }
        public ICollection<tbl_Customer> tbl_Customer { get; set; }
        public List<tbl_Buy> tbl_Buy { get; set; }
        public List<tbl_SentSMSToCustomer> tbl_SentSMSToCustomer { get; set; }
        public List<tbl_NotificationsToCustomer> tbl_NotificationsToCustomer { get; set; }
        public List<tbl_InvitationSetting> tbl_InvitationSetting { get; set; }

    }
}