using myClub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class InvoiceViewModel
    {
        public tbl_Buy tbl_Buy { get; set; }
        public tbl_CustomerGroup CustomerGroup { get; set; }
        public List<tbl_ProductToBuy> tbl_ProductToBuy { get; set; }

    }
}
