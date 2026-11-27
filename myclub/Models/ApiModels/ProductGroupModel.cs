using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models.ApiModels
{
    public class ProductGroupModel
    {
        public int id { get; set; }
        public string Name { get; set; }
        public int PercentOff { get; set; }
        public string DiscountUntilDate { get; set; }
    }
}
