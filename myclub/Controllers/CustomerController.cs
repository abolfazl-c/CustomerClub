using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using myclub.Data;
using myClub.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using myclub.Models;
using System.Security.Claims;
using System.Globalization;
using myclub.Attributes;

namespace myclub.Controllers
{
    [Authorize(Policy = "AccessToCustomerPanel")]
    public class CustomerController : Controller
    {
        private MyClubContext _context;
        public CustomerController(MyClubContext context)
        {
            _context = context;
        }
        private int? GetAdminId()
        {
            
                int ConvertToInt = Convert.ToInt32(User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
                int? Id = _context.tbl_Customer.SingleOrDefault(s => s.CustomerID == ConvertToInt).Admin_FK;
                

            return Id;
        }
        private bool CheckPersianDate(string DateInput)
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
        private int GetCustomerId()
        {
            return Convert.ToInt32(User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
        }
        private tbl_Customer GetCustomer()
        {
            var id = Convert.ToInt32(User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
            var customer = _context.tbl_Customer
                .Include(i => i.tbl_CustomerGroup)
                .SingleOrDefault(s => s.CustomerID == id&&s.IsActive==true);
            return customer;
        }
        private decimal GetMaxBuyDay()
        {
            var Customer = _context.tbl_Customer.Include(i=> i.tbl_CustomerGroup).SingleOrDefault(s => s.CustomerID == GetCustomerId());
            decimal MaxBuyDay = Customer.Price;
            if (Customer.CustomerGroup_FK != null)
            {
                MaxBuyDay = Customer.tbl_CustomerGroup.MaxBuyDey;
                var DateNow = DateTime.Now.ToString("MM/dd/yyyy");
                var CheckBuyToDay = _context.tbl_Buy.Where(s => s.CustomerID_FK == Customer.CustomerID && s.UseCredit == true && s.Date == DateNow && s.CustomerGroupId == Customer.CustomerGroup_FK && s.IsActive == true).ToList();
                var CheckBuyOnline = _context.tbl_CustomerBuyOnline.Where(w => w.Buy == true && w.StatusCode == 1 && w.DateSubmit == DateNow && w.Customer_FK == Customer.CustomerID).ToList();
                if (CheckBuyToDay != null || CheckBuyOnline != null)
                {
                    var SumAllBuy = CheckBuyToDay.Sum(u => u.Cash) + CheckBuyOnline.Sum(m => m.ProductPrice);
                    if (SumAllBuy >= MaxBuyDay)
                    {
                        MaxBuyDay = 0;
                    }
                    else
                    {
                        MaxBuyDay -= Convert.ToInt32(SumAllBuy);
                    }
                }

            }
            return MaxBuyDay;
        }
        public IActionResult CustomerDashboard()
        {
            var Buy = _context.tbl_Buy.Include(i => i.tbl_ProductToBuy).OrderByDescending(o=> o.CashID).Where(w => w.IsActive == true && w.CustomerID_FK == GetCustomerId() && w.Admin_FK == GetAdminId()).Take(5).ToList();
            ViewBag.price = GetCustomer().Price.ToString("n0");
            return View(Buy);
        }
        
        public IActionResult Editinfo()
        {
            var Customer = GetCustomer();
            var address = _context.tbl_Address.FirstOrDefault(s => s.CustomerID_FK == Customer.CustomerID);
            if (Customer==null)
            {
                HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction("CustomerLogin","Account");
            }
            tbl_Customer SubCustomer = null;
            if (Customer.SubMobile!=null)
            {
                SubCustomer = _context.tbl_Customer.SingleOrDefault(s => s.IsActive == true && s.Mobile == Customer.SubMobile && s.Admin_FK == GetAdminId());
            }
            var model = new EditInfoViewModel()
            { 
                Birth=Customer.Birth,
                Email= Customer.Email,
                Family= Customer.Family,
                Mobile= Customer.Mobile,
                Name= Customer.Name,
                Tell= Customer.Tell,
                City= address.City,
                Extra= address.Extra,
                State= address.State,
                SubCustomer= SubCustomer,
                CustomerGroup=Customer.tbl_CustomerGroup,
                SubMobile=Customer.SubMobile
            };

            return View(model);
        }
        [HttpPost]
        public IActionResult Editinfo(EditInfoViewModel model)
        {
            var Customer = GetCustomer();
            var address = _context.tbl_Address.FirstOrDefault(s => s.CustomerID_FK == Customer.CustomerID);
            if (model.SubCustomer!=null)
            {
                model.SubCustomer = _context.tbl_Customer.SingleOrDefault(s => s.IsActive == true && s.Mobile == Customer.SubMobile && s.Admin_FK == GetAdminId());
            }
            
            model.CustomerGroup = Customer.tbl_CustomerGroup;
            if (Customer == null)
            {
                HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction("CustomerLogin", "Account");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (model.SubMobile!=null&&model.SubMobile!="")
            {
                if (_context.tbl_Customer.SingleOrDefault(s=> s.Mobile==model.SubMobile&&s.IsActive==true&&s.Admin_FK==GetAdminId()&&s.CustomerID!=GetCustomerId())==null)
                {
                    ModelState.AddModelError("SubMobile", "شماره در سیستم موجود نیست");
                    return View(model);
                }
            }
            if (model.Birth!=null && model.Birth!="" &&!CheckPersianDate(model.Birth))
            {
                ModelState.AddModelError("Birth", "فرمت تاریخ ورودی صحیح نیست");
                return View(model);
            }
            Customer.Birth = model.Birth;
            Customer.Email = model.Email;
            Customer.Family = model.Family;
            Customer.Mobile = model.Mobile;
            Customer.Name = model.Name;
            Customer.SubMobile = model.SubMobile;
            Customer.Tell = model.Tell;
            _context.SaveChanges();
            address.City = model.City;
            address.Extra = model.Extra;
            address.State = model.State;
            _context.SaveChanges();
            if (model.SubCustomer==null)
            {
                if (model.SubMobile != null)
                {
                    model.SubCustomer = _context.tbl_Customer.SingleOrDefault(s => s.IsActive == true && s.Mobile == Customer.SubMobile && s.Admin_FK == GetAdminId());
                }

            }
            ViewBag.SuccessMessage = "با موفقیت ویرایش شد";
            return View(model);
            
        }
        public IActionResult SelectShop(int Id)
        {
            if (Id==0)
            {
                var Customer = GetCustomer();
                var DuplicateCustomer = _context.tbl_Customer.Include(i => i.tbl_admin).Where(w => w.IsActive == true && w.Mobile == Customer.Mobile&&w.tbl_admin.IsActive==true).ToList();
                var Admin = new List<tbl_admin>();
                foreach (var Item in DuplicateCustomer)
                {
                    Admin.Add(Item.tbl_admin);
                }
                var model = new SelectShopViewModel()
                {
                    Shops = Admin
                };

                return View(model);

            }
            
                var CheckAdmin = _context.tbl_admin.SingleOrDefault(s => s.IsActive == true && s.AdminID == Id);
                if (CheckAdmin==null)
                {
                    return RedirectToAction("SelectShop", "Customer");
                }
                var ID = Convert.ToInt32(User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
                var mobile = _context.tbl_Customer.SingleOrDefault(s => s.CustomerID == ID);
                var customer = _context.tbl_Customer.Include(i => i.tbl_admin).SingleOrDefault(s => s.tbl_admin.AdminID == Id&&s.Mobile== mobile.Mobile&&s.IsActive==true);
               
                var claims = new List<Claim>
                {

                new Claim(ClaimTypes.Name, User.Identity.Name),
                new Claim("ID", Convert.ToString(customer.CustomerID)),
                new Claim("UserType","customer"),
                new Claim("AccessToAdmin","false"),
               
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new ClaimsPrincipal(identity);

                var properties = new AuthenticationProperties
                {
                    IsPersistent = true
                };

                HttpContext.SignInAsync(principal, properties);

                return RedirectToAction("CustomerDashboard", "Customer");
        }
        public IActionResult ShowBuy(int Page = 1)
        {
            if (Page==0)
            {
                return RedirectToAction("ShowBuy","Customer");
            }
            ViewBag.PageNow = Page;
            ViewBag.PageCount = 0;
            var x = 10;

            var Buy = _context.tbl_Buy.Include(i=>i.tbl_ProductToBuy).OrderByDescending(o=> o.CashID).Where(w => w.IsActive == true && w.CustomerID_FK == GetCustomerId() && w.Admin_FK == GetAdminId()).ToList();
            if (Buy.Count() > 0)
            {
                double PageCount = Convert.ToDouble(Buy.Count()) / x;
                if (PageCount > (Buy.Count() / x) && PageCount > 1)
                {
                    PageCount += 1;
                }
                ViewBag.PageCount = Convert.ToInt32(Math.Floor(PageCount));

            }
            var skip = (Page - 1) * x;

            return View(Buy.Skip(skip).Take(x).ToList());
        }
        public IActionResult DetailBuy(int Id)
        {
            var Buy = _context.tbl_Buy.Include(i=> i.tbl_ProductToBuy).ThenInclude(t=> t.tbl_Product).OrderByDescending(o=> o.CashID).SingleOrDefault(s => s.CashID == Id && s.IsActive == true);
            if (Buy==null)
            {
                ViewBag.ErrorMessage = "پیدا نشد";
                return View("Err");
            }
            return View(Buy);
        }

        public IActionResult introduced()
        {
            var Customer = GetCustomer();
            var model = new introducedViewModel();
            if (Customer.SubMobile != null && Customer.SubMobile != "")
            {
                model.Customer = _context.tbl_Customer.SingleOrDefault(s => s.Mobile == Customer.SubMobile && s.Admin_FK == GetAdminId());
            }
            model.Customers = _context.tbl_Customer.Where(w => w.Accepted == true && w.IsActive == true && w.SubMobile == Customer.Mobile).ToList();
            return View(model);
        }

        public async Task<bool> SeeNotification()
        {
            var customer = GetCustomer();
            var Notifications = _context.tbl_NotificationsToCustomer.OrderByDescending(o => o.Id).Include(i => i.tbl_Notifications).Where(w => (w.Customer_FK == customer.CustomerID || w.SendToAll == true || w.CustomerGroup_FK == customer.CustomerGroup_FK) && w.tbl_Notifications.IsBigAdminSend == false && w.tbl_Notifications.Admin_FK == customer.Admin_FK && w.tbl_Notifications.IsActive == true).ToList();

            if (Notifications.FirstOrDefault() != null)
            {
                customer.LastNotification = Notifications.FirstOrDefault().Id;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;

        }
        public IActionResult BuyOnline(int Page = 1) 
        {
            
            if (Page == 0)
            {
                return RedirectToAction("BuyOnline", "Customer");
            }
            ViewBag.PageNow = Page;
            ViewBag.PageCount = 0;
            var x = 20;
            var Customer = _context.tbl_Customer.Include(i => i.tbl_CustomerGroup).SingleOrDefault(s => s.CustomerID == GetCustomerId());
            var products = _context.tbl_Product.Include(i=> i.tbl_ProductGroup).Where(w => w.IsActive == true && w.Admin_Fk == GetAdminId() && (w.BuyOnline == true || w.Reserve == true));
            if (products.Count() > 0)
            {
                double PageCount = Convert.ToDouble(products.Count()) / x;
                if (PageCount > (products.Count() / x) && PageCount > 1)
                {
                    PageCount += 1;
                }
                ViewBag.PageCount = Convert.ToInt32(Math.Floor(PageCount));

            }
            decimal MaxBuyDay = GetMaxBuyDay();
            

            var skip = (Page - 1) * x;
            var model = new BuyOnlineViewModel()
            {
                Products = products.Skip(skip).Take(x).ToList(),
                CustomerCreadit = Customer.Price,
                tbl_CustomerBuyOnline = _context.tbl_CustomerBuyOnline.Where(w => w.Customer_FK == Customer.CustomerID && (w.StatusCode == 0 || w.StatusCode == 1)).ToList(),
                MaxBuyDay = MaxBuyDay
            };

            return View(model);
        }
        
        
        public int BuyProduct(int ID,bool Buy)
        {
            var AdminID = GetAdminId();
            var product = _context.tbl_Product.SingleOrDefault(s => s.ProductID == ID && s.Admin_Fk == AdminID&&s.IsActive==true);
            if (product==null)
            {
                return 0;
            }
            var Customer = GetCustomer();
            int status = ((Buy) ? 1 : 0);
            var CheckBuy = _context.tbl_CustomerBuyOnline.FirstOrDefault(s => s.Customer_FK == Customer.CustomerID&& s.StatusCode== status && s.Product_FK== ID);
            if (CheckBuy==null)
            {

                if (Buy)
                {
                    if (Customer.Price < product.Price)
                    {
                        return 2;
                    }
                    if (!product.BuyOnline || product.BuyOnlineCount <= 0)
                    {
                        return 1;
                    }
                    if (product.Price>GetMaxBuyDay())
                    {
                        return 3;
                    }
                }
                else
                {
                    if (!product.Reserve || product.ReserveCount <= 0)
                    {
                        return 1;
                    }
                }



                var InsertBuy = new tbl_CustomerBuyOnline()
                {
                    Admin_FK = AdminID,
                    Customer_FK = Customer.CustomerID,
                    Product_FK = product.ProductID,
                    Buy = Buy,
                    ProductPrice = product.Price,
                    StatusCode = (Buy) ? 1 : 0,
                    Time = DateTime.Now.ToString(),
                    DateSubmit = DateTime.Now.ToString("MM/dd/yyyy")
                };
                _context.Add(InsertBuy);
                _context.SaveChanges();
                if (Buy)
                {
                    Customer.Price -= product.Price;
                    _context.SaveChanges();
                    product.BuyOnlineCount--;
                    _context.SaveChanges();
                }
                else
                {
                    product.ReserveCount--;
                    _context.SaveChanges();
                }
                
                return 4;
            }
            else
            {
                CheckBuy.StatusCode = (Buy) ? 4 : 3;
                _context.SaveChanges();
                if (Buy)
                {
                    Customer.Price += CheckBuy.ProductPrice;
                    _context.SaveChanges();
                    product.BuyOnlineCount++;
                    _context.SaveChanges();
                }
                else
                {
                    product.ReserveCount++;
                    _context.SaveChanges();
                }
                return 4;
            }
            
        }
    }
}
