using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models.ApiModels
{
    public class BuyCustomerModel
    {
        [Required]
        public BuyModel Buy { get; set; }
        public List<BuyProductModel> Products{ get; set; }
    }
}
