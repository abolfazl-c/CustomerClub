using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using myclub.Models;

namespace myClub.Models
{
    public class tbl_admin
    {
        [Key]

        public int AdminID { get; set; }
        [Display(Name = "نام ")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Display(Name = "نام خانوادگی")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Family { get; set; }


        [Display(Name = "نام کاربری")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string UserName { get; set; }


        [Display(Name = "کلمه عبور")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(100, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Password { get; set; }
        public string LastSentbirthday { get; set; }
        public bool IsActive { get; set; }
        public string ShopName { get; set; }
        public string Date { get; set; }
        public int CustomerLimit { get; set; }
        public int CashierLimit { get; set; }
        public int SMSLimit { get; set; }
        public int? SMSSetting_FK { get; set; }
        public int? InvitationSetting_FK { get; set; }
        public int LastNotification { get; set; }
        public bool Demo{ get; set; }
        public string PhoneNumber { get; set; }
        public string ValidationCode { get; set; }
        public string SMSUsername { get; set; }
        public string SMSPassword { get; set; }
        public string SMSSenderNumber { get; set; }
        public ICollection<tbl_CustomerGroup> tbl_CustomerGroup { get; set; }

        public ICollection<tbl_Cashier> tbl_Cashier { get; set; }
        public ICollection<tbl_Product> tbl_Product { get; set; }
        public ICollection<tbl_ProductGroup> tbl_ProductGroup { get; set; }
        public ICollection<tbl_Buy> tbl_Buy { get; set; }
        public List<tbl_Customer> tbl_Customer { get; set; }
        [ForeignKey("SMSSetting_FK")]

        public tbl_SMSSetting tbl_SMSSetting { get; set; }
        public List<tbl_SentSMS> tbl_SentSMS { get; set; }
        public List<tbl_CustomField> tbl_CustomField { get; set; }
        public List<tbl_Notifications> tbl_Notifications { get; set; }
        public List<tbl_NotificationsToCustomer> tbl_NotificationsToCustomer { get; set; }
        public List<tbl_AccountRenewal> tbl_AccountRenewal { get; set; }
        public List<tbl_CustomerStorageSetting> tbl_CustomerStorageSetting { get; set; }
        public List<tbl_CustomerBuyOnline> tbl_CustomerBuyOnline { get; set; }
        public List<tbl_SMSReminder> tbl_SMSReminder { get; set; }
        public List<tbl_RequestBuy> tbl_RequestBuy { get; set; }
        public List<tbl_AutoSMS> tbl_AutoSMS { get; set; }
        public List<tbl_SupportTicket> tbl_SupportTicket { get; set; }
        public List<tbl_AdminCode> tbl_AdminCode { get; set; }
        
        [ForeignKey("InvitationSetting_FK")]

        public tbl_InvitationSetting tbl_InvitationSetting { get; set; }

    }
}