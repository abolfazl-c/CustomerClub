using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using myClub.Models;

namespace myclub.Models
{
    public class BuyViewModel
    {
        public tbl_Customer tbl_Customer { get; set; }
        public List<tbl_Product> Products { get; set; }
        public Int64 PriceBuy { get; set; }
        public bool UseCredit { get; set; }
        public bool SaveProductOffToCard { get; set; }
        public bool DisableDiscount { get; set; }
        public List<int> ProductsCount { get; set; }
        public List<int> ProductsId { get; set; }
        public string FactorNumber { get; set; }

    }
}
