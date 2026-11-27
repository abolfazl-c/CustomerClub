using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class NotificationsToAdminsViewModel
    {
        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(200, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Title { get; set; }
        [Display(Name = "بدنه اعلان")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        public string HTML { get; set; }
        public List<tbl_admin> Admins { get; set; }
        public List<int> SelectedAdmins { get; set; }
    }
}
