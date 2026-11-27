using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using myclub.Models;

namespace myClub.Models
{
    public class tbl_Buy
    {

        [Key]

        public int CashID { get; set; }

        public int CustomerID_FK { get; set; }

        public int? CashierId { get; set; }

        [Display(Name = "آخرین تغییرات")]

        public string CashierEdit { get; set; }

        [Display(Name = "مبلغ خرید")]
        public decimal Cash { get; set; }
        public Int64 ReceivedCash { get; set; }
        public Int64 SubPrice { get; set; }
        public int? SubId { get; set; }
        public int? CustomerGroupId { get; set; }
        public string CustomerGroupName { get; set; }
        [Display(Name = "تاریخ ثبت")]
        public string Date { get; set; }
        public string time { get; set; }

        [Display(Name = "شماره فاکتور حسابداری")]
        
        public string FactorNumber { get; set; }
        public bool UseCredit { get; set; }
        public int? Admin_FK { get; set; }
        public bool IsActive { get; set; }
        public bool SaveProductOffToCard { get; set; }
        public bool DisableDiscount { get; set; }
        public bool BuybyCustomer { get; set; }
        [ForeignKey("Admin_FK")]
        public tbl_admin tbl_admin { get; set; }
        [ForeignKey("CustomerID_FK")]
        public tbl_Customer tbl_Customer { get; set; }
        public List<tbl_ProductToBuy> tbl_ProductToBuy { get; set; }
        [ForeignKey("CustomerGroupId")]
        public tbl_CustomerGroup tbl_CustomerGroup { get; set; }
        [ForeignKey("CashierId")]
        public tbl_Cashier tbl_Cashier { get; set; }
        public List<tbl_SendSMSReminder> tbl_SendSMSReminder { get; set; }


    }
}