using System.ComponentModel.DataAnnotations;

namespace myclub.Models
{
    public class tbl_BigAdmin
    {
        [Key]
        public int ID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
