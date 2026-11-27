using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_AdminDiscountCode
    {
        [Key]
        public int ID { get; set; }
        public int DiscountPercent { get; set; }
        public int Usable  { get; set; }
        public string ExpirationDate{ get; set; }
        [Required]
        public string DiscountCode{ get; set; }
        public bool Expire { get; set; }
        public List<tbl_AccountRenewal> tbl_AccountRenewal { get; set; }
    }
}
