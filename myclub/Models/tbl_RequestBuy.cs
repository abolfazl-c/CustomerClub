using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_RequestBuy
    {
        [Key]
        public int ID { get; set; }
        public int Admin_FK { get; set; }
        public int Customer_FK { get; set; }
        public bool IsActive { get; set; }
        [ForeignKey("Admin_FK")]

        public tbl_admin tbl_admin { get; set; }
        [ForeignKey("Customer_FK")]

        public tbl_Customer tbl_Customer { get; set; }
    }
}
