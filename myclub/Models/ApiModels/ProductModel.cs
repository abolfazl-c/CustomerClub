using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models.ApiModels
{
    public class ProductModel
    {
        public int ProductID { get; set; }
        [Required(ErrorMessage = "این فیلد اجباری است")]
        [Display(Name = "نام محصول")]
        [MaxLength(50, ErrorMessage = "نباید بیشتر از 50 کاراکتر باشد")]
        [MinLength(3, ErrorMessage = "نباید کمتر از 3 کاراکتر باشد")]
        public string Name { get; set; }
        [Required(ErrorMessage = "این فیلد اجباری است")]
        [Display(Name = "قیمت محصول")]
        public Int64 Price { get; set; }
        [Display(Name = "کد شناسایی محصول")]
        [MaxLength(25, ErrorMessage = "نباید بیشتر از 25 کاراکتر باشد")]
        public string Code { get; set; }
        public int? GroupID { get; set; }
        public int PercentOff { get; set; }
        public bool ReservationCapability { get; set; }
        public bool BuyOnlineCapability { get; set; }
        public int ReserveCount { get; set; }
        public int BuyOnlineCount { get; set; }
        [MaxLength(3000, ErrorMessage = "نباید بیشتر از 3000 کاراکتر باشد")]
        public string Description { get; set; }
    }
}
