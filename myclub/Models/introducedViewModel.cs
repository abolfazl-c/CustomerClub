using myClub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class introducedViewModel
    {
        public tbl_Customer Customer { get; set; }
        public List<tbl_Customer> Customers { get; set; }
    }
}
