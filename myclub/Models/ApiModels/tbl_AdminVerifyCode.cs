using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models.ApiModels
{
    public class tbl_AdminVerifyCode
    {
        [Key]
        public int ID { get; set; }
        public string Code { get; set; }
        public int AdminID { get; set; }
        [ForeignKey("AdminID")]

        public tbl_admin tbl_admin { get; set; }
    }
}
