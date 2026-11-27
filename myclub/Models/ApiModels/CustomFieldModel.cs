using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models.ApiModels
{
    public class CustomFieldModel
    {
        public int Id { get; set; }
        public string FieldName { get; set; }
        [MaxLength(50,ErrorMessage ="مقدار فیلد سفارشی نباید بیشتر از 50 کاراکتر باشد")]
        public string Value { get; set; }
    }
}
