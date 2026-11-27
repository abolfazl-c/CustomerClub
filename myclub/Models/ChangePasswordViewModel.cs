using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class ChangePasswordViewModel
    {
        [Display(Name = "کلمه عبور فعلی")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(50, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        [MinLength(8, ErrorMessage = "نباید کمتر از {1} کاراکتر باشد")]
        [DataType(DataType.Password)]
        public string Currentpassword { get; set; }
        [Display(Name = "کلمه عبور")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(32, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        [MinLength(8, ErrorMessage = "نباید کمتر از {1} کاراکتر باشد")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Display(Name = "تکرار کلمه عبور")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(32, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        [MinLength(8, ErrorMessage = "نباید کمتر از {1} کاراکتر باشد")]
        [Compare("Password",ErrorMessage ="تکرار کلمه عبور یکی نیست")]
        [DataType(DataType.Password)]
        public string RePassword { get; set; }
    }
}
