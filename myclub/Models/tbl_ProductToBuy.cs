using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using myClub.Models;
namespace myclub.Models
{
    public class tbl_ProductToBuy
    {
        [Key]
        public int Id { get; set; }
        public int CashId { get; set; }
        public int ProductId { get; set; }
        public int Count { get; set; }
        public string ProductName { get; set; }
        public int ProductPrice { get; set; }
        public int PrcentOff { get; set; }
        public string ProductGroupName { get; set; }
        public bool IsActive { get; set; }
        [ForeignKey("CashId")]
        public tbl_Buy tbl_Buy { get; set; }
        [ForeignKey("ProductId")]
        public tbl_Product tbl_Product { get; set; }
    }
}
