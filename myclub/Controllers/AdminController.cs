using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using myclub.Data;
using myClub.Models;
using myclub.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Globalization;
using myclub.Helpers;
using myclub.Attributes;

namespace myclub.Controllers
{
    [Authorize(Policy = "Admin")]
    [CheckCookie]
    public class AdminController : Controller
    {
        private MyClubContext _context;
        public AdminController(MyClubContext context)
        {
            
            _context = context;
        }
        public bool CheckPersianDate(string DateInput)
        {
            try
            {
                var SplitDate = DateInput.Split("/");
                var pe = new PersianCalendar();
                if (DateInput.Length != 10 || SplitDate.Length != 3)
                {

                    return false;

                }

                var CheckDate = new DateTime(Convert.ToInt32(SplitDate[0]), Convert.ToInt32(SplitDate[1]), Convert.ToInt32(SplitDate[2]), pe);
            }
            catch
            {
                return false;
            }
            return true;
        }
        public IActionResult Index(string Name,string UserName,string ShopName,string AccountStatus,string Mobile, int Page = 1)
        {
            if (Page == 0)
            {
                return RedirectToAction("Index");
            }
            var AdminCustomers = _context.tbl_admin.OrderByDescending(o => o.AdminID).ToList();
            if (!string.IsNullOrEmpty(Name))
            {
                AdminCustomers = AdminCustomers.Where(w => w.Name.Contains(Name) || w.Family.Contains(Name)|| (w.Name + w.Family).Contains(Name)|| (w.Name +" "+ w.Family).Contains(Name)).ToList();
            }
            if (!string.IsNullOrEmpty(UserName))
            {
                AdminCustomers = AdminCustomers.Where(w => w.UserName.Contains(UserName)).ToList();
            }
            if (!string.IsNullOrEmpty(ShopName))
            {
                AdminCustomers = AdminCustomers.Where(w => w.ShopName!=null&& w.ShopName.Contains(ShopName)).ToList();
            }
            if (!string.IsNullOrEmpty(Mobile))
            {
                AdminCustomers = AdminCustomers.Where(w => w.PhoneNumber==Mobile).ToList();
            }
            switch (AccountStatus)
            {
                case "1":
                    AdminCustomers = AdminCustomers.Where(w => w.Demo==true).ToList();
                    break;
                case "2":
                    AdminCustomers = AdminCustomers.Where(w => w.Demo == false).ToList();
                    break;
                default:
                    break;
            }
            ViewBag.PageNow = Page;
            
            var x = 20;
            var skip = (Page - 1) *x;
            ViewBag.PageCount = paging.GetPageCount(AdminCustomers.Count(), x);
            ViewBag.Name = Name;
            ViewBag.UserName = UserName;
            ViewBag.ShopName = ShopName;
            ViewBag.Mobile = Mobile;
            ViewBag.AccountStatus = AccountStatus;

            return View(AdminCustomers.Skip(skip).Take(x).ToList());
        }
        public IActionResult AddAdminCustomer()
        {
            return View(new AddAdminViewModel());
        }
        [HttpPost]
        public IActionResult AddAdminCustomer(AddAdminViewModel AdminCustomer)
        {
            if (!ModelState.IsValid)
            {
                return View(AdminCustomer);
            }
            if (AdminCustomer.Date != "" && AdminCustomer.Date != null)
            {
                if (!CheckPersianDate(AdminCustomer.Date))
                {
                    ModelState.AddModelError("Date", "فرمت تاریخ ورودی صحیح نیست");
                    return View(AdminCustomer);
                }
            }
            if (AdminCustomer.UserName != "" && AdminCustomer.UserName != null)
            {
                if (_context.tbl_admin.SingleOrDefault(s=> s.UserName == AdminCustomer.UserName)!=null)
                {
                    ModelState.AddModelError("UserName", "نام کاربری در سیستم موجود می باشد");
                    return View(AdminCustomer);
                }
            }
            if (AdminCustomer.PhoneNumber != "" && AdminCustomer.PhoneNumber != null)
            {
                if (_context.tbl_admin.SingleOrDefault(s => s.PhoneNumber == AdminCustomer.PhoneNumber) != null)
                {
                    ModelState.AddModelError("PhoneNumber", "شماره موبایل در سیستم موجود می باشد");
                    return View(AdminCustomer);
                }
            }
            var AdminCustomerDB = new tbl_admin()
            {
                CashierLimit = AdminCustomer.CashierLimit,
                CustomerLimit = AdminCustomer.CustomerLimit,
                Date = AdminCustomer.Date,
                Family = AdminCustomer.Family,
                IsActive = AdminCustomer.IsActive,
                Name = AdminCustomer.Name,
                ShopName = AdminCustomer.ShopName,
                UserName = AdminCustomer.UserName,
                SMSLimit = AdminCustomer.SMSLimit,
                PhoneNumber= AdminCustomer.PhoneNumber,
                Demo= AdminCustomer.Demo,
                Password= SecurityHelper.EncodePasswordMd5(AdminCustomer.Password),
                
            };
            _context.Add(AdminCustomerDB);
            _context.SaveChanges();
            var smssetting = new tbl_SMSSetting()
            {
                Admin_Fk = AdminCustomerDB.AdminID
            };
            _context.Add(smssetting);
            _context.SaveChanges();
            AdminCustomerDB.SMSSetting_FK = smssetting.Id;
            _context.SaveChanges();
            ViewBag.SuccessMessage = "افزوده شد";
            ModelState.Clear();
            return View();
        }

