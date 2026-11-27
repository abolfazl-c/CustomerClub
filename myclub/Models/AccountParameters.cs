using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class AccountParameters
    {
        public int Cashier { get; set; }
        public int SMS { get; set; }
        public int Month { get; set; }
        public int Customer { get; set; }
        public int CashierInventory { get; set; }
        public int SMSInventory { get; set; }
        public int DayInventory { get; set; }
        public int CustomerInventory { get; set; }
        public string DiscountCode { get; set; }
        public tbl_price tbl_price { get; set; }
    }
}
