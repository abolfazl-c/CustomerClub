using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_CustomerBuyOnline
    {
        [Key]
        public int ID { get; set; }
        public int? Customer_FK { get; set; }
        public int? Admin_FK { get; set; }
        public int? Product_FK { get; set; }
        public int StatusCode { get; set; }
        public bool Buy { get; set; }
        public string Time { get; set; }
        public decimal ProductPrice { get; set; }
        public int? Cashier_FK { get; set; }
        public string DateSubmit{ get; set; }
        public string DateChange{ get; set; }
        [ForeignKey("Admin_FK")]
        public tbl_admin tbl_admin { get; set; }
        [ForeignKey("Customer_FK")]
        public tbl_Customer tbl_Customer { get; set; }
        [ForeignKey("Product_FK")]
        public tbl_Product tbl_Product { get; set; }
        
        [ForeignKey("Cashier_FK")]
        public tbl_Cashier tbl_Cashier { get; set; }
    }
}
