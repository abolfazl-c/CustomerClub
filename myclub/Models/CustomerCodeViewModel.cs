using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class CustomerCodeViewModel
    {
        [Required(ErrorMessage = "این فیلد اجباری است")]
        public string Code { get; set; }
        [Required(ErrorMessage = "این فیلد اجباری است")]
        public string CaptchaCode { get; set; }

    }
}
