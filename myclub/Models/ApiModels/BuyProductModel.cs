using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models.ApiModels
{
    public class BuyProductModel
    {
        [Required]
        public int ProductID { get; set; }
        [Required]
        public int Count { get; set; }
    }
}
