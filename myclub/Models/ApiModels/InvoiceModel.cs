using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models.ApiModels
{
    public class InvoiceModel
    {
        public int ID { get; set; }
        public int CustomerID { get; set; }
        public string CustomerGroup { get; set; }
        public Int64 SaveToCard { get; set; }
        public Int64 ReceiveMoney { get; set; }
        public Int64 SubsetAmount { get; set; }
        public bool UseCredit { get; set; }
        public bool SaveProductOffToCard { get; set; }
        public bool DisableDiscount { get; set; }
        public string FactorNumber { get; set; }
        public bool Active { get; set; }
        public List<BuyProductModel> Products { get; set; }
    }
}
