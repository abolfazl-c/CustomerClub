using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class SendSMSToAllCustomerViewModel
    {
        [Display(Name = "متن پیام")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(300, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string SMSText { get; set; }
        public int CustomersCount { get; set; }
    }
}
