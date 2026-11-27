using myClub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class BuyOnlineViewModel
    {
        public List<tbl_Product> Products { get; set; }
        public decimal CustomerCreadit { get; set; }
        public List<tbl_CustomerBuyOnline> tbl_CustomerBuyOnline { get; set; }
        public decimal MaxBuyDay { get; set; }
    }
}
