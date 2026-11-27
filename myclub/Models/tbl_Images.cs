using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace myClub.Models
{
    public class tbl_Images
    {
        [Key]
        public int ImagesID { get; set; }


        public int CustomerID_FK { get; set; }
        public string Name { get; set; }

        public string path { get; set; }


        [ForeignKey("CustomerID_FK")]
        public tbl_Customer Customers { get; set; }
    }
}