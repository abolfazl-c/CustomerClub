using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using myClub.Models;

namespace myclub.Models
{
    public class tbl_CustomField
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(20,ErrorMessage ="نباید بیشتر از 20 کاراکتر باشد")]
        public string FieldName { get; set; }
        public int Admin_Fk { get; set; }
        public bool IsActive { get; set; }
        [ForeignKey("Admin_Fk")]
        public tbl_admin tbl_admin { get; set; }
        public List<tbl_FieldToCustomer> tbl_FieldToCustomer { get; set; }
        public List<tbl_CustomerStorageSetting> tbl_CustomerStorageSetting { get; set; }
    }
}
