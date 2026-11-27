using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_CustomerStorageSetting
    {
        [Key]
        public int ID { get; set; }
        public int AdminFK { get; set; }
        public int? CustomFieldFK { get; set; }
        public string NameKey { get; set; }


        [ForeignKey("AdminFK")]
        public tbl_admin tbl_admin { get; set; }
        [ForeignKey("CustomFieldFK")]
        public tbl_CustomField tbl_CustomField { get; set; }
    }
}
