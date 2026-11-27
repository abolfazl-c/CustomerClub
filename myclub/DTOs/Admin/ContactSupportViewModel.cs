using myclub.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace myclub.DTOs.Admin
{
    public class ContactSupportViewModel
    {
        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(50, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Title { get; set; }
        [Display(Name = "توضیحات")]
        [MaxLength(2000,ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        public string Description { get; set; }
        [Display(Name = "راه تماس با شما جهت پیگیری")]
        public int ContactMethod { get; set; }
        public List<tbl_ContactMethod> ContactMethodList { get; set; }
    }
}
