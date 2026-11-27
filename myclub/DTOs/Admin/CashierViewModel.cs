using myclub.Models;
using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.DTOs.Admin
{
    public class CashierViewModel
    {

        [Display(Name = "نام")]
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
        [MaxLength(40, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]

        public string Pass { get; set; }


        [Display(Name = "سمت همکار")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(40, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Position { get; set; }
        public int Id { get; set; }

        public List<tbl_Cashier> Cashiers { get; set; }

        public bool ToCustomer { get; set; }
        public bool ToCustomerGroup { get; set; }
        public bool ToBuy { get; set; }
        public bool ToReportBuy { get; set; }
        public bool ToReportCustomer { get; set; }
        public bool ToProduct { get; set; }
        public bool ToProductGroup { get; set; }
        public bool ToCashier { get; set; }
        public bool ToSMS { get; set; }


    }
}
