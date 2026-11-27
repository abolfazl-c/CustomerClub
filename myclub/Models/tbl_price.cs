using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_price
    { 
        [Key]
        public int ID { get; set; }
        [Display(Name ="قیمت مشتری")]
        public Int64 CustomerPrice { get; set; }
        [Display(Name = "قیمت صندوقدار")]
        public Int64 CashierPrice { get; set; }
        [Display(Name = "قیمت پبامک")]
        public Int64 SMSPrice { get; set; }
        [Display(Name = "قیمت ماه")]
        public Int64 MonthPrice { get; set; }
        [Display(Name = "قیمت دوره ای")]
        public Int64 PeriodicPayment { get; set; }
    }
}
