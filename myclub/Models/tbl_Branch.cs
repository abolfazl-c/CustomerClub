using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace myClub.Models
{
    public class tbl_Branch
    {
        public int BranchID { get; set; }

        public int Name { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public bool Enable { get; set; }


    }
}