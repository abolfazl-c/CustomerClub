using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_InvitationSetting
    {
        [Key]
        public int ID { get; set; }
        public bool NoValidation { get; set; }
        [MaxLength(200, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string SMSText { get; set; }
        public int? Admin_FK { get; set; }
        public int? CustomerGroup_Fk { get; set; }
        [ForeignKey("Admin_FK")]
        public tbl_admin tbl_admin { get; set; }
        [ForeignKey("CustomerGroup_Fk")]

        public tbl_CustomerGroup tbl_CustomerGroup { get; set; }


    }
}
