using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class SMSReminderViewModel
    {
        [MaxLength(50,ErrorMessage = "عنوان نباید بیشتر از {1} کاراکتر باشد")]
        [Display(Name = "عنوان پیامک یادآوری")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        public string Title { get; set; }
        [Display(Name = "متن پیامک یادآوری")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(300, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Text { get; set; }
        [Range(0,29)]
        public int Day { get; set; }
        [Range(0, 11)]
        public int Month { get; set; }
        [Range(0, 5)]
        public int year { get; set; }
        [Range(1, 4)]
        public int Times { get; set; }
        public List<tbl_SMSReminder> tbl_SMSReminder { get; set; }
    }
}
