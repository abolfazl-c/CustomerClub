using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myclub.Controllers;
using myclub.Data;
using myclub.Models;
using myClub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Components
{
    public class NotificationComponent : ViewComponent
    {
        MyClubContext _context;
        public NotificationComponent(MyClubContext context)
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
        private bool IsAdmin()
        {
            return (HttpContext.User.Claims.FirstOrDefault(f => f.Type == "UserType").Value == "customer") ? false : true;            
        }
        private tbl_Customer GetCustomer()
        {
            var id = Convert.ToInt32(HttpContext.User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
            var customer = _context.tbl_Customer
                .Include(i => i.tbl_CustomerGroup).Include(n=> n.tbl_admin)
                .SingleOrDefault(s => s.CustomerID == id && s.IsActive == true);
            return customer;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = new NotificationComponentViewModel();
            if (IsAdmin())
            {
                var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == GetAdminId());
                var Notifications = _context.tbl_NotificationsToCustomer.OrderByDescending(o=> o.Id).Include(i => i.tbl_Notifications).Where(w=> (w.SendToAdmin_FK == GetAdminId() || w.SendToAll == true)&&w.tbl_Notifications.IsBigAdminSend==true&&w.tbl_Notifications.IsActive==true).ToList();
                if (Notifications.FirstOrDefault()!=null)
                {
                    if (Notifications.FirstOrDefault().Id>admin.LastNotification)
                    {
                        model.NewNotif = true;
                    }
                }
                model.tbl_NotificationsToCustomer = Notifications;
                return View("/Views/Components/AdminNotif.cshtml", model);
            }
            else
            {
                var customer = GetCustomer();
                var Notifications = _context.tbl_NotificationsToCustomer.OrderByDescending(o => o.Id).Include(i => i.tbl_Notifications).Where(w => (w.Customer_FK == customer.CustomerID || w.SendToAll == true||w.CustomerGroup_FK==customer.CustomerGroup_FK)&&w.tbl_Notifications.IsBigAdminSend==false&&w.tbl_Notifications.Admin_FK==customer.Admin_FK&&w.tbl_Notifications.IsActive==true).ToList();
                
                if (Notifications.FirstOrDefault() != null)
                {
                    if (Notifications.FirstOrDefault().Id > customer.LastNotification)
                    {
                        model.NewNotif = true;
                    }
                }
                model.tbl_NotificationsToCustomer = Notifications;
                model.Customer = customer;
                return View("/Views/Components/CustomerNotif.cshtml", model);
            }
            
            
        }
    }
}
