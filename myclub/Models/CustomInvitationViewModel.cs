using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class CustomInvitationViewModel
    {
        [Display(Name = "نام")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }
        [Display(Name = "نام خانوادگی")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Family { get; set; }
        [Display(Name = "شماره موبایل")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        [RegularExpression(@"^(?:0|98|\+98|\+980|0098|098|00980)?(9\d{9})$", ErrorMessage = "لطفا فرمت صحیح را وارد کنید")]
        public string Mobile { get; set; }
        [Display(Name = "تاریخ تولد")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]

        public string BirthDay { get; set; }
        public List<string> CustomValues { get; set; }
        public List<tbl_CustomerStorageSetting> CustomerStorageSettings { get; set; }
    }
}
