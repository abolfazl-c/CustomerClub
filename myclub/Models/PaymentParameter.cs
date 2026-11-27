using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class PaymentParameter
    {
        [JsonProperty("order_id")]
        public string OrderID { get; set; }
        [JsonProperty("amount")]
        public int Amount { get; set; }
        public string desc { get; set; }
        public string callback { get; set; }

    }
    public class PaymentParameterResult
    {
        [JsonProperty("id")]
        public string ID { get; set; }
        [JsonProperty("link")]
        public string Link { get; set; }

    }
    public class CheckPey
    {
        [JsonProperty("order_id")]
        public string OrderID { get; set; }
        [JsonProperty("id")]
        public string ID { get; set; }

    }
    public class CheckPeyAmount
    {
        [JsonProperty("amount")]
        public int Amount { get; set; }
        
    }
}
