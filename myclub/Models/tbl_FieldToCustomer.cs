using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using myClub.Models;

namespace myclub.Models
{
    public class tbl_FieldToCustomer
    {
        [Key]
        public int Id { get; set; }
        public int CustomFieldFK { get; set; }
        public int CustomerFK { get; set; }
        public string FieldValue { get; set; }
        [ForeignKey("CustomFieldFK")]
        public tbl_CustomField tbl_CustomField { get; set; }
        [ForeignKey("CustomerFK")]

        public tbl_Customer tbl_Customer { get; set; }
    }
}
