using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models.ApiModels
{
    public class BuyModel
    {
        [Required]
        public Int64 PurchaseAmount { get; set; }
        public bool UseCredit { get; set; }
        public bool SaveProductOffToCard { get; set; }
        public bool DisableDiscount { get; set; }
        public string FactorNumber { get; set; }
    }
}
