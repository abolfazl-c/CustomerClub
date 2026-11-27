using Microsoft.AspNetCore.Mvc;
using myclub.Models;
using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.DTOs.Admin
{
    public class AddCustomerViewModel
    {
        public int Id { get; set; }
        [Display(Name = "نام")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Name { get; set; }

        [Display(Name = "نام خانوادگی")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Family { get; set; }

        [Display(Name = "کد کاربری")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(40, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]

        public string Code { get; set; }

        [Display(Name = "شماره همراه")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        [RegularExpression(@"^(?:0|98|\+98|\+980|0098|098|00980)?(9\d{9})$", ErrorMessage = "لطفا فرمت صحیح را وارد کنید")]
        public string Mobile { get; set; }
        [Display(Name = "شماره همراه معرف")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string SubMobile { get; set; }
        [Display(Name = "تاریخ تولد")]
        [Remote(action: "CheckBirthDay", controller: "Home")]
        public string Birth { get; set; }

        [Display(Name = "شماره ثابت")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Tell { get; set; }

        [Display(Name = "کلمه عبور")]
        //[Required (ErrorMessage ="مقداری برای {0} وارد نمایید")]

        [MaxLength(100, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]

        public string password { get; set; }

        public bool IsActive { get; set; }
        public string CustomerGroup { get; set; }

        [Display(Name = "ایمیل")]
        [MaxLength(200, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]

        public string Email { get; set; }


        [Display(Name = "توضییحات")]
        [MaxLength(200, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]

        public string info { get; set; }


        public Int64 Price { get; set; }

        public List<tbl_CustomerGroup> ListCustomerGroup { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Extra { get; set; }
        public string ImageName { get; set; }

        public List<tbl_CustomField> tbl_CustomField { get; set; }

        public List<string> CustomValues { get; set; }

        public List<tbl_Customer> tbl_Customer { get; set; }
    }
    public class AddCustomerGroupViewModel
    {

        [Required(ErrorMessage = "این فیلد اجباری است")]
        [MinLength(3, ErrorMessage = "نباید کمتر از 3 کاراکتر باشد")]
        [MaxLength(50, ErrorMessage = "نباید بیشتر از 50 کاراکتر باشد")]
        public string Name { get; set; }

        public string UpgradeGroup { get; set; }
        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int BuyPercent { get; set; }
        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int SubPercent { get; set; }
        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int MaxBuyDey { get; set; }
        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int PriceToUpgrade { get; set; }
        public int Id { get; set; }
        public List<tbl_CustomerGroup> ListCustomerGroup { get; set; }
        [Required(ErrorMessage = "این فیلد اجباری است")]
        [Range(0, int.MaxValue, ErrorMessage = "لطفا عدد صحیحی وارد کنید")]
        public int Cycle { get; set; }
        [Display(Name = "پیامک خودکار")]
        public string AutoSMS { get; set; }
        public List<tbl_AutoSMS> AutoSMSList { get; set; }

    }
    public class AddGiftCardViewModel
    {
        [Display(Name = "نام")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(40, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]

        public string Name { get; set; }

        [Display(Name = "نام خانوادگی")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Family { get; set; }

        [Display(Name = "کد کاربری")]
        [Required(ErrorMessage = "مقداری برای {0} وارد نمایید")]
        [MaxLength(40, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string Code { get; set; }
        public int Price { get; set; }
        [Remote(action: "CheckExpiryDate", controller: "Home")]
        public string ExpiryDate { get; set; }
        public List<tbl_Customer> tbl_Customer { get; set; }

    }
}
