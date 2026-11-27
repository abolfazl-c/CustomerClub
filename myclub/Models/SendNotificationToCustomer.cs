using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class SendNotificationToCustomer
    {
        [Display(Name = "متن پیام")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(2000, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string SMSText { get; set; }
        public List<tbl_Customer> Customers { get; set; }
        [Required(ErrorMessage = "یک یا چند گروه را انتخاب کنید")]
        public List<int> SelectedCustomers { get; set; }
    }
}
