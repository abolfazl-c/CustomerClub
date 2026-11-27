using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_SendSmsCode
    {
        [Key]
        public int Id { get; set; }
        public string Code { get; set; }
        public int CustomerID { get; set; }
        public DateTime SendLastCode { get; set; }
        
        [ForeignKey("CustomerID")]
        public tbl_Customer tbl_Customer { get; set; }
    }
}
