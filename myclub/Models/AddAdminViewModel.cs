namespace myclub.Models
{
    public class AddAdminViewModel
    {
        public string Name { get; set; }
        public string Family { get; set; }
        public string PhoneNumber { get; set; }
        public string UserName { get; set; }
        public string ShopName { get; set; }
        public string Date { get; set; }
        public int CustomerLimit { get; set; }
        public int CashierLimit { get; set; }
        public int SMSLimit { get; set; }
        public bool IsActive { get; set; }
        public bool Demo { get; set; }
        public string Password { get; set; }

    }
}
