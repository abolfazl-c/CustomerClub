using Microsoft.AspNetCore.Http;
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
    public class ProductViewModel
    {
        [Required(ErrorMessage = "این فیلد اجباری است")]
        [Display(Name = "نام محصول")]
        [MaxLength(50, ErrorMessage = "نباید بیشتر از 50 کاراکتر باشد")]
        [MinLength(3, ErrorMessage = "نباید کمتر از 3 کاراکتر باشد")]
        public string Name { get; set; }
        [Required(ErrorMessage = "این فیلد اجباری است")]
        [Display(Name = "قیمت محصول")]
        public int Price { get; set; }
        [Display(Name = "کد شناسایی محصول")]
        [MaxLength(25, ErrorMessage = "نباید بیشتر از 25 کاراکتر باشد")]
        public string Code { get; set; }
        public string ProductGroup { get; set; }
        public int PercentOff { get; set; }
        [Display(Name = "عکس محصول")]
        public IFormFile Poster { get; set; }
        public bool Reserve { get; set; }
        public bool BuyOnline { get; set; }
        public int ReserveCount { get; set; }
        public int BuyOnlineCount { get; set; }
        [MaxLength(3000, ErrorMessage = "نباید بیشتر از 3000 کاراکتر باشد")]
        public string Description { get; set; }
        public string ImageName { get; set; }
        public string SMSReminderID { get; set; }
        public List<tbl_ProductGroup> ListProductGroupName { get; set; }
        public List<tbl_Product> tbl_Product { get; set; }
        public List<tbl_SMSReminder> tbl_SMSReminder { get; set; }

    }
    public class ProductGroupViewModel
    {
        public int Id { get; set; }
        [Display(Name = "نام گروه")]
        [Required(ErrorMessage = "این فیلد اجباری است")]
        [MaxLength(30, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        [MinLength(3, ErrorMessage = "نباید کمتر از {1} کاراکتر باشد")]
        public string Name { get; set; }
        [Display(Name = "درصد تخفیف")]
        [Required(ErrorMessage = "این فیلد اجباری است")]
        public int PercentOff { get; set; }
        [MaxLength(10, ErrorMessage = "فرمت تاریخ ورودی صحیح نیست")]
        [MinLength(10, ErrorMessage = "فرمت تاریخ ورودی صحیح نیست")]
        [Remote(action: "CheckPersianDate", controller: "Home")]
        public string Date { get; set; }
        public string SMSReminderID { get; set; }

        public List<tbl_SMSReminder> tbl_SMSReminder { get; set; }

        public List<tbl_ProductGroup> tbl_ProductGroup { get; set; }
    }
}
