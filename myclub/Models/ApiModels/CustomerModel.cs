using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models.ApiModels
{
    public class CustomerModel
    {
        public int Id { get; set; }
        [Display(Name = "نام")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Display(Name = "نام خانوادگی")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Family { get; set; }

        [Display(Name = "کد کاربری")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(40, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        [RegularExpression(@"^[a-zA-Z0-9]*$", ErrorMessage = "فاصله و حروف فارسی مجاز نیست")]

        public string Code { get; set; }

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

        
        public int? GroupId { get; set; }
        [Display(Name = "شماره ثابت")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Tell { get; set; }
        [DataType(DataType.EmailAddress,ErrorMessage ="لطفا یک ایمیل صحیح وارد کنید")]
        public string Email { get; set; }


        [Display(Name = "توضییحات")]
        [MaxLength(200, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]

        public string info { get; set; }


        public Int64 Credit { get; set; }
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string State { get; set; }
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]

        public string City { get; set; }
        [MaxLength(400, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]

        public string Extra { get; set; }
    }
}
