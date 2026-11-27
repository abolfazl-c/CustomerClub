using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class NikSMSViewModel
    {
        [Display(Name ="نام کاربری")]
        [MaxLength(300)]
        public string SMSUsername { get; set; }
        [Display(Name = "کلمه عبور")]
        [MaxLength(300)]
        public string SMSPassword { get; set; }
        [Display(Name = "شماره ارسال")]
        [MaxLength(300)]
        public string SMSSenderNumber { get; set; }
    }
}
