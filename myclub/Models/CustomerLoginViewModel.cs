using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace myclub.Models
{
    public class CustomerLoginViewModel
    {
        [Required(ErrorMessage = "این فیلد اجباری است")]
        [RegularExpression(@"^(?:0|98|\+98|\+980|0098|098|00980)?(9\d{9})$", ErrorMessage = "لطفا فرمت صحیح را وارد کنید")]
        public string Mobile { get; set; }
        
    }
}
