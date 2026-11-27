using myClub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class ReportCustomerViewModel
    {
        public List<tbl_Customer> Customers { get; set; }
        public List<string> CustomerGroupName { get; set; }
    }
}
