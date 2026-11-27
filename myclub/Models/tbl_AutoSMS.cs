using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_AutoSMS
    {
        [Key]
        public int ID { get; set; }
        [Display(Name ="عنوان")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(50, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Title { get; set; }
        [Display(Name = "پیامک ثبت کاربر")]
        [MaxLength(300, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string AddCustomerTxt { get; set; }
        [Display(Name = "پیامک خرید با اعتبار")]
        [MaxLength(300, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string BuyCardTxt { get; set; }
        [Display(Name = "پیامک خرید نقدی")]
        [MaxLength(300, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string BuyCashTxt { get; set; }
        [Display(Name = "پیامک تولد")]
        [MaxLength(300, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string BirthDayTxt { get; set; }
        public bool IsActive { get; set; }
        public int Admin_Fk { get; set; }
        [ForeignKey("Admin_Fk")]
         public tbl_admin tbl_admin { get; set; }

        public List<tbl_CustomerGroup> tbl_CustomerGroup { get; set; }
    }
}
