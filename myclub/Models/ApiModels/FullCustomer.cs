using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models.ApiModels
{
    public class FullCustomer
    {
        [Required]
        public CustomerModel Customer { get; set; }
        public List<CustomFieldModel> CustomFields { get; set; }
    }
}
