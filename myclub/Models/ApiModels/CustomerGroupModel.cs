using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models.ApiModels
{
    public class CustomerGroupModel
    {
        
        public int Id { get; set; }

        public string Name { get; set; }
        public int? UpgradeGroup { get; set; }
        public int BuyPercent { get; set; }

        public int SubPercent { get; set; }

        public int MaxBuyDey { get; set; }
        public int Cycle { get; set; }
        public int AmountToUpgrade { get; set; }
        
    }
}
