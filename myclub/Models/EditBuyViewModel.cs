using myClub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class EditBuyViewModel
    {
        public tbl_Buy tbl_Buy { get; set; }
        public List<tbl_Product> Products { get; set; }
        public List<int> ProductsCount { get; set; }
        public List<int> ProductsId { get; set; }
    }
}
