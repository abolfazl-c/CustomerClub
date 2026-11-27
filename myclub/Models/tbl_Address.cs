using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace myClub.Models
{
    public class tbl_Address
    {
        [Key]
        public int AddressID { get; set; }
        public int CustomerID_FK { get; set; }

        public string State { get; set; }
        public string City { get; set; }
        public string Extra { get; set; }

        [ForeignKey("CustomerID_FK")]
        public tbl_Customer Customers { get; set; }


    }
}