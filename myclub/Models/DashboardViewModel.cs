using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using myClub.Models;

namespace myclub.Models
{
    public class DashboardViewModel
    {
        public List<tbl_Customer> Customers { get; set; }
        public List<tbl_Buy> LastBuys { get; set; }
        public string Date { get; set; }
        public Int64 CustomerCount { get; set; }
        public Int64 SMSLimit { get; set; }
        public Int64 RemainingCashier { get; set; }
        public Int64 UseCasherCount { get; set; }
        public Int64 BuyCount { get; set; }
        public Int64 maxBuy { get; set; }
        public Int64 CustomerPriceSum { get; set; }
    }
}
