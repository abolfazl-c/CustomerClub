using System.Collections.Generic;

namespace myclub.Models
{
    public class AddContactMethodViewModel
    {
        public string Name { get; set; }
        public List<tbl_ContactMethod> ContactMethodList { get; set; }
    }
}
