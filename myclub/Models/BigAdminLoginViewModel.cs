using System.ComponentModel.DataAnnotations;

namespace myclub.Models
{
    public class BigAdminLoginViewModel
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
        [Required(ErrorMessage = "این فیلد اجباری است")]
        public string CaptchaCode { get; set; }
    }
}
