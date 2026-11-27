using myClub.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;

namespace myclub.Models
{
    public class tbl_AdminCode
    {
        [Key]
        public int Id { get; set; }
        public string Code { get; set; }
        public int AdminID { get; set; }
        public DateTime SendLastCode { get; set; }

        [ForeignKey("AdminID")]
        public tbl_admin tbl_admin { get; set; }
    }
}
