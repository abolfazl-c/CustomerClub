using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class LoginViewModel
    {

        [Display(Name = "نام کاربری")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string UserName { get; set; }


        [Display(Name = "کلمه عبور")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(32, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Display(Name = "کپچا")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        public string CaptchaCode { get; set; }
    }
}
