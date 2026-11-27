using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using myClub.Models;

namespace myclub.Models
{
    public class CashierLoginViewModel
    {
        [Required]
        public string UserName { get; set; }
        [Required]
        public string AdminUsername { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Display(Name = "کپچا")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        public string CaptchaCode { get; set; }
    }
}
