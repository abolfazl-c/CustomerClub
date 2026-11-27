using myClub.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class tbl_SMSSetting
    {
        public int Id { get; set; }
        public int Admin_Fk { get; set; }
        public bool AddCustomer { get; set; }
        [MaxLength(300, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string AddCustomerTxt { get; set; }
        public bool BuyCard { get; set; }
        [MaxLength(300, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string BuyCardTxt { get; set; }
        public bool BuyCash { get; set; }
        [MaxLength(300, ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]
        public string BuyCashTxt { get; set; }
        public bool BirthDay { get; set; }
        [MaxLength(300,ErrorMessage = "نباید بیشتر از {1} کاراکتر باشد")]

        public string BirthDayTxt { get; set; }

        [ForeignKey("Admin_Fk")]
        public tbl_admin tbl_admin { get; set; }
    }
}
