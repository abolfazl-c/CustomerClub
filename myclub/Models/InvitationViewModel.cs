using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class InvitationViewModel
    {
        [Display(Name = "نام")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Display(Name = "نام خانوادگی")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Family { get; set; }

        [Display(Name = "شماره همراه")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        [RegularExpression(@"^(?:0|98|\+98|\+980|0098|098|00980)?(9\d{9})$", ErrorMessage = "لطفا فرمت صحیح را وارد کنید")]
        public string Mobile { get; set; }
        [Display(Name = "شماره همراه معرف")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string SubMobile { get; set; }
        [Display(Name = "تاریخ تولد")]
        public string Birth { get; set; }

        [Display(Name = "شماره ثابت")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Tell { get; set; }


        public bool IsActive { get; set; }

        [Display(Name = "ایمیل")]
        [MaxLength(200, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]

        public string Email { get; set; }


        [Display(Name = "توضییحات")]
        [MaxLength(200, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]

        public string info { get; set; }
        public List<tbl_CustomField> tbl_CustomField { get; set; }

        public List<string> CustomValues { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Extra { get; set; }
    }
}
