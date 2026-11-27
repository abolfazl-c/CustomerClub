using Microsoft.AspNetCore.Mvc;
using myclub.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Components
{
    public class SMSAlertComponent : ViewComponent
    {
        MyClubContext _context;
        public SMSAlertComponent(MyClubContext context)
        {
            _context = context;

        }
        private int GetAdminId()
        {
            if (HttpContext.User.Claims.FirstOrDefault(f => f.Type == "UserType").Value == "cashier")
            {
                int ConvertToInt = Convert.ToInt32(HttpContext.User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
                int Id = _context.tbl_Cashier.SingleOrDefault(s => s.CashierID == ConvertToInt).Admin_FK;
                return Id;
            }

            return Convert.ToInt32(HttpContext.User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == GetAdminId());
            if (admin.SMSLimit<=0)
            {
                return View("/Views/Components/SMSAlert.cshtml");
            }
            else
            {
                return await Task.FromResult<IViewComponentResult>(Content(string.Empty));
            }


        }
    }
}
