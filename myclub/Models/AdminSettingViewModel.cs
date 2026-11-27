using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class AdminSettingViewModel
    {
        [Display(Name = "نام ")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Display(Name = "نام خانوادگی")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Family { get; set; }


        [Display(Name = "نام کاربری")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string UserName { get; set; }

        [Display(Name = "نام فروشگاه")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(30, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string ShopName { get; set; }
    }
}