        public IActionResult EditAdminCustomer(int Id)
        {
            var CustomerAdmin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == Id);
            var model = new AddAdminViewModel()
            {
                CashierLimit = CustomerAdmin.CashierLimit,
                CustomerLimit = CustomerAdmin.CustomerLimit,
                Date = CustomerAdmin.Date,
                Demo = CustomerAdmin.Demo,
                Family = CustomerAdmin.Family,
                IsActive = CustomerAdmin.IsActive,
                Name = CustomerAdmin.Name,
                PhoneNumber = CustomerAdmin.PhoneNumber,
                ShopName = CustomerAdmin.ShopName,
                SMSLimit = CustomerAdmin.SMSLimit,
                UserName = CustomerAdmin.UserName,
                Password = ""
            };
            return View("AddAdminCustomer", model);
        }

        [HttpPost]
        public IActionResult EditAdminCustomer(int Id, AddAdminViewModel AdminCustomer)
        {
            if (!ModelState.IsValid)
            {
                return View("AddAdminCustomer", AdminCustomer);

            }
            if (AdminCustomer.Date != "" && AdminCustomer.Date != null)
            {
                if (AdminCustomer.Date.Split("/").Length != 3)
                {
                    ModelState.AddModelError("Date", "فرمت تاریخ ورودی صحیح نیست");
                    return View("AddAdminCustomer", AdminCustomer);

                }
            }
            if (AdminCustomer.UserName != "" && AdminCustomer.UserName != null)
            {
                if (_context.tbl_admin.SingleOrDefault(s => s.UserName == AdminCustomer.UserName && s.AdminID != Id) != null)
                {
                    ModelState.AddModelError("UserName", "نام کاربری در سیستم موجود می باشد");
                    return View("AddAdminCustomer", AdminCustomer);
                }
            }
            var CustomerAdmin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == Id);
            CustomerAdmin.CashierLimit = AdminCustomer.CashierLimit;
            CustomerAdmin.CustomerLimit = AdminCustomer.CustomerLimit;
            CustomerAdmin.Date = AdminCustomer.Date;
            CustomerAdmin.Family = AdminCustomer.Family;
            CustomerAdmin.Name = AdminCustomer.Name;
            CustomerAdmin.ShopName = AdminCustomer.ShopName;
            CustomerAdmin.UserName = AdminCustomer.UserName;
            CustomerAdmin.IsActive = AdminCustomer.IsActive;
            CustomerAdmin.SMSLimit = AdminCustomer.SMSLimit;
            CustomerAdmin.PhoneNumber = AdminCustomer.PhoneNumber;
            CustomerAdmin.Demo = AdminCustomer.Demo;
            if (!string.IsNullOrEmpty(AdminCustomer.Password))
            {
                CustomerAdmin.Password = SecurityHelper.EncodePasswordMd5(AdminCustomer.Password);
            }
            _context.SaveChanges();
            ViewBag.SuccessMessage = "ویرایش شد";
            ViewBag.Return = true;
            return View("AddAdminCustomer", AdminCustomer);
        }
        
        public IActionResult ActiveAdminCustomer(int Id)
        {
            var CustomerAdmin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == Id);
            if (CustomerAdmin.IsActive)
            {
                CustomerAdmin.IsActive = false;
            }
            else
            {
                CustomerAdmin.IsActive = true;
            }
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult ShowSMSSent(string Name, string UserName, string SMSText, int Page = 1)
        {
            if (Page == 0)
            {
                Page = 1;
            }
            var SMS = _context.tbl_SentSMS.OrderByDescending(o=> o.Id).Include(i=> i.tbl_admin).ToList();

            if (!string.IsNullOrEmpty(Name))
            {
                SMS = SMS.Where(w => w.tbl_admin.Name.Contains(Name) || w.tbl_admin.Family.Contains(Name)).ToList();
            }
            if (!string.IsNullOrEmpty(UserName))
            {
                SMS = SMS.Where(w => w.tbl_admin.UserName.Contains(UserName)).ToList();
            }
            if (!string.IsNullOrEmpty(SMSText))
            {
                SMS = SMS.Where(w => w.SMSText.Contains(SMSText)).ToList();
            }
            
            var x = 20;
            var skip = (Page - 1) * x;
           ViewBag.PageNow = Page;
            ViewBag.PageCount = paging.GetPageCount(SMS.Count(),x);
            ViewBag.Name = Name;
            ViewBag.UserName = UserName;
            ViewBag.SMSText = SMSText;
            return View(SMS.Skip(skip).Take(x).ToList());
        }

        public IActionResult SendNotificationsToAll()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SendNotificationsToAll(NotificationsToAdminsViewModel notif)
        {
            var Notifications = new tbl_Notifications()
            {
                IsGroup = true,
                DateSend = DateTime.Now,
                Text = notif.Title,
                IsBigAdminSend = true,
                SendToAll = true,
                HTML=notif.HTML,
                IsActive=true
            };
            _context.Add(Notifications);
            _context.SaveChanges();
            var NotificationsToCustomer = new tbl_NotificationsToCustomer()
            {
                Notifications_FK = Notifications.Id,
                SendToAll = true
            };
            _context.Add(NotificationsToCustomer);
            _context.SaveChanges();
            ViewBag.SuccessMessage = "انجام شد";

            return View(notif);
        }
        public IActionResult SendNotificationsToAdmins(List<int> Admins)
        {
            var AdminList = new List<tbl_admin>();
            foreach (var Item in Admins)
            {
                var CheckExist = _context.tbl_admin.SingleOrDefault(s => s.AdminID == Item);
                if (CheckExist != null)
                {
                    AdminList.Add(CheckExist);
                }
            }
            var model = new NotificationsToAdminsViewModel()
            {
                Admins = AdminList
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult SendNotificationsToAdmins(NotificationsToAdminsViewModel notif, List<int> Admins)
        {
            notif.Admins = new List<tbl_admin>();
            foreach (var Item in Admins)
            {
                var CheckExist = _context.tbl_admin.SingleOrDefault(s => s.AdminID == Item);
                if (CheckExist != null)
                {
                    notif.Admins.Add(CheckExist);
                }
            }
            if (!ModelState.IsValid)
            {
                return View(notif);
            }
            var AdminList = new List<tbl_admin>();
            var NotificationsToCustomer = new List<tbl_NotificationsToCustomer>();

            var Notifications = new tbl_Notifications()
            {
                IsGroup = false,
                DateSend = DateTime.Now,
                Text = notif.Title,
                HTML=notif.HTML,
                IsBigAdminSend = true,
                SendToAll = false,
                IsActive=true
            };
            _context.Add(Notifications);
            _context.SaveChanges();

            foreach (var Item in notif.SelectedAdmins)
            {
                var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == Item && s.IsActive == true);
                if (admin != null)
                {
                    AdminList.Add(admin);

                    NotificationsToCustomer.Add(new tbl_NotificationsToCustomer()
                    {
                        SendToAdmin_FK=admin.AdminID,
                        SendToAll = false,
                        Notifications_FK= Notifications.Id
                    });


                }
            }
            _context.AddRange(NotificationsToCustomer);
            _context.SaveChanges();



            ViewBag.SuccessMessage = "با موفقیت ارسال شد";
            ViewBag.Return = true;
            return View(notif);
        }
        public IActionResult ShowNotificationsSent(int Page = 1)
        {
            if (Page == 0)
            {
                return RedirectToAction("ShowNotificationsent", "Admin");
            }
            
            
            var Notifications = _context.tbl_Notifications.OrderByDescending(o => o.Id).Include(i => i.tbl_NotificationsToCustomer).ThenInclude(t => t.tbl_admin).Where(w => w.IsBigAdminSend == true && w.IsActive == true).ToList();

            var x = 20;
            ViewBag.PageNow = Page;
            ViewBag.PageCount = paging.GetPageCount(Notifications.Count(),x);
            var skip = (Page - 1) * x;

            var model = Notifications.Skip(skip).Take(x).ToList();
            return View(model);
        }
        public bool DeleteNotificationAjax(int Id)
        {
            
            var notif = _context.tbl_Notifications.SingleOrDefault(s => s.IsActive == true && s.Id == Id);
            if (notif == null)
            {
                return false;
            }
            notif.IsActive = false;
            _context.SaveChanges();
            return true;
        }
        public IActionResult LoginToAccount(int Id)
        {
            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == Id);
            var claims = new List<Claim>
                {

                new Claim(ClaimTypes.Name, admin.UserName),
                new Claim("ID", admin.AdminID.ToString()),
                new Claim("UserType", "admin"),
                new Claim("AccessToAdmin","true"),
                new Claim("Expiration","False"),
                new Claim("sec", SecurityHelper.GenCookie(HttpContext))

                };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            var properties = new AuthenticationProperties
            {
                IsPersistent = true
            };

            HttpContext.SignInAsync(principal, properties);
            return RedirectToAction("Dashboard", "Home");
        }
        public IActionResult AddDiscountCode()
        {
            ViewBag.DiscountCodeList = _context.tbl_AdminDiscountCode.OrderByDescending(o => o.ID).ToList();
            return View(new tbl_AdminDiscountCode());
        }
        [HttpPost]
        public IActionResult AddDiscountCode(tbl_AdminDiscountCode Model)
        {
            ViewBag.DiscountCodeList = _context.tbl_AdminDiscountCode.OrderByDescending(o => o.ID).ToList();

            if (!ModelState.IsValid)
            {
                return View(Model);
            }
            if (Model.ExpirationDate!=null)
            {
                if (!CheckPersianDate(Model.ExpirationDate))
                {
                    ModelState.AddModelError("ExpirationDate", "تاریخ اشتباه است");
                    return View(Model);

                }
                var pe = new PersianCalendar();
                var SplitDate = Model.ExpirationDate.Split("/");
                Model.ExpirationDate = new DateTime(Convert.ToInt32(SplitDate[0]), Convert.ToInt32(SplitDate[1]), Convert.ToInt32(SplitDate[2]), pe).ToString();
            }
            var CheckDuplicate = _context.tbl_AdminDiscountCode.SingleOrDefault(s => s.DiscountCode == Model.DiscountCode);
            if (CheckDuplicate!=null)
            {
                ModelState.AddModelError("DiscountCode", "کد تخفیف تکراری است");
                return View(Model);
            }
           
            _context.Add(new tbl_AdminDiscountCode() 
            { 
                DiscountPercent=Model.DiscountPercent,
                ExpirationDate= Model.ExpirationDate,
                Expire=false,
                Usable=Model.Usable,
                DiscountCode=Model.DiscountCode
            });
            _context.SaveChanges();
            ViewBag.SuccessMessage = "با موفقیت افزوده شد";
            ModelState.Clear();

            return View(new tbl_AdminDiscountCode());
        }
        public IActionResult EditDiscountCode(int id)
        {
            var DiscountCode = _context.tbl_AdminDiscountCode.SingleOrDefault(s => s.ID == id);
            if (DiscountCode==null)
            {
                return NotFound();
            }
            var pe = new PersianCalendar();
            if (!String.IsNullOrEmpty(DiscountCode.ExpirationDate))
            {
                DiscountCode.ExpirationDate = pe.GetYear(Convert.ToDateTime(DiscountCode.ExpirationDate)) + "/" + pe.GetMonth(Convert.ToDateTime(DiscountCode.ExpirationDate)).ToString("00") + "/" + pe.GetDayOfMonth(Convert.ToDateTime(DiscountCode.ExpirationDate)).ToString("00");
            }
            return View("AddDiscountCode",DiscountCode);
        }
        [HttpPost]
        public IActionResult EditDiscountCode(int id, tbl_AdminDiscountCode Model)
        {
            if (!ModelState.IsValid)
            {
                return View(Model);
            }
            if (Model.ExpirationDate != null)
            {
                if (!CheckPersianDate(Model.ExpirationDate))
                {
                    ModelState.AddModelError("ExpirationDate", "تاریخ اشتباه است");
                    return View(Model);

                }
                var pe = new PersianCalendar();
                var SplitDate = Model.ExpirationDate.Split("/");
                Model.ExpirationDate = new DateTime(Convert.ToInt32(SplitDate[0]), Convert.ToInt32(SplitDate[1]), Convert.ToInt32(SplitDate[2]), pe).ToString();
            }
            var DiscountCode = _context.tbl_AdminDiscountCode.SingleOrDefault(s => s.ID == id);
            var CheckDuplicate = _context.tbl_AdminDiscountCode.SingleOrDefault(s => s.DiscountCode == Model.DiscountCode&&s.ID!=id);
            if (CheckDuplicate != null)
            {
                ModelState.AddModelError("DiscountCode", "کد تخفیف تکراری است");
                return View(Model);
            }
            DiscountCode.DiscountPercent = Model.DiscountPercent;
            DiscountCode.ExpirationDate = Model.ExpirationDate;
            DiscountCode.Expire = false;
            DiscountCode.Usable = Model.Usable;
            DiscountCode.DiscountCode = Model.DiscountCode;
            _context.SaveChanges();
            return RedirectToAction("AddDiscountCode");
        }
        public string ClearAccountRenewal()
        {
            var AccountRenewal = _context.tbl_AccountRenewal.Where(w => w.CreateTime == null||w.CreateTime=="").ToList();

            foreach (var item in AccountRenewal)
            {
                _context.Remove(item);
                _context.SaveChanges();

            }
            return "ok";
        }
        public IActionResult ItemPrices()
        {
            var price = _context.tbl_price.SingleOrDefault();
            if (price == null)
            {
                _context.tbl_price.Add(new tbl_price());
                _context.SaveChanges();
                price = new tbl_price();
            }
            return View(price);
        }
        [HttpPost]
        public IActionResult ItemPrices(tbl_price price)
        {
            if (!ModelState.IsValid)
            {
                return View(price);
            }
            if (_context.tbl_price.SingleOrDefault()==null)
            {
                _context.Add(price);
                _context.SaveChanges();
            }
            else
            {
                var DBPrice = _context.tbl_price.SingleOrDefault();
                DBPrice.MonthPrice = price.MonthPrice;
                DBPrice.PeriodicPayment = price.PeriodicPayment;
                DBPrice.CustomerPrice = price.CustomerPrice;
                DBPrice.CashierPrice = price.CashierPrice;
                DBPrice.SMSPrice = price.SMSPrice;
                _context.SaveChanges();
            }
            return View(price);
        }
        public IActionResult PaymentRecords(int Page = 1)
        {
            var Payments= _context.tbl_AccountRenewal
                .OrderByDescending(o=> o.Id)
                .Include(i => i.tbl_AdminDiscountCode)
                .Include(l=> l.tbl_admin)
                .ToList();
            var x = 20;
            ViewBag.PageNow = Page;
            ViewBag.PageCount = paging.GetPageCount(Payments.Count(), x);
            var skip = (Page - 1) * x;
            return View(Payments.Skip(skip).Take(x).ToList());
        }
        [Route("Admin/PaymentInvoice/{ID}")]
        public IActionResult PaymentInvoice(int ID)
        {
            var Invoice = _context.tbl_AccountRenewal.Include(i => i.tbl_AdminDiscountCode).SingleOrDefault(s => s.Id == ID);
            if (Invoice == null)
            {
                return NotFound("خرید پیدا نشد");
            }
            return View(Invoice);
        }
        public IActionResult Tickets(int Page=1)
        {
            if (Page == 0)
            {
                return RedirectToAction("Tickets", "Admin");
            }
            var Tickets = _context.tbl_SupportTicket.OrderByDescending(o => o.TicketID).Include(i=> i.tbl_ContactMethod).Include(l=> l.tbl_admin).ToList();
            var x = 20;
            var skip = (Page - 1) * x;
            ViewBag.PageNow = Page;
            ViewBag.PageCount = paging.GetPageCount(Tickets.Count(), x);
            return View(Tickets.Skip(skip).Take(x).ToList());
        }
        public IActionResult AddContactMethod()
        {
            var model = new AddContactMethodViewModel()
            {
                ContactMethodList = _context.tbl_ContactMethod.Where(w=> w.IsActive==true).ToList()
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult AddContactMethod(AddContactMethodViewModel Model)
        {
            var ContactMethod = new tbl_ContactMethod()
            {
                Name = Model.Name,
                IsActive = true
            };
            _context.Add(ContactMethod);
            _context.SaveChanges();
            return RedirectToAction("AddContactMethod");
        }
        public IActionResult DeleteContactMethod(int Id)
        {
            var ContactMethod = _context.tbl_ContactMethod.SingleOrDefault(s => s.ID == Id);
            ContactMethod.IsActive = false;
            _context.SaveChanges();
            return RedirectToAction("AddContactMethod");
        }
    }
}
