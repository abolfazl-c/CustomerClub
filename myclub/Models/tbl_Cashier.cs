using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using myclub.Models;

namespace myClub.Models
{
    public class tbl_Cashier
    {   
        [Key]   
        public int CashierID { get; set; }


        [Display(Name ="نام")]
        [Required (ErrorMessage ="مقداری برای {0} وارد نمایید")]
        [MaxLength(20,ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }


        [Display(Name ="نام خانوادگی")]
        [Required (ErrorMessage ="مقداری برای {0} وارد نمایید")]
        [MaxLength(20,ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Family { get; set; }


        [Display(Name ="نام کاربری")]
        [Required (ErrorMessage ="مقداری برای {0} وارد نمایید")]
        [MaxLength(20,ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string UserName { get; set; }


        [Display(Name ="کلمه عبور")]
        [Required (ErrorMessage ="مقداری برای {0} وارد نمایید")]
        [MaxLength(40,ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Pass { get; set; }

        public bool IsActive { get; set; }


        [Display(Name = "سمت همکار")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(40, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Position { get; set; }

        public int Admin_FK { get; set; }
        public bool ToCustomer { get; set; }
        public bool ToCustomerGroup { get; set; }
        public bool ToCashier { get; set; }
        public bool ToBuy { get; set; }
        public bool ToReportBuy { get; set; }
        public bool ToReportCustomer { get; set; }
        public bool ToProduct { get; set; }
        public bool ToProductGroup { get; set; }
        public bool ToSMS { get; set; }

        [ForeignKey("Admin_FK")]
        public tbl_admin tbl_admin { get; set; }
        public List<tbl_Buy> tbl_Buy { get; set; }
        public List<tbl_CustomerBuyOnline> tbl_CustomerBuyOnline { get; set; }
    }
}