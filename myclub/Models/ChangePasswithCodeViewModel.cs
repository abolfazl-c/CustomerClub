using System.ComponentModel.DataAnnotations;

namespace myclub.Models
{
    public class ChangePasswithCodeViewModel
    {
        [Required(ErrorMessage = "این فیلد اجباری است")]
        public string Code { get; set; }
        [Required(ErrorMessage = "این فیلد اجباری است")]
        public string CaptchaCode { get; set; }
        [Display(Name = "کلمه عبور")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(32, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        [MinLength(8, ErrorMessage = "نباید کمتر از {1} کاراکتر باشد")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,15}$", ErrorMessage = "رمز عبور باید بین ۸ تا ۱۵ نویسه باشد و شامل حداقل یک حرف بزرگ، یک حرف کوچک و یک عدد باشد.")]
        public string Password { get; set; }
        [Display(Name = "تکرار کلمه عبور")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(32, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        [MinLength(8, ErrorMessage = "نباید کمتر از {1} کاراکتر باشد")]
        [Compare("Password", ErrorMessage = "تکرار کلمه عبور یکی نیست")]
        [DataType(DataType.Password)]
        public string RePassword { get; set; }
    }
}
