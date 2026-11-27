using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_AccountRenewal
    {
        [Key]
        public int Id { get; set; }
        public int Cashier { get; set; }
        public int SMS { get; set; }
        public int Month { get; set; }
        public int Customer { get; set; }
        public string TrackingCode { get; set; }
        public string CreateTime { get; set; }
        public string PayTime { get; set; }
        public bool IsFinally { get; set; }
        public int? Admin_FK { get; set; }
        public int Price { get; set; }
        public int? DiscountCodeID { get; set; }

        [ForeignKey("Admin_FK")]
        public tbl_admin tbl_admin { get; set; }
        [ForeignKey("DiscountCodeID")]
        public tbl_AdminDiscountCode tbl_AdminDiscountCode { get; set; }
    }
}
