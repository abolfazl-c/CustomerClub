using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using myclub.Models;

namespace myClub.Models
{
    public class tbl_Customer
    {
        [Key]

        public int CustomerID { get; set; }
        [Display(Name ="نام")]
        [Required (ErrorMessage ="مقداری برای {0} وارد نمایید")]
        [MaxLength (40,ErrorMessage ="نباید بیشتر از {1} کاراکتر باشد")]

        public string Name { get; set; }

        [Display(Name = "نام خانوادگی")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20,ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Family { get; set; }

        [Display(Name = "کد کاربری")]
        [MaxLength(40,ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Code { get; set; }

        [Display(Name = "شماره همراه")]
        [MaxLength(20,ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Mobile { get; set; }
        [Display(Name = "شماره همراه معرف")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string SubMobile { get; set; }

        [Display(Name = "تاریخ تولد")]
        public string Birth { get; set; }


        [Display(Name = "شماره ثابت")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Tell { get; set; }

        [Display(Name = "کلمه عبور")]
        //[Required (ErrorMessage ="مقداری برای {0} وارد نمایید")]

        [MaxLength(100, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]

        public string password { get; set; }
        [Display(Name = "فعال/غیرفعال")]

        public bool IsActive { get; set; }
        public bool GiftCart { get; set; }
        public string ExpiryDate { get; set; }


        [Display(Name = "ایمیل")]
        [MaxLength(200, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]

        public string Email { get; set; }

        [Display(Name = "توضییحات")]
        [MaxLength(200, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]

        public string info { get; set; }

        [Display(Name = "تاریخ ثبت")]
        //[Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]

        public string Date { get; set; }

        [Display(Name = "ساعت ثبت")]
        //[Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]

        public string time { get; set; }

        public bool Accepted { get; set; }
        [Display(Name = "اعتبار")]

        public decimal Price { get; set; }

        public int? Admin_FK { get; set; }
       
        public int? CustomerGroup_FK { get; set; }
        public int? addressFk { get; set; }

        public int LastNotification { get; set; }

        [ForeignKey("CustomerGroup_FK")]
        public tbl_CustomerGroup tbl_CustomerGroup { get; set; }
        public ICollection<tbl_Images> Imagess { get; set; }
        [ForeignKey("addressFk")]
        public tbl_Address address { get; set; }
        public ICollection<tbl_Buy> tbl_Buy { get; set; }
        public List<tbl_SendSmsCode> tbl_SendSmsCode { get; set; }
        [ForeignKey("Admin_FK")]
        public tbl_admin tbl_admin { get; set; }
        public List<tbl_SentSMSToCustomer> tbl_SentSMSToCustomer { get; set; }

        public List<tbl_FieldToCustomer> tbl_FieldToCustomer { get; set; }
        public List<tbl_NotificationsToCustomer> tbl_NotificationsToCustomer { get; set; }
        public List<tbl_CustomerBuyOnline> tbl_CustomerBuyOnline { get; set; }
        public List<tbl_SendSMSReminder> tbl_SendSMSReminder { get; set; }
        public List<tbl_RequestBuy> tbl_RequestBuy { get; set; }

    }
}