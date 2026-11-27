using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using myclub.Data;
using myclub.Models;
using myClub.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Globalization;
using myclub.SMS;
using ClosedXML.Excel;
using System.IO;
using System.Text.RegularExpressions;
using System.Security.Claims;
using System.Text;
using ExcelDataReader;
using Microsoft.AspNetCore.Http.Extensions;
using myclub.Attributes;
using myclub.Dependencies;
using System.Threading;
using System.Net.Http;
using Newtonsoft.Json;
using myclub.DTOs.Admin;
using myclub.Services;
using myclub.Helpers;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml.Spreadsheet;
using myclub.Models.ApiModels;
using System.ComponentModel.DataAnnotations;

namespace myclub.Controllers
{
    [Authorize(Policy = "AccessToAdminPanel")]
    [CheckActiveAdmin]
    [CheckCookie]
    public class HomeController : Controller
    {

        private MyClubContext _context;
        private AdminService _service;
        public HomeController(MyClubContext context, AdminService service)
        {
            _context = context;
            _service = service;
        }
        private bool IsAdmin()
        {
            return (User.Claims.FirstOrDefault(f => f.Type == "UserType").Value == "admin") ? true : false;
        }

        private int GetAdminId()
        {
            if (!IsAdmin())
            {
                int ConvertToInt = Convert.ToInt32(User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
                int Id = _context.tbl_Cashier.SingleOrDefault(s => s.CashierID == ConvertToInt).Admin_FK;
                return Id;
            }

            return Convert.ToInt32(User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
        }
        
        
        private bool CheckAccess(string AccessTo)
        {
            tbl_Cashier Cashier;
            if (!IsAdmin())
            {
                int ConvertToInt = Convert.ToInt32(User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
                Cashier = _context.tbl_Cashier.SingleOrDefault(s => s.CashierID == ConvertToInt);
            }
            else
            {
                return true;
            }
            switch (AccessTo)
            {
                case "ToCustomer":
                    return Cashier.ToCustomer;
                case "ToCustomerGroup":
                    return Cashier.ToCustomerGroup;
                case "ToBuy":
                    return Cashier.ToBuy;
                case "ToReportBuy":
                    return Cashier.ToReportBuy;
                case "ToReportCustomer":
                    return Cashier.ToReportCustomer;
                case "ToProduct":
                    return Cashier.ToProduct;
                case "ToProductGroup":
                    return Cashier.ToProductGroup;
                case "ToCashier":
                    return Cashier.ToCashier;
                case "ToSMS":
                    return Cashier.ToSMS;
                default:
                    return false;

            }
        }
        
        

        public IActionResult NotAccess()
        {
            ViewBag.ErrorMessage = "به این بخش دسترسی ندارید";
            return View("Err");
        }
        public IActionResult Dashboard(int Page = 1)
        {
            if (Page == 0)
            {
                return RedirectToAction("Dashboard", "Home");
            }
           

            var Customers = _service.GetActiveCustomers().Include(i=> i.tbl_Buy).OrderByDescending(o => o.CustomerID);
            ViewBag.PageNow = Page;
            ViewBag.PageCount = 0;
            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == GetAdminId());
            var Cashiers = _context.tbl_Cashier.Where(w => w.Admin_FK == admin.AdminID).ToList();
            Int64 maxBuy = 0;
            Int64 UseCasherCount = 0;
            Int64 RemainingCashier = admin.CashierLimit;

            var x = 5;
            if (Customers.Count() > 0)
            {
                double PageCount = Convert.ToDouble(Customers.Count()) / x;
                if (PageCount > (Customers.Count() / x) && PageCount > 1)
                {
                    PageCount += 1;
                }
                ViewBag.PageCount = Convert.ToInt32(Math.Floor(PageCount));

            }
            if (_context.tbl_Cashier.FirstOrDefault(s => s.Admin_FK == admin.AdminID && s.IsActive == true) != null)
            {
                UseCasherCount = Cashiers.Count();
            }
            var Buy = _context.tbl_Buy.OrderByDescending(o => o.Cash).FirstOrDefault(s => s.Admin_FK == admin.AdminID && s.IsActive == true);
            if (Buy != null)
            {
                maxBuy = Convert.ToInt64(Buy.Cash);
            }
            var skip = (Page - 1) * x;
            var model = new DashboardViewModel()
            {
                Customers = Customers.Skip(skip).Take(x).ToList(),
                UseCasherCount = UseCasherCount,
                CustomerCount = Customers.Count(),
                CustomerPriceSum = Convert.ToInt64(Customers.Sum(s => s.Price)),
                Date = admin.Date,
                maxBuy = maxBuy,
                BuyCount = _context.tbl_Buy.Where(w => w.Admin_FK == admin.AdminID && w.IsActive == true).Count(),
                RemainingCashier = RemainingCashier,
                SMSLimit = admin.SMSLimit,
                LastBuys = _context.tbl_Buy.Include(i => i.tbl_Customer).OrderByDescending(o => o.CashID).Where(w => w.Admin_FK == admin.AdminID && w.IsActive == true && w.tbl_Customer.GiftCart == false).Take(x).ToList()

            };
            return View(model);

        }

        [CheckAccess(AccessTo = "ToCustomer")]
        public IActionResult AddCustomer()
        {
           
            var admin = _service.GetAdmin();
            if (admin.CustomerLimit == 0)
            {
                ViewBag.ErrorMessage = "شما تمام مشتریان خود را استفاده کرده اید";
                return View("Err");
            }
            AddCustomerViewModel model = new AddCustomerViewModel()
            {
                ListCustomerGroup = _service.GetCustomerGroups().ToList(),
                tbl_Customer = _service.GetActiveCustomers(true).Take(10).ToList(),
                tbl_CustomField = _service.GetCustomFields().ToList(),
                CustomValues = new List<string>()
            };

            return View(model);
        }
        [HttpPost]
        [CheckAccess(AccessTo = "ToCustomer")]

        public IActionResult AddCustomer(AddCustomerViewModel customer)
        {

            
            var admin = _service.GetAdmin();
            if (admin.CustomerLimit == 0)
            {
                ViewBag.ErrorMessage = "شما تمام مشتریان خود را استفاده کرده اید";
                return View("Err");
            }
            customer.ListCustomerGroup = _service.GetCustomerGroups().ToList();
            customer.tbl_Customer = _service.GetActiveCustomers(true).Take(10).ToList();
            customer.tbl_CustomField = _service.GetCustomFields().ToList();
            if (!ModelState.IsValid)
            {
                return View(customer);
            }
            if (customer.CustomValues != null && customer.CustomValues.Count() > 0)
            {
                if (customer.CustomValues.Where(w => w != null && w.Length > 50).Any())
                {
                    ViewBag.ErrorMessage = "فیلد های سفارشی نباید بیشتر از 50 کاراکتر باشند";
                    return View(customer);
                }
            }
            var Errors = _service.AddCustomerDataValidation(customer);
            if (Errors.Count()>0)
            {
                foreach (var error in Errors)
                {
                    ModelState.AddModelError(error.Key,error.Value);
                }
                return View(customer);
            }

            var InsertCustomer = _service.AddCustomer(customer);
            _service.SendAutoSMS("AddCustomer", customer.Mobile, InsertCustomer, new tbl_Buy());
            ViewBag.SuccessMessage = "کاربر با موفقیت افزوده شد";
            var model = new AddCustomerViewModel()
            {
                ListCustomerGroup = customer.ListCustomerGroup,
                tbl_Customer = _service.GetActiveCustomers(true).Take(10).ToList(),
                tbl_CustomField = customer.tbl_CustomField,
                CustomValues = new List<string>()
            };
            _context.SaveChanges();
            ModelState.Clear();
            return View(model);
        }
        [CheckAccess(AccessTo = "ToCustomer")]
        [Route("Home/EditCustomer/{Id}")]
        public IActionResult EditCustomer(int Id)
        {
           
            var admin = _service.GetAdmin();
            var customer = _service.FindCustomerById(Id).Include(i => i.tbl_CustomerGroup).SingleOrDefault();
            if (customer == null)
            {
                ViewBag.ErrorMessage = "کاربر مورد نظر پیدا نشد";
                return View("Err");
            }
            if (admin.CustomerLimit == 0 && !customer.Accepted)
            {
                ViewBag.ErrorMessage = "شما تمام مشتریان خود را استفاده کرده اید";
                return View("Err");
            }
            var model = _service.FillEditCustomerModel(customer);
            return View(model);
        }
        [HttpPost]
        [Route("Home/EditCustomer/{Id}")]
        [CheckAccess(AccessTo = "ToCustomer")]

        public IActionResult EditCustomer(int Id, AddCustomerViewModel customerVM, string RedirectToBuy)
        {

            var admin = _service.GetAdmin();
            customerVM.ListCustomerGroup = _service.GetCustomerGroups().ToList();
            customerVM.Id = Id;
            customerVM.tbl_CustomField = _service.GetCustomFields().ToList();

            var customer = _service.FindCustomerById(Id).Include(i => i.tbl_CustomerGroup).SingleOrDefault();
            if (customer == null)
            {
                ViewBag.ErrorMessage = "کاربر مورد نظر پیدا نشد";
                return View("Err");
            }
            if (admin.CustomerLimit == 0 && !customer.Accepted)
            {
                ViewBag.ErrorMessage = "شما تمام مشتریان خود را استفاده کرده اید";
                return View("Err");
            }
            if (!ModelState.IsValid)
            {
                return View(customerVM);
            }
            if (customerVM.CustomValues != null && customerVM.CustomValues.Count() > 0)
            {
                if (customerVM.CustomValues.Where(w => w != null && w.Length > 50).Any())
                {
                    ViewBag.ErrorMessage = "فیلد های سفارشی نباید بیشتر از 50 کاراکتر باشند";

                    return View(customerVM);
                }
            }
            var Errors = _service.EditCustomerDataValidation(customerVM, customer);
            if (Errors.Count()>0)
            {
                foreach (var Error in Errors)
                {
                    ModelState.AddModelError(Error.Key, Error.Value);
                }
                return View(customerVM);
            }
            if (!customer.Accepted)
            {
                admin.CustomerLimit--;
                _service.SendAutoSMS("AddCustomer", customer.Mobile, customer, new tbl_Buy());
            }
            _service.UpdateCustomer(customerVM, customer);

            ViewBag.SuccessMessage = "کاربر با موفقیت ویرایش شد";
            ViewBag.Return = true;
            if (!String.IsNullOrEmpty(RedirectToBuy))
            {
                ViewBag.CustomRout = "/Home/BuyCustomer/" + customer.CustomerID;
            }
            
            return View(customerVM);
        }
        [CheckAccess(AccessTo = "ToCustomer")]

        public IActionResult DeleteCustomer(int Id)
        {
            _service.DeleteCustomer(Id);
            return Redirect("/Home/Dashboard");
        }
        [SkipCheckCookie]
        public bool DeleteCustomerAjax(int Id)
        {
            if (!CheckAccess("ToCustomer"))
            {
                return false;
            }
            return _service.DeleteCustomer(Id);
        }
        [CheckAccess(AccessTo = "ToCustomerGroup")]

        public IActionResult AddCustomerGroup()
        {
            var AdminID = GetAdminId();
            AddCustomerGroupViewModel model = new AddCustomerGroupViewModel()
            {
                ListCustomerGroup = _service.GetCustomerGroups().ToList(),
                AutoSMSList = _service.GetAutoSMSList()
            };
            return View(model);
        }
        [HttpPost]
        [CheckAccess(AccessTo = "ToCustomerGroup")]

        public IActionResult AddCustomerGroup(AddCustomerGroupViewModel group)
        {

            var AdminID = GetAdminId();
            group.ListCustomerGroup = _service.GetCustomerGroups().ToList();
            group.AutoSMSList = _service.GetAutoSMSList();
            if (!ModelState.IsValid)
            {
                return View(group);
            }
            var Errors = _service.AddCustomerGroupValidation(group);
            if (Errors.Count() > 0)
            {
                foreach (var Err in Errors)
                {
                    ModelState.AddModelError(Err.Key, Err.Value);
                }
                return View(group);
            }
            _service.AddCustomerGroup(group);
            ViewBag.SuccessMessage = "گروه کاربران با موفقیت افزوده شد";
            ModelState.Clear();
            AddCustomerGroupViewModel model = new AddCustomerGroupViewModel()
            {
                ListCustomerGroup = _service.GetCustomerGroups().ToList(),
                AutoSMSList = group.AutoSMSList
            };

            return View(model);
        }
        [Route("Home/EditCustomerGroup/{Id}")]
        [CheckAccess(AccessTo = "ToCustomerGroup")]

        public IActionResult EditCustomerGroup(int Id)
        {
            
            
            var CustomerGroup = _service.FindCustomerGroup(Id);
            if (CustomerGroup == null)
            {
                ViewBag.ErrorMessage = "گروه مورد نظر پیدا نشد";
                return View("Err");
            }
            var model = _service.FillEditCustomerGroupModel(CustomerGroup);
            return View(model);
        }
        [HttpPost]
        [Route("Home/EditCustomerGroup/{Id}")]
        [CheckAccess(AccessTo = "ToCustomerGroup")]

        public IActionResult EditCustomerGroup(AddCustomerGroupViewModel groupVM, int Id)
        {
            groupVM.ListCustomerGroup = _service.GetCustomerGroups(RemoveGroup:Id).ToList();
            groupVM.Id = Id;
            groupVM.AutoSMSList = _service.GetAutoSMSList();
            if (!ModelState.IsValid)
            {
                return View(groupVM);
            }

            var OldGroup = _service.FindCustomerGroup(Id);
            var Errors = _service.EditCustomerGroupDataValidation(groupVM, OldGroup);
            if (Errors.Count() > 0)
            {
                foreach (var Err in Errors)
                {
                    ModelState.AddModelError(Err.Key, Err.Value);
                }
                return View(groupVM);
            }
            _service.UpdateCustomerGroup(groupVM, OldGroup);
            ViewBag.SuccessMessage = "گروه با موفقیت ویرایش شد";
            ViewBag.Return = true;
            return View(groupVM);
        }
        [CheckAccess(AccessTo = "ToCustomerGroup")]

        public IActionResult DeleteCustomerGroup(int Id)
        {
            _service.DeleteCustomerGroup(Id);
            return Redirect("/Home/AddCustomerGroup");
        }
        [CheckAccess(AccessTo = "ToCashier")]

        public IActionResult AddCashier()
        {
           
            var admin = _service.GetAdmin();
            if (admin.CashierLimit == 0)
            {
                ViewBag.modalmessage = "شما تمام اپراتور های خود را استفاده کرده اید و امکان افزودن اپراتور وجود ندارد";
            }
            CashierViewModel model = new CashierViewModel()
            {
                Cashiers = _service.GetCashierList()
            };

            return View(model);
        }
        [HttpPost]
        [CheckAccess(AccessTo = "ToCashier")]

        public IActionResult AddCashier(CashierViewModel cashier)
        {

            var admin = _service.GetAdmin();
            if (admin.CashierLimit == 0)
            {
                ViewBag.ErrorMessage = "شما تمام اپراتور های خود را استفاده کرده اید";
                return View("Err");
            }
            cashier.Cashiers = _service.GetCashierList();
            if (!ModelState.IsValid)
            {
                ViewBag.errorMessage = "یکی از فیلد ها مشکل دارد لطفا دوباره برسی کنید";
                return View(cashier);
            }
            if (_service.FindCashierByUserName(cashier.UserName) != null)
            {
                ModelState.AddModelError("UserName", "همکاری با این نام کاربری وجود دارد");
                ViewBag.errorMessage = "همکاری با این نام کاربری وجود دارد";
                return View(cashier);
            }
            _service.AddCashier(cashier);
            admin.CashierLimit--;
            _context.SaveChanges();
            return RedirectToAction("AddCashier");
        }
        [CheckAccess(AccessTo = "ToCashier")]

        public IActionResult EditCashier(int Id)
        {
           
            var Cashier = _service.FindCashierByID(Id);
            if (Cashier == null)
            {
                ViewBag.ErrorMessage = "همکار مورد نظر پیدا نشد";
                return View("Err");
            }
            var model = _service.FillEditCashierModel(Cashier);

            return View(model);
        }
        [HttpPost]
        [CheckAccess(AccessTo = "ToCashier")]

        public IActionResult EditCashier(int Id, CashierViewModel cashierVM)
        {
           
            cashierVM.Id = Id;
            if (!ModelState.IsValid)
            {
                return View(cashierVM);
            }
            var CheckExist = _service.CashierUserNameValidation(Id, cashierVM.UserName);
            if (CheckExist)
            {
                ModelState.AddModelError("UserName", "همکاری با این نام کاربری وجود دارد");
                ViewBag.errorMessage = "همکاری با این نام کاربری وجود دارد";
                return View(cashierVM);
            }
            _service.UpdateCashier(Id,cashierVM);
            ViewBag.SuccessMessage = "همکار با موفقیت ویرایش شد";
            ViewBag.Return = true;
            ViewBag.CustomRout = "/Home/AddCashier";
            return View(cashierVM);
        }
        [CheckAccess(AccessTo = "ToCashier")]

        public IActionResult DeleteCashier(int Id)
        {
            _service.DeleteCashier(Id);
            return Redirect("/Home/AddCashier");
        }
        [CheckAccess(AccessTo = "ToProduct")]
        public IActionResult AddProduct(int Page = 1)
        {
            if (Page == 0)
            {
                return RedirectToAction("AddProduct");
            }
            var x = 20;
            var skip = (Page - 1) * x;
            var products = _service.GetProducts(true).ToList();
            ViewBag.PageCount = paging.GetPageCount(products.Count(),x);
            ViewBag.PageNow = Page;
            var model = new ProductViewModel()
            {
                ListProductGroupName = _service.GetProductGroups().ToList(),
                tbl_Product = products.Skip(skip).Take(x).ToList(),
                tbl_SMSReminder=_service.GetSMSReminders().ToList()
            };

            return View(model);
        }
        [HttpPost]
        [CheckAccess(AccessTo = "ToProduct")]

        public IActionResult AddProduct(ProductViewModel product, int Page = 1)
        {
            if (Page == 0)
            {
                return RedirectToAction("AddProduct");
            }
            
            var x = 20;
            var skip = (Page - 1) * x;
            var AdminId = GetAdminId();
            var products = _service.GetProducts(true).ToList();
            ViewBag.PageNow = Page;
            ViewBag.PageCount = paging.GetPageCount(products.Count(), x);

            product.ListProductGroupName = _service.GetProductGroups().ToList();
            product.tbl_Product = new List<tbl_Product>();
            product.tbl_SMSReminder = _context.tbl_SMSReminder.Where(w => w.IsActive == true && w.Admin_FK == AdminId).ToList();


            if (!ModelState.IsValid)
            {
                return View(product);
            }
            var Errors = _service.AddProductDataValidation(product);
            if (Errors.Count() > 0)
            {
                foreach (var error in Errors)
                {
                    ModelState.AddModelError(error.Key, error.Value);
                }
                return View(product);
            }
            _service.AddProduct(product);
            ViewBag.SuccessMessage = "محصول با موفقیت افزوده شد";
            ModelState.Clear();


            var model = new ProductViewModel()
            {
                ListProductGroupName = product.ListProductGroupName,
                tbl_Product = products.Skip(skip).Take(x).ToList(),
                tbl_SMSReminder=product.tbl_SMSReminder
            };
            return View(model);
        }
        [CheckAccess(AccessTo = "ToProduct")]

        public IActionResult EditProduct(int Id)
        {
            var Product = _service.FindProduct(Id).SingleOrDefault();
            if (Product == null)
            {
                ViewBag.ErrorMessage = "محصول مورد نظر پیدا نشد";
                return View("Err");
            }
            var model = _service.FillEditProductModel(Product);
            return View(model);
        }
        [HttpPost]
        [CheckAccess(AccessTo = "ToProduct")]

        public IActionResult EditProduct(int Id, ProductViewModel product)
        {
            var OldProduct = _service.FindProduct(Id).SingleOrDefault();
            if (OldProduct == null)
            {
                return RedirectToAction("NotAccess");
            }
            product.ListProductGroupName = _service.GetProductGroups().ToList();
            product.tbl_SMSReminder = _service.GetSMSReminders().ToList();
            if (!ModelState.IsValid)
            {
                return View(product);
            }
            var Errors = _service.EditProductDataValidation(product, OldProduct);
            if (Errors.Count() > 0)
            {
                foreach (var error in Errors)
                {
                    ModelState.AddModelError(error.Key, error.Value);
                }
                return View(product);
            }
            _service.UpdateProduct(product, OldProduct);
            ViewBag.SuccessMessage = "محصول با موفقیت ویرایش شد";
            ViewBag.Return = true;
            return View(product);
        }
        [CheckAccess(AccessTo = "ToProduct")]

        public IActionResult DeleteProduct(int Id)
        {
            _service.DeleteProduct(Id);
            return Redirect("/Home/AddProduct");
        }
        [CheckAccess(AccessTo = "ToProductGroup")]
        public IActionResult AddProductGroup()
        {
            var model = new ProductGroupViewModel()
            {
                tbl_ProductGroup = _service.GetProductGroups().ToList(),
                tbl_SMSReminder = _service.GetSMSReminders().ToList()
            };

            return View(model);
        }
        [CheckAccess(AccessTo = "ToProductGroup")]
        [HttpPost]
        public IActionResult AddProductGroup(ProductGroupViewModel ProductGroup)
        {
            var AdminId = GetAdminId();
            ProductGroup.tbl_ProductGroup = _service.GetProductGroups().ToList();
            ProductGroup.tbl_SMSReminder = _service.GetSMSReminders().ToList();
            if (!ModelState.IsValid)
            {
                return View(ProductGroup);
            }


            var Errors = _service.AddProductGroup(ProductGroup);
            if (Errors.Count()>0)
            {
                foreach (var error in Errors)
                {
                    ModelState.AddModelError(error.Key, error.Value);
                }
                return View(ProductGroup);
            }
            var model = new ProductGroupViewModel()
            {
                tbl_ProductGroup = _service.GetProductGroups().ToList(),
                tbl_SMSReminder= ProductGroup.tbl_SMSReminder
            };
            ModelState.Clear();
            ViewBag.SuccessMessage = "گروه با موفقیت افزوده شد";
            return View(model);
        }
        [CheckAccess(AccessTo = "ToProductGroup")]

        public IActionResult EditProductGroup(int Id)
        {
            var model = _service.FillEditProductGroupModel(Id);
            if (model == null)
            {
                ViewBag.ErrorMessage = "گروه مورد نظر پیدا نشد";
                return View("Err");
            }
            return View(model);
        }
        
        [HttpPost]
        [CheckAccess(AccessTo = "ToProductGroup")]

        public IActionResult EditProductGroup(int Id, ProductGroupViewModel ProductGroupVM)
        {
            if (!ModelState.IsValid)
            {
                return View(ProductGroupVM);
            }
            var AdminId = GetAdminId();
            var ProductGroup = _context.tbl_ProductGroup.SingleOrDefault(s => s.ProductGroupID == Id && s.Admin_FK == AdminId);
            ProductGroupVM.tbl_SMSReminder = _service.GetSMSReminders().ToList();
            if (ProductGroup == null)
            {
                ViewBag.ErrorMessage = "گروه مورد نظر پیدا نشد";
                return View("Err");
            }
            var Errors=_service.UpdateProductGroup(ProductGroupVM, ProductGroup);
            if (Errors.Count()>0)
            {
                foreach (var error in Errors)
                {
                    ModelState.AddModelError(error.Key, error.Value);
                }
                return View(ProductGroupVM);
            }
            ViewBag.SuccessMessage = "محصول با موفقیت ویرایش شد";
            ViewBag.Return = true;
            return View(ProductGroupVM);
        }
        [CheckAccess(AccessTo = "ToProductGroup")]

        public IActionResult DeleteProductGroup(int Id)
        {
            _service.DeleteProductGroup(Id);
            return RedirectToAction("AddProductGroup", "Home");
        }
        [Route("Home/FindCustomerCode/{Code?}")]
        public IActionResult FindCustomerCode(string Code)
        {
            var CheckExist = _service.FindCustomerByCode(Code);
            if (CheckExist == null)
            {
                ViewBag.ErrorMessage = "مشتری پیدا نشد ممکن است حذف شده باشد";
                return View("Err");
            }

            return RedirectToAction("BuyCustomer", "Home", new { Id = CheckExist.CustomerID });
        }
        [CheckAccess(AccessTo = "ToBuy")]

        public IActionResult BuyCustomer(int Id)
        {
           
            var AdminId = GetAdminId();
            var Customer = _context.tbl_Customer.Include(i => i.tbl_CustomerGroup).SingleOrDefault(s => s.CustomerID == Id && s.IsActive == true && s.Admin_FK == AdminId && s.Accepted == true);
            if (Customer == null)
            {
                ViewBag.ErrorMessage = "پیدا نشد";
                return View("Err");
            }
            if (Customer.CustomerGroup_FK != null)
            {
                var DateNow = DateTime.Now.ToString("MM/dd/yyyy");
                var CheckBuyToDay = _context.tbl_Buy.Where(s => s.CustomerID_FK == Id && s.UseCredit == true && s.Date == DateNow && s.CustomerGroupId == Customer.CustomerGroup_FK && s.IsActive == true).ToList();
                var CheckBuyOnline = _context.tbl_CustomerBuyOnline.Where(w => w.Buy == true && w.StatusCode == 1&&w.DateSubmit== DateNow&&w.Customer_FK==Id).ToList();
                if (CheckBuyToDay != null|| CheckBuyOnline!=null)
                {
                    var SumAllBuy = CheckBuyToDay.Sum(u => u.Cash) + CheckBuyOnline.Sum(m => m.ProductPrice);
                    if (SumAllBuy >= Customer.tbl_CustomerGroup.MaxBuyDey)
                    {
                        Customer.tbl_CustomerGroup.MaxBuyDey = 0;
                    }
                    else
                    {
                        Customer.tbl_CustomerGroup.MaxBuyDey -= Convert.ToInt32(SumAllBuy);
                    }
                }

            }
            var pe = new PersianCalendar();

            if (Customer.GiftCart && Customer.ExpiryDate != null && Customer.ExpiryDate != "")
            {
                var SplitPesianDate = Customer.ExpiryDate.Split("/");
                DateTime ExpiryDate = new DateTime(Convert.ToInt32(SplitPesianDate[0]), Convert.ToInt32(SplitPesianDate[1]), Convert.ToInt32(SplitPesianDate[2]), pe);
                if (DateTime.Compare(ExpiryDate, DateTime.Now) < 0)
                {
                    ViewBag.ErrorMessage = "تاریخ انقضا کارت گذشته است";
                    return View("Err");
                }
            }

            var model = new BuyViewModel()
            {
                tbl_Customer = Customer,
                Products = _context.tbl_Product.Include(i => i.tbl_ProductGroup).Where(w => w.Admin_Fk == AdminId && w.IsActive == true).Take(5).ToList()

            };
            foreach (var Item in model.Products)
            {
                if (Item.GroupId != null)
                {
                    if (Item.tbl_ProductGroup.DateActive && Item.tbl_ProductGroup.Date != null && Item.tbl_ProductGroup.Date != "")
                    {
                        var SplitDate = Item.tbl_ProductGroup.Date.Split("/");
                        DateTime ProductDate = new DateTime(Convert.ToInt32(SplitDate[0]), Convert.ToInt32(SplitDate[1]), Convert.ToInt32(SplitDate[2]), pe);
                        var compare = DateTime.Compare(DateTime.Now, ProductDate);
                        if (compare == 1)
                        {
                            Item.tbl_ProductGroup.PercentOff = 0;
                            _context.tbl_ProductGroup.SingleOrDefault(s => s.ProductGroupID == Item.tbl_ProductGroup.ProductGroupID).DateActive = false;
                            _context.SaveChanges();
                        }
                    }

                }
            }

            return View(model);
        }
        [HttpPost]
        [CheckAccess(AccessTo = "ToBuy")]

        public IActionResult BuyCustomer(int Id, BuyViewModel model)
        {
            var AdminId = GetAdminId();
            model.Products = _context.tbl_Product.Include(i => i.tbl_ProductGroup).Where(w => w.Admin_Fk == AdminId && w.IsActive == true).Take(10).ToList();
            model.tbl_Customer = _context.tbl_Customer.Include(i => i.tbl_CustomerGroup).SingleOrDefault(s => s.CustomerID == Id && s.IsActive == true && s.Admin_FK == AdminId && s.Accepted == true);
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var Customer = _context.tbl_Customer.Include(i => i.tbl_CustomerGroup).SingleOrDefault(s => s.CustomerID == Id && s.IsActive == true && s.Admin_FK == AdminId && s.Accepted == true);
            if (Customer == null)
            {
                ViewBag.ErrorMessage = "پیدا نشد";
                return View("Err");
            }
            if (model.ProductsId != null)
            {
                if (model.ProductsCount.Count() != model.ProductsId.Count())
                {
                    ViewBag.errorMessage = "مشکلی پیش آمده لطفا دوباره تلاش کنید";
                    return View(model);
                }
            }

            if (model.FactorNumber != null)
            {
                var CheckFactorNumber = _context.tbl_Buy.SingleOrDefault(s => s.Admin_FK==AdminId && s.FactorNumber == model.FactorNumber && s.IsActive == true);
                if (CheckFactorNumber != null)
                {
                    ModelState.AddModelError("FactorNumber", "شماره فاکتور تکراری است");
                    return View(model);
                }
            }
            int? CashierId = null;
            if (!IsAdmin())
            {


                CashierId = Convert.ToInt32(User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
            }


            
            var ReceivedCash = model.PriceBuy;
            var cash = model.PriceBuy;
            var DateNow = DateTime.Now.ToString("MM/dd/yyyy");
            var BuyToDay = _context.tbl_Buy.Where(s => s.CustomerID_FK == Id && s.UseCredit == true && s.Date == DateNow && s.CustomerGroupId == Customer.CustomerGroup_FK && s.IsActive == true).ToList();
            var BuyToDayOnline = _context.tbl_CustomerBuyOnline.Where(w => w.Buy == true && w.StatusCode == 1 && w.DateSubmit == DateNow&&w.Customer_FK==Id).ToList();
            int? CustomerGroupId = null;
            Int64 SubPrice = 0;
            int MaxBuyDay = Convert.ToInt32(Customer.Price);
            Int64 SaveCash = 0;
            bool SaveProductOffToCard = (model.ProductsId != null && model.ProductsId.Count() != 0) ? model.SaveProductOffToCard : false;
            if (Customer.CustomerGroup_FK != null)
            {

                MaxBuyDay = model.tbl_Customer.tbl_CustomerGroup.MaxBuyDey - Convert.ToInt32(BuyToDay.Sum(s => s.Cash))- Convert.ToInt32(BuyToDayOnline.Sum(s => s.ProductPrice));
                if (MaxBuyDay < 0)
                {
                    MaxBuyDay = 0;
                }
                SaveCash = (model.PriceBuy * model.tbl_Customer.tbl_CustomerGroup.BuyPercent) / 100;
            }
            int? SubId = null;
            CustomerGroupId = Customer.CustomerGroup_FK;

            if (!model.DisableDiscount)
            {
                if (model.UseCredit)
                {


                    if (Customer.Price > MaxBuyDay)
                    {
                        if (MaxBuyDay < cash)
                        {
                            ReceivedCash -= MaxBuyDay;
                            
                        }
                        else
                        {
                            ReceivedCash = 0;
                        }
                    }
                    else
                    {
                        ReceivedCash -= Convert.ToInt32(model.tbl_Customer.Price);
                        if (ReceivedCash < 0)
                        {
                            ReceivedCash = 0;
                        }
                    }

                    var a = (cash - ReceivedCash);
                    Customer.Price -= (cash - ReceivedCash);
                    _context.SaveChanges();


                }
                else
                {

                    tbl_Customer SubCustomer = null;
                    if (Customer.SubMobile != null && Customer.SubMobile != "")
                    {
                        SubCustomer = _context.tbl_Customer.SingleOrDefault(f => f.Admin_FK == AdminId && f.IsActive == true && f.Mobile == Customer.SubMobile && f.Accepted == true);
                    }

                    if (SubCustomer != null && Customer.CustomerGroup_FK != null)
                    {
                        SubPrice = (model.PriceBuy * model.tbl_Customer.tbl_CustomerGroup.SubPercent) / 100;
                        SubCustomer.Price += SubPrice;
                        _context.SaveChanges();
                        SubId = SubCustomer.CustomerID;
                    }
                    ReceivedCash -= SaveCash;
                    Customer.Price += SaveCash;
                    _context.SaveChanges();


                }
            }

            string CustomerGroupName = null;
            if (Customer.CustomerGroup_FK != null)
            {
                CustomerGroupName = Customer.tbl_CustomerGroup.Name;
            }
           
            var buy = new tbl_Buy()
            {
                CashierEdit = null,
                CustomerID_FK = Id,
                Date = DateNow,
                FactorNumber = model.FactorNumber,
                UseCredit = model.UseCredit,
                Cash = cash,
                ReceivedCash = ReceivedCash,
                time = DateTime.Now.TimeOfDay.ToString(),
                CustomerGroupId = CustomerGroupId,
                CashierId = CashierId,
                Admin_FK = AdminId,
                IsActive = true,
                SubPrice = SubPrice,
                CustomerGroupName = CustomerGroupName,
                SubId = SubId,
                DisableDiscount = model.DisableDiscount,
                SaveProductOffToCard = SaveProductOffToCard,
                BuybyCustomer=false



            };
            _context.Add(buy);
            _context.SaveChanges();

            if (model.ProductsId != null)
            {
                int SaveToCardProductOff = 0;
                for (int i = 0; i < model.ProductsId.Count(); i++)
                {
                    var product = _context.tbl_Product.Include(n=> n.tbl_SMSReminder).Include(i => i.tbl_ProductGroup).ThenInclude(t=> t.tbl_SMSReminder).SingleOrDefault(s => s.ProductID == model.ProductsId[i] && s.IsActive == true && s.Admin_Fk == AdminId);
                    if (product != null)
                    {
                        tbl_SMSReminder SMSReminder=product.tbl_SMSReminder;
                        if (product.UseGroupSMSReminder&& product.tbl_ProductGroup?.SMSReminder_FK != null)
                        {
                          SMSReminder = product.tbl_ProductGroup.tbl_SMSReminder;
                            
                        }
                        if (SMSReminder!=null)
                        {
                            var CheckExistSMSReminder = _context.tbl_SendSMSReminder.SingleOrDefault(s => s.IsActive == true&&s.Product_FK==product.ProductID&&s.Customer_FK==Customer.CustomerID);
                            if (CheckExistSMSReminder!=null)
                            {
                                CheckExistSMSReminder.SMSReminder_FK = SMSReminder.ID;
                                CheckExistSMSReminder.SentCount = 0;
                                CheckExistSMSReminder.Buy_FK = buy.CashID;
                                CheckExistSMSReminder.Date = DateTime.Now.AddDays(SMSReminder.Days).ToString("MM/dd/yyyy");
                            }
                            else
                            {
                                var SendSMSReminder = new tbl_SendSMSReminder()
                                {
                                    IsActive = true,
                                    Customer_FK = Customer.CustomerID,
                                    Product_FK = product.ProductID,
                                    SMSReminder_FK = SMSReminder.ID,
                                    Buy_FK = buy.CashID,
                                    Date = DateTime.Now.AddDays(SMSReminder.Days).ToString("MM/dd/yyyy")


                                };
                                _context.Add(SendSMSReminder);
                                
                            }
                            _context.SaveChanges();
                        }
                        int productOff = product.PercentOff;
                        string GroupName = null;


                        if (product.GroupId != null)
                        {
                            productOff += product.tbl_ProductGroup.PercentOff;
                            GroupName = product.tbl_ProductGroup.Name;
                        }
                        if (model.SaveProductOffToCard && !model.DisableDiscount && !model.UseCredit)
                        {
                            SaveToCardProductOff += Convert.ToInt32(((product.Price * productOff) / 100));
                        }
                        _context.Add(new tbl_ProductToBuy()
                        {
                            ProductId = model.ProductsId[i],
                            CashId = buy.CashID,
                            Count = model.ProductsCount[i],
                            IsActive = true,
                            PrcentOff = productOff,
                            ProductName = product.Name,
                            ProductPrice = Convert.ToInt32(product.Price),
                            ProductGroupName = GroupName


                        });
                        _context.SaveChanges();
                    }
                }
                buy.ReceivedCash -= SaveToCardProductOff;
                _context.SaveChanges();
                Customer.Price += SaveToCardProductOff;
                _context.SaveChanges();
            }
            if (!Customer.GiftCart)
            {
                if (model.UseCredit)
                {
                    _service.SendAutoSMS("BuyCard", Customer.Mobile, Customer, buy);
                }
                else
                {
                    _service.SendAutoSMS("BuyCash", Customer.Mobile, Customer, buy);

                }
            }
            ViewBag.SuccessMessage = "خرید با موفقیت انجام شد";
            if (!model.UseCredit)
            {
                if (Customer.CustomerGroup_FK != null)
                {
                    if (Customer.tbl_CustomerGroup.UpgradeGroup != null && Customer.tbl_CustomerGroup.UpgradeGroup != 0)
                    {
                        var AllBuy = _context.tbl_Buy.Where(s => s.CustomerID_FK == Id && s.CustomerGroupId == model.tbl_Customer.CustomerGroup_FK && s.IsActive == true && s.UseCredit == false).ToList();
                        if (Customer.tbl_CustomerGroup.Cycle != 0)
                        {
                            foreach (var Items in AllBuy.ToList())
                            {
                                if (DateTime.Parse(Items.Date) < DateTime.Now.AddDays(-Customer.tbl_CustomerGroup.Cycle))
                                {
                                    AllBuy.Remove(Items);
                                }
                            }
                        }
                        if (AllBuy.Sum(s => s.Cash) >= Customer.tbl_CustomerGroup.PriceToUpgrade)
                        {

                            Customer.CustomerGroup_FK = Customer.tbl_CustomerGroup.UpgradeGroup;
                            _context.SaveChanges();
                            ViewBag.SuccessMessage = "خرید با موفقیت انجام شد و گروه مشتری ارتقا یافت";
                        }
                    }
                }
            }
            ModelState.Clear();

            var NewModel = new BuyViewModel()
            {
                Products = _context.tbl_Product.Include(i => i.tbl_ProductGroup).Where(w => w.Admin_Fk == AdminId && w.IsActive == true).Take(10).ToList(),
                tbl_Customer = _context.tbl_Customer.Include(i => i.tbl_CustomerGroup).SingleOrDefault(s => s.CustomerID == Id && s.IsActive == true && s.Admin_FK == AdminId)
            };
            if (NewModel.tbl_Customer.CustomerGroup_FK != null)
            {
                var CheckBuyToDay = _context.tbl_Buy.Where(s => s.CustomerID_FK == Id && s.UseCredit == true && s.Date == DateNow && s.CustomerGroupId == Customer.CustomerGroup_FK && s.IsActive == true).ToList();
                if (CheckBuyToDay != null)
                {
                    if (CheckBuyToDay.Sum(u => u.Cash) >= Customer.tbl_CustomerGroup.MaxBuyDey)
                    {
                        Customer.tbl_CustomerGroup.MaxBuyDey = 0;
                    }
                    else
                    {
                        Customer.tbl_CustomerGroup.MaxBuyDey -= Convert.ToInt32(CheckBuyToDay.Sum(u => u.Cash));
                    }
                }
            }

            return View(NewModel);
        }
        [SkipCheckCookie]
        public List<string> FindProduct(string Name)
        {
            var txt = "<tr class='Product'><input type='hidden' name='ProductsId' value='@PRoDUctiD' /><td class='Delete'> <button type='button' class='btn btn-default btn-circle waves-effect waves-circle waves-float'>✕</button></td><td>@NaMe</td><td class='ProductPrice'>@PRoDuctPriSe</td><td>@PRodUcTGroup</td><td>@PRodUcTOfF</td><td class='ProductPriceOff'>@PROduCtPRiCeOFf</td> <td class='col-1'><input name='ProductsCount' type='number' class='form-control' value='1' min='1' /></td></tr>";
            var products = _service.SearchProductByName(Name).Include(i => i.tbl_ProductGroup).Take(5).ToList();
            var StringList = new List<string>();

            foreach (var Item in products)
            {
                var ProductGroupName = "";
                var PercentOff = 0;
                var ProductPriceOff = 0;

                if (Item.GroupId == null || Item.tbl_ProductGroup.DateActive != false)
                {
                    ProductGroupName = "";
                    PercentOff = Item.PercentOff;
                    ProductPriceOff = Convert.ToInt32((Item.Price - ((Item.Price * Item.PercentOff) / 100)));
                }
                else
                {
                    ProductGroupName = Item.tbl_ProductGroup.Name;
                    PercentOff = Item.PercentOff + Item.tbl_ProductGroup.PercentOff;
                    ProductPriceOff = Convert.ToInt32(Item.Price - ((Item.Price * (Item.PercentOff + Item.tbl_ProductGroup.PercentOff)) / 100));
                }

                var addtxt =
                    txt.Replace("@PRoDUctiD", Item.ProductID.ToString())
                    .Replace("@NaMe", Item.Name)
                    .Replace("@PRoDuctPriSe", Item.Price.ToString("n0"))
                    .Replace("@PRodUcTGroup", ProductGroupName)
                    .Replace("@PRodUcTOfF", "% " + PercentOff.ToString())
                    .Replace("@PROduCtPRiCeOFf", ProductPriceOff.ToString("n0"));
                StringList.Add(addtxt);
            }

            return StringList;
        }
        [CheckAccess(AccessTo = "ToReportBuy")]

        public IActionResult ReportBuy(string search, string Export, string FromDate, string ToDate, string CustomerName, string CashierName, int MinCash, int MaxCash, string FactorNumber, string DisableDiscount = "0", string SaveProductOffToCard = "0", string UseCredit = "0", string GiftCard = "0", string Status = "0",string BuyType="0", int Page = 1)
        {
           
            var BuyReport = _service.BuyCustomerReport(search, Export, CustomerName, CashierName, MinCash, MaxCash, FactorNumber, DisableDiscount, SaveProductOffToCard, UseCredit, GiftCard, Status, BuyType)
                .Include(i => i.tbl_Customer)
                .Include(l => l.tbl_Cashier)
                .Include(j => j.tbl_admin).OrderByDescending(o => o.CashID).ToList();
            BuyReport = _service.BuyCustomerReportDateFilter(FromDate,ToDate,BuyReport);
            if (!String.IsNullOrEmpty(Export))
            {
                return File(
                        _service.GetBuyReportExcel(BuyReport),
                        contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileDownloadName: DateTime.Now+ ".xlsx"
                        );
            }
            if (Page == 0)
            {
                Page = 1;
            }
            ViewBag.PageNow = Page;
            var x = 20;
            var skip = (Page - 1) * x;
            ViewBag.PageCount = paging.GetPageCount(BuyReport.Count(),x);

            ViewBag.FromDate = FromDate;
            ViewBag.ToDate = ToDate;
            ViewBag.CustomerName = CustomerName;
            ViewBag.CashierName = CashierName;
            ViewBag.MinCash = MinCash;
            ViewBag.MaxCash = MaxCash;
            ViewBag.FactorNumber = FactorNumber;
            ViewBag.UseCredit = UseCredit;
            ViewBag.GiftCard = GiftCard;
            ViewBag.Status = Status;
            ViewBag.SaveProductOffToCard = SaveProductOffToCard;
            ViewBag.DisableDiscount = DisableDiscount;
            ViewBag.BuyType = BuyType;
            if (FromDate == "" || ToDate == "")
            {
                ViewBag.FromDate = "";
                ViewBag.ToDate = "";
            }
            return View(BuyReport.Skip(skip).Take(x).ToList());
        }
        [CheckAccess(AccessTo = "ToBuy")]

        public bool DeleteBuy(int Id)
        {
            return _service.DeleteBuy(Id);
        }
        public IActionResult AddGiftCard(int Page = 1)
        {
            var GiftCards = _service.GetGiftCards().OrderByDescending(o => o.CustomerID).ToList();
            if (Page == 0)
            {
                return RedirectToAction("AddGiftCard");
            }
            ViewBag.PageNow = Page;
            var x = 20;
            var skip = (Page - 1) * x;
            ViewBag.PageCount =paging.GetPageCount(GiftCards.Count(),x);
            var model = new AddGiftCardViewModel()
            {
                tbl_Customer = GiftCards.Skip(skip).Take(x).ToList()
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult AddGiftCard(AddGiftCardViewModel model, int Page = 1)
        {
            if (Page == 0)
            {
                return RedirectToAction("AddGiftCard");
            }
            model.tbl_Customer = new List<tbl_Customer>();
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (_service.FindCustomerByCode(model.Code)!=null)
            {
                ModelState.AddModelError("Code", "کد کارت در سیستم موجود است");
                return View(model);
            }
            _service.AddGiftCard(model);
            
            ViewBag.SuccessMessage = "افزوده شد";
            ViewBag.Return = true;
            ViewBag.CustomRout = "/Home/AddGiftCard";
            return View(model);
        }

        public IActionResult EditGiftCard(int Id)
        {
            var GiftCard = _service.FindGiftCard(Id);
            if (GiftCard == null)
            {
                ViewBag.ErrorMessage = "کارت هدیه پیدا نشد";
                return View("Err");
            }
            var model = new AddGiftCardViewModel()
            {
                Code = GiftCard.Code,
                ExpiryDate = GiftCard.ExpiryDate,
                Family = GiftCard.Family,
                Name = GiftCard.Name,
                Price = Convert.ToInt32(GiftCard.Price)

            };
            return View(model);
        }
        [HttpPost]
        public IActionResult EditGiftCard(int Id, AddGiftCardViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var GiftCard = _service.FindGiftCard(Id);
            if (GiftCard.Code!=model.Code&&_service.FindCustomerByCode(model.Code)!=null)
            {
                ViewBag.errorMessage = "کد کارت در سیستم موجود است";
                return View(model);
            }

            _service.UpdateGiftCard(model, GiftCard);
            ViewBag.SuccessMessage = "کارت هدیه با موفقیت ویرایش شد";
            ViewBag.Return = true;
            return View();
        }
        [CheckAccess(AccessTo = "ToCustomer")]
        public IActionResult DeleteGiftCard(int Id)
        {
            _service.DeleteGiftCard(Id);
            return Redirect("/Home/AddGiftCard");
        }
        [CheckAccess(AccessTo = "ToReportCustomer")]

        public IActionResult ReportCustomer(string search, string Export, string SendSMSToAll, string Name, List<string> CustomValues, string Code, string Mobile, string Birth, string DayAndMonth, string State, string City, string FromDate, string ToDate, string InactiveFromDate, string InactiveToDate, int Page = 1, string CustomerGroup = "همه", int MinCountBuy=0)
        {
            var AdminId = GetAdminId();
            var Customers = _context.tbl_Customer
                .Include(i => i.address)
                .Include(d => d.tbl_Buy)
                .Include(l => l.tbl_FieldToCustomer)
                .ThenInclude(t => t.tbl_CustomField)
                .Where(w => w.IsActive == true && w.Admin_FK == AdminId && w.GiftCart == false && w.Accepted == true).ToList();
            if ((search != null && search != "") || (Export != null && Export != "")|| SendSMSToAll!=null)
            {
                if (SendSMSToAll != null)
                {
                    var url = Request.GetEncodedUrl();
                    url=url.Replace("ReportCustomer", "SendSMSToAllCustomer");
                    return Redirect(url);

                }
                var CustomFields = _service.GetCustomFields().ToList();

                if (CustomValues != null && CustomValues.Count() > 0)
                {
                    var NewCustomer = new List<tbl_FieldToCustomer>();
                    var OneTime = false;
                    for (var i = 0; i < CustomValues.Count(); i++)
                    {
                        if (!String.IsNullOrEmpty(CustomValues[i]))
                        {

                            if (!OneTime)
                            {
                                NewCustomer = _context.tbl_FieldToCustomer.Include(i => i.tbl_Customer).Include(l => l.tbl_CustomField).Where(w => w.tbl_CustomField.IsActive == true && w.CustomFieldFK == CustomFields[i].Id && w.FieldValue == CustomValues[i]).ToList();
                                OneTime = true;

                            }
                            else
                            {
                                foreach (var Customer in NewCustomer.ToList())
                                {
                                    var CheckExist = _context.tbl_FieldToCustomer.SingleOrDefault(f => f.CustomFieldFK == CustomFields[i].Id && f.CustomerFK == Customer.CustomerFK && f.FieldValue == CustomValues[i]);
                                    if (CheckExist == null)
                                    {
                                        NewCustomer.Remove(Customer);
                                    }
                                }
                            }
                        }
                    }


                    if (OneTime)
                    {
                        Customers = NewCustomer.Select(s => s.tbl_Customer).ToList();
                        Customers = Customers.Where(w => w.Accepted == true && w.IsActive == true).ToList();
                    }



                }



                if (!String.IsNullOrEmpty(Code))
                {
                    Customers = Customers.Where(w => w.Code == Code).ToList();
                }
                if (!String.IsNullOrEmpty(Mobile))
                {
                    Customers = Customers.Where(w => w.Mobile == Mobile).ToList();
                }
                if (!String.IsNullOrEmpty(Name))
                {
                    Customers = Customers = Customers.Where(w => w.Name.Contains(Name) || w.Family.Contains(Name) || (w.Name + " " + w.Family).Contains(Name)).ToList();
                }
                if (!String.IsNullOrEmpty(State))
                {
                    Customers = Customers.Where(w => w.addressFk != null&& w.address.State != null && w.address.State.Contains(State)).ToList();
                }
                if (!String.IsNullOrEmpty(City))
                {
                    Customers = Customers.Where(w => w.addressFk != null && w.address.City != null && w.address.City.Contains(City)).ToList();
                }
                if (CheckItems.PersianDateIsValid(Birth))
                {
                    var BirthSplit = Birth.Split("/");

                    if (DayAndMonth == "on")
                    {
                        Customers = Customers.Where(w => w.Birth != "" && w.Birth != null).ToList();
                        foreach (var Item in Customers.ToList())
                        {
                            if (Item.Birth.Split("/")[1] + Item.Birth.Split("/")[2] != BirthSplit[1] + BirthSplit[2])
                            {
                                Customers.Remove(Item);
                            }

                        }
                    }
                    else
                    {
                        Customers = Customers.Where(w => w.Birth == Birth).ToList();

                    }

                }
                if (CustomerGroup != "همه")
                {
                    if (CustomerGroup == "مشتریان بدون گروه")
                    {
                        Customers = Customers.Where(w => w.CustomerGroup_FK == null).ToList();
                    }
                    else
                    {
                        var CheckCustomerGroup = _service.FindCustomerGroupByName(CustomerGroup);
                        if (CheckCustomerGroup != null)
                        {
                            Customers = Customers.Where(w => w.CustomerGroup_FK == CheckCustomerGroup.Id).ToList();
                        }

                    }
                }
                var pe = new PersianCalendar();

                if (CheckItems.PersianDateIsValid(FromDate) && CheckItems.PersianDateIsValid(ToDate))
                {
                    var SplitFrom = FromDate.Split("/");
                    var SplitTo = ToDate.Split("/");
                    foreach (var Item in Customers.ToList())
                    {

                        DateTime MinDate = new DateTime(Convert.ToInt32(SplitFrom[0]), Convert.ToInt32(SplitFrom[1]), Convert.ToInt32(SplitFrom[2]), pe);
                        DateTime MaxDate = new DateTime(Convert.ToInt32(SplitTo[0]), Convert.ToInt32(SplitTo[1]), Convert.ToInt32(SplitTo[2]), pe);

                        if ((DateTime.Parse(DateTime.Parse(Item.Date).ToString("MM/dd/yyyy")) < MinDate) || (DateTime.Parse(DateTime.Parse(Item.Date).ToString("MM/dd/yyyy")) > MaxDate))
                        {
                            Customers.Remove(Item);
                        }
                    }
                }
                if (MinCountBuy > 0)
                {
                    Customers = Customers.Where(w => w.tbl_Buy.Where(h => h.IsActive == true).ToList().Count() >= MinCountBuy).ToList();
                }
                if (CheckItems.PersianDateIsValid(InactiveFromDate) && CheckItems.PersianDateIsValid(InactiveToDate))
                {
                    var FromDateSplit = InactiveFromDate.Split("/");
                    var ToDateSplit = InactiveToDate.Split("/");

                    DateTime FromDateTime = new DateTime(Convert.ToInt32(FromDateSplit[0]), Convert.ToInt32(FromDateSplit[1]), Convert.ToInt32(FromDateSplit[2]), pe);
                    DateTime ToDateTime = new DateTime(Convert.ToInt32(ToDateSplit[0]), Convert.ToInt32(ToDateSplit[1]), Convert.ToInt32(ToDateSplit[2]), pe);
                    var RemoveCustomers = Customers.Where(w => w.tbl_Buy.Where(h => h.IsActive == true && Convert.ToDateTime(h.Date) >= FromDateTime && Convert.ToDateTime(h.Date) <= ToDateTime).Any()).ToList();
                    foreach (var Item in RemoveCustomers)
                    {
                        Customers.Remove(Item);
                    }
                }


                if (!String.IsNullOrEmpty(Export))
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add(sheetName: "ReportCustomer");
                        int currentRow = 1;

                        worksheet.Cell(currentRow, column: 1).Value = "نام";
                        worksheet.Cell(currentRow, column: 2).Value = "نام خانوادگی";
                        worksheet.Cell(currentRow, column: 3).Value = "کد کاربری";
                        worksheet.Cell(currentRow, column: 4).Value = "شماره همراه";
                        worksheet.Cell(currentRow, column: 5).Value = "شماره همراه معرف";
                        worksheet.Cell(currentRow, column: 6).Value = "تاریخ تولد";
                        worksheet.Cell(currentRow, column: 7).Value = "شماره ثابت";
                        worksheet.Cell(currentRow, column: 8).Value = "کلمه عبور";
                        worksheet.Cell(currentRow, column: 9).Value = "ایمیل";
                        worksheet.Cell(currentRow, column: 10).Value = "توضییحات";
                        worksheet.Cell(currentRow, column: 11).Value = "تاریخ ثبت";
                        worksheet.Cell(currentRow, column: 12).Value = "اعتبار";
                        worksheet.Cell(currentRow, column: 13).Value = "استان";
                        worksheet.Cell(currentRow, column: 14).Value = "شهر";
                        worksheet.Cell(currentRow, column: 15).Value = "آدرس";
                        var column = 15;
                        foreach (var customfield in CustomFields)
                        {
                            column++;
                            worksheet.Cell(currentRow, column).SetValue<string>(customfield.FieldName);

                        }




                        foreach (var customer in Customers)
                        {

                            currentRow++;
                            worksheet.Cell(currentRow, column: 1).Value = customer.Name;
                            worksheet.Cell(currentRow, column: 2).Value = customer.Family;
                            worksheet.Cell(currentRow, column: 3).SetValue<string>(customer.Code);
                            worksheet.Cell(currentRow, column: 4).SetValue<string>(customer.Mobile);
                            worksheet.Cell(currentRow, column: 5).SetValue<string>(customer.SubMobile);
                            worksheet.Cell(currentRow, column: 6).Value = customer.Birth;
                            worksheet.Cell(currentRow, column: 7).Value = customer.Tell;
                            worksheet.Cell(currentRow, column: 8).Value = customer.password;
                            worksheet.Cell(currentRow, column: 9).Value = customer.Email;
                            worksheet.Cell(currentRow, column: 10).Value = customer.info;
                            worksheet.Cell(currentRow, column: 11).Value = customer.Date;
                            worksheet.Cell(currentRow, column: 12).Value = customer.Price;
                            if (customer.addressFk != null)
                            {
                                worksheet.Cell(currentRow, column: 13).Value = customer.address.State;
                                worksheet.Cell(currentRow, column: 14).Value = customer.address.City;
                                worksheet.Cell(currentRow, column: 15).Value = customer.address.Extra;
                            }
                            column = 15;
                            if (CustomFields.Count() > 0)
                            {

                                for (int i = 0; i < CustomFields.Count(); i++)
                                {
                                    column++;
                                    var customfieldvalue = _context.tbl_FieldToCustomer.SingleOrDefault(s => s.CustomerFK == customer.CustomerID && s.CustomFieldFK == CustomFields[i].Id);
                                    if (customfieldvalue != null)
                                    {
                                        worksheet.Cell(currentRow, column: column).SetValue<string>(customfieldvalue.FieldValue);
                                    }
                                    else
                                    {
                                        worksheet.Cell(currentRow, column: column).SetValue<string>("");
                                    }


                                }
                            }
                        }

                        using (var stream = new MemoryStream())
                        {
                            workbook.SaveAs(stream);
                            var content = stream.ToArray();
                            return File(
                            content,
                            contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            fileDownloadName: "ReportCustomer.xlsx"
                            );
                        }
                    }
                }
                
            }
            if (Page == 0)
            {
                Page = 1;
            }
            ViewBag.PageNow = Page;
            ViewBag.PageCount = 0;
            var x = 20;
            var skip = (Page - 1) * x;
            if (Customers.Count() > 0)
            {
                double PageCount = Convert.ToDouble(Customers.Count()) / x;
                if (PageCount > Customers.Count() / x && PageCount > 1)
                {
                    PageCount += 1;
                }
                ViewBag.PageCount = Convert.ToInt32(Math.Floor(PageCount));

            }
            ViewBag.FromDate = FromDate;
            ViewBag.ToDate = ToDate;
            ViewBag.Birth = Birth;
            ViewBag.Code = Code;
            ViewBag.Mobile = Mobile;
            ViewBag.State = State;
            ViewBag.City = City;
            ViewBag.MinCountBuy = MinCountBuy;
            ViewBag.CustomerGroup = CustomerGroup;
            ViewBag.Name = Name;
            ViewBag.CustomField = _context.tbl_CustomField.Where(w => w.IsActive == true && w.Admin_Fk == AdminId).ToList();
            ViewBag.CustomFieldValues = CustomValues;
            ViewBag.CustomFieldValuestf = false;
            ViewBag.DayAndMonth = false;
            ViewBag.InactiveFromDate = InactiveFromDate;
            ViewBag.InactiveToDate = InactiveToDate;
            if (DayAndMonth == "on")
            {
                ViewBag.DayAndMonth = true;

            }
            if (CustomValues.Count() > 0)
            {
                ViewBag.CustomFieldValuestf = true;

            }




            if (FromDate == "" || ToDate == "")
            {
                ViewBag.FromDate = "";
                ViewBag.ToDate = "";
            }
            var model = new ReportCustomerViewModel()
            {
                Customers = Customers.Skip(skip).Take(x).ToList(),
                CustomerGroupName = _context.tbl_CustomerGroup.Where(w => w.IsActive == true && w.AdminId_FK == AdminId).Select(s => s.Name).ToList()
            };
            return View(model);
        }
        public IActionResult AdminSetting()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("NotAccess");
            }
            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == GetAdminId());
            var model = new AdminSettingViewModel()
            {
                Family = admin.Family,
                Name = admin.Name,
                ShopName = admin.ShopName,
                UserName = admin.UserName
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult AdminSetting(AdminSettingViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (!IsAdmin())
            {
                return RedirectToAction("NotAccess");
            }
            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == GetAdminId());
            var CheckUserName = _context.tbl_admin.SingleOrDefault(s => s.AdminID != admin.AdminID && s.UserName == model.UserName);
            if (CheckUserName != null)
            {
                ModelState.AddModelError("UserName", "نام کاربری قبلا توسط فرد دیگر استفاده شده");
                return View(model);
            }
            
            admin.UserName = model.UserName;
            admin.Name = model.Name;
            admin.Family = model.Family;
            admin.ShopName = model.ShopName;
            _context.SaveChanges();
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
            ViewBag.SuccessMessage = "اطلاعات با موفقیت ویرایش";
            return View(model);
        }
        public IActionResult ChangePassword()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("NotAccess");
            }
            return View();
        }
        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {

            if (!IsAdmin())
            {
                return RedirectToAction("NotAccess");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (!IsAdmin())
            {
                return RedirectToAction("NotAccess");
            }

            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == GetAdminId());
            if (admin.Password != SecurityHelper.EncodePasswordMd5(model.Currentpassword))
            {
                ModelState.AddModelError("Currentpassword", "کلمه عبور فعلی صحیح نیست");
                return View();
            }
            admin.Password = SecurityHelper.EncodePasswordMd5(model.Password);
            _context.SaveChanges();
            ViewBag.SuccessMessage = "کلمه عبور با موفقیت ویرایش شد";
            ViewBag.Return = true;
            return View();
        }
        public IActionResult SMSSetting()
        {
            
            if (!IsAdmin())
            {
                return RedirectToAction("NotAccess");
            }
            ViewBag.SMSItems = _service.GetSMSItemsString();
            var SMSSetting = _context.tbl_SMSSetting.SingleOrDefault(s => s.Admin_Fk == GetAdminId());
            return View(SMSSetting);
        }
        [HttpPost]
        public IActionResult SMSSetting(tbl_SMSSetting model)
        {
          
            if (!IsAdmin())
            {
                return RedirectToAction("NotAccess");
            }
            ViewBag.SMSItems = _service.GetSMSItemsString();
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var SMSSetting = _context.tbl_SMSSetting.SingleOrDefault(s => s.Admin_Fk == GetAdminId());
            SMSSetting.AddCustomer = model.AddCustomer;
            SMSSetting.AddCustomerTxt = model.AddCustomerTxt;
            SMSSetting.BirthDay = model.BirthDay;
            SMSSetting.BirthDayTxt = model.BirthDayTxt;
            SMSSetting.BuyCard = model.BuyCard;
            SMSSetting.BuyCardTxt = model.BuyCardTxt;
            SMSSetting.BuyCash = model.BuyCash;
            SMSSetting.BuyCashTxt = model.BuyCashTxt;
            _context.SaveChanges();
            ViewBag.SuccessMessage = "انجام شد";
            return View(SMSSetting);
        }
        [CheckAccess(AccessTo = "ToSMS")]

        public IActionResult SendNotificationsGroup()
        {
            var AdminId = GetAdminId();
            var model = new SendNotificationGroupViewModel()
            {
                CustomerGroups = _context.tbl_CustomerGroup.Include(i => i.tbl_Customer).Where(w => w.IsActive == true && w.AdminId_FK == AdminId).ToList(),
                CustomersCount = _context.tbl_Customer.Where(w => w.Accepted == true && w.IsActive == true && w.Admin_FK == AdminId && w.GiftCart == false).ToList().Count()
            };

            return View(model);
        }
        [HttpPost]
        [CheckAccess(AccessTo = "ToSMS")]

        public IActionResult SendNotificationsGroup(SendNotificationGroupViewModel SMS, bool SendToAll)
        {
           
            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == GetAdminId());
            var Customers = _context.tbl_Customer.Include(i => i.tbl_CustomerGroup).Where(w => w.Accepted == true && w.IsActive == true && w.Admin_FK == admin.AdminID && w.GiftCart == false).ToList();

            SMS.CustomerGroups = _context.tbl_CustomerGroup.Include(i => i.tbl_Customer).Where(w => w.IsActive == true && w.AdminId_FK == admin.AdminID).ToList();
            SMS.CustomersCount = Customers.Count();
            if (!ModelState.IsValid)
            {
                return View(SMS);
            }
            
            tbl_Notifications Notifications;
            if (SendToAll)
            {


                Notifications = new tbl_Notifications()
                {
                    IsGroup = true,
                    DateSend = DateTime.Now,
                    Text = SMS.SMSText,
                    Admin_FK = admin.AdminID,
                    IsBigAdminSend = false,
                    SendToAll = true,
                    IsActive = true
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

                return View(SMS);
            }
            if (SMS.SelectedGroups == null || SMS.SelectedGroups.Count() == 0)
            {
                return View(SMS);
            }
            var CustomerGroups = new List<tbl_CustomerGroup>();

            foreach (var Item in SMS.SelectedGroups)
            {
                var CheckExistGroup = _context.tbl_CustomerGroup.Include(i => i.tbl_Customer).SingleOrDefault(s => s.IsActive == true && s.Id == Item);
                if (CheckExistGroup == null)
                {
                    ViewBag.errorMessage = "مشکلی پیش آمده";
                    return View(SMS);
                }
                CustomerGroups.Add(CheckExistGroup);
            }



            var SentGroups = new List<tbl_NotificationsToCustomer>();
            Notifications = new tbl_Notifications()
            {
                IsGroup = true,
                DateSend = DateTime.Now,
                Text = SMS.SMSText,
                Admin_FK = admin.AdminID,
                IsBigAdminSend = false,
                SendToAll = false,
                IsActive = true
            };
            _context.Add(Notifications);
            _context.SaveChanges();
            foreach (var Item in SMS.SelectedGroups)
            {

                var CheckExistGroup = _context.tbl_CustomerGroup.Include(i => i.tbl_Customer).SingleOrDefault(s => s.IsActive == true && s.Id == Item);
                if (CheckExistGroup == null)
                {
                    ViewBag.errorMessage = "مشکلی پیش آمده";
                    return View(SMS);
                }
                SentGroups.Add(new tbl_NotificationsToCustomer()
                {
                    Notifications_FK = Notifications.Id,
                    SendToAll = false,
                    CustomerGroup_FK = CheckExistGroup.Id

                });
            }


            _context.AddRange(SentGroups);
            _context.SaveChanges();
            ViewBag.SuccessMessage = "انجام شد";

            return View(SMS);
        }
        [CheckAccess(AccessTo = "ToSMS")]

        public IActionResult SendSMSGroup()
        {
            var AdminId = GetAdminId();
            var model = new SendSMSGroupViewModel()
            {
                CustomerGroups = _context.tbl_CustomerGroup.Where(w => w.IsActive == true && w.AdminId_FK == AdminId).ToList(),
                CustomersCount = _context.tbl_Customer.Where(w => w.Accepted == true && w.IsActive == true && w.Admin_FK == AdminId && w.GiftCart == false).Count()
            };
            ViewBag.SMSItems = _service.GetSMSItemsString();
            return View(model);
        }
        [HttpPost]
        [CheckAccess(AccessTo = "ToSMS")]

        public IActionResult SendSMSGroup(SendSMSGroupViewModel SMS, bool SendToAll)
        {
            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == GetAdminId());
            var Customers = _context.tbl_Customer.Include(i => i.tbl_CustomerGroup).Where(w => w.Accepted == true && w.IsActive == true && w.Admin_FK == admin.AdminID && w.GiftCart == false).ToList();

            SMS.CustomerGroups = _context.tbl_CustomerGroup.Include(i => i.tbl_Customer).Where(w => w.IsActive == true && w.AdminId_FK == admin.AdminID).ToList();
            SMS.CustomersCount = Customers.Count();
            ViewBag.SMSItems = _service.GetSMSItemsString();
            if (!ModelState.IsValid)
            {
                return View(SMS);
            }
           
            string SMSText = "";
            var SMSPanel = new NikSMS(admin);
            tbl_SentSMS SentSMS;
            var SMSTextCount = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(SMS.SMSText.Length) / 50));

            if (SendToAll)
            {
                if (!_service.CheckSMSCount(SMS.CustomersCount * SMSTextCount, admin))
                {
                    ViewBag.errorMessage = "تعداد پیامک ها کافی نیست";
                    return View(SMS);
                }

                string GroupName = "";
                SentSMS = new tbl_SentSMS()
                {
                    IsGroup = true,
                    DateSend = DateTime.Now,
                    SMSText = SMS.SMSText,
                    AdminId = admin.AdminID,
                    IsAutomatic = false,
                    SendToAll = true
                };
                _context.Add(SentSMS);
                _context.SaveChanges();
                var SMSList = new List<string>();
                foreach (var customer in Customers)
                {

                    GroupName = "";
                    if (customer.CustomerGroup_FK != null)
                    {
                        GroupName = customer.tbl_CustomerGroup.Name;
                    }
                    SMSText = SMS.SMSText;
                    SMSText = SMSText.Replace("[(GroupName)]", GroupName)
                        .Replace("[(CustomerName)]", customer.Name)
                        .Replace("[(CustomerFamily)]", customer.Family).Trim();
                    SMSText = _service.ReplaceCustomFieldsSMSText(SMSText, customer.CustomerID);
                    SMSList.Add(SMSText);
                    

                }
                SMSPanel.SendGroup(Customers.Select(s=> s.Mobile).ToList(), SMSList);

                _service.CalculateSMS(Customers.Count() * SMSTextCount, admin);
                ViewBag.SuccessMessage = "انجام شد";

                return View(SMS);
            }
            if (SMS.SelectedGroups == null || SMS.SelectedGroups.Count() == 0)
            {
                return View(SMS);
            }
            var CustomerGroups = new List<tbl_CustomerGroup>();

            foreach (var Item in SMS.SelectedGroups)
            {
                var CheckExistGroup = _context.tbl_CustomerGroup.Include(i => i.tbl_Customer).SingleOrDefault(s => s.IsActive == true && s.Id == Item);
                if (CheckExistGroup == null)
                {
                    ViewBag.errorMessage = "مشکلی پیش آمده";
                    return View(SMS);
                }
                CustomerGroups.Add(CheckExistGroup);
            }
            if (!_service.CheckSMSCount(CustomerGroups.Sum(s => s.tbl_Customer.Count()) * SMSTextCount, admin))
            {
                ViewBag.errorMessage = "تعداد پیامک ها کافی نیست";
                return View(SMS);
            }

            var Numbers = new List<string>();
            var SentGroups = new List<tbl_SentSMSToCustomer>();
            SentSMS = new tbl_SentSMS()
            {
                IsGroup = true,
                DateSend = DateTime.Now,
                SMSText = SMS.SMSText,
                AdminId = admin.AdminID,
                IsAutomatic = false,
                SendToAll = false
            };
            _context.Add(SentSMS);
            _context.SaveChanges();
            foreach (var Item in SMS.SelectedGroups)
            {
                SentGroups.Add(new tbl_SentSMSToCustomer()
                {
                    CustomerGroup_FK = Item,
                    SentSMS_FK = SentSMS.Id,

                });
                var CustomersInGroup = _context.tbl_Customer.Include(i => i.tbl_CustomerGroup).Where(w => w.IsActive == true && w.CustomerGroup_FK == Item && w.GiftCart == false && w.Accepted == true).ToList();
                Numbers.AddRange(CustomersInGroup.Select(s => s.Mobile).ToList());
                var SMSList = new List<string>();
                foreach (var Customer in CustomersInGroup)
                {
                    SMSText = SMS.SMSText;
                    SMSText = SMSText.Replace("[(GroupName)]", Customer.tbl_CustomerGroup.Name)
                        .Replace("[(CustomerName)]", Customer.Name)
                        .Replace("[(CustomerFamily)]", Customer.Family).Trim();
                    SMSText = _service.ReplaceCustomFieldsSMSText(SMSText, Customer.CustomerID);
                    SMSList.Add(SMSText);
                }
                SMSPanel.SendGroup(CustomersInGroup.Select(s=> s.Mobile).ToList(), SMSList);
            }


            _context.AddRange(SentGroups);
            _context.SaveChanges();
            _service.CalculateSMS(Numbers.Count() * SMSTextCount, admin);
            ViewBag.SuccessMessage = "انجام شد";

            return View(SMS);
        }
        [CheckAccess(AccessTo = "ToSMS")]

        public IActionResult ShowSMSGroupSent(int Page = 1)
        {
            
            if (Page == 0)
            {
                return RedirectToAction("ShowSMSGroupSent", "Home");
            }
            ViewBag.PageNow = Page;
            ViewBag.PageCount = 0;
            var x = 20;

            var SMS = _context.tbl_SentSMS.OrderByDescending(o => o.Id).Include(i => i.tbl_SentSMSToCustomer).ThenInclude(t => t.tbl_CustomerGroup).Where(w => w.AdminId == GetAdminId() && w.IsGroup == true && w.IsAutomatic == false).ToList();
            if (SMS.Count() > 0)
            {
                double PageCount = Convert.ToDouble(SMS.Count()) / x;
                if (PageCount > (SMS.Count() / x) && PageCount > 1)
                {
                    PageCount += 1;
                }
                ViewBag.PageCount = Convert.ToInt32(Math.Floor(PageCount));

            }
            var skip = (Page - 1) * x;

            var model = SMS.Skip(skip).Take(x).ToList();
            return View(model);
        }
        [CheckAccess(AccessTo = "ToSMS")]

        public IActionResult SendNotificationToCustomer(List<int> Users)
        {
            
            var CustomersList = new List<tbl_Customer>();
            foreach (var Item in Users)
            {
                var CheckExist = _context.tbl_Customer.SingleOrDefault(s => s.CustomerID == Item && s.Admin_FK == GetAdminId() && s.IsActive == true && s.Accepted == true);
                if (CheckExist != null)
                {
                    CustomersList.Add(CheckExist);
                }
            }
            var model = new SendNotificationToCustomer()
            {
                Customers = CustomersList
            };
            return View(model);
        }
        [HttpPost]
        [CheckAccess(AccessTo = "ToSMS")]

        public IActionResult SendNotificationToCustomer(SendNotificationToCustomer SMS, List<int> Users)
        {
            
            var adminId = GetAdminId();
            SMS.Customers = new List<tbl_Customer>();
            foreach (var Item in Users)
            {
                var CheckExist = _context.tbl_Customer.SingleOrDefault(s => s.CustomerID == Item && s.IsActive == true && s.Accepted == true && s.Admin_FK == adminId);
                if (CheckExist != null)
                {
                    SMS.Customers.Add(CheckExist);
                }
            }
            if (!ModelState.IsValid)
            {
                return View(SMS);
            }
            var CustomersList = new List<tbl_Customer>();
            var NotificationsToCustomer = new List<tbl_NotificationsToCustomer>();

            var Notifications = new tbl_Notifications()
            {
                IsGroup = false,
                DateSend = DateTime.Now,
                Text = SMS.SMSText,
                Admin_FK = adminId,
                IsBigAdminSend = false,
                SendToAll = false,
                IsActive = true
            };
            _context.Add(Notifications);
            _context.SaveChanges();

            foreach (var Item in SMS.SelectedCustomers)
            {
                var Customer = _context.tbl_Customer.SingleOrDefault(s => s.CustomerID == Item && s.IsActive == true && s.Accepted == true && s.Admin_FK == adminId);
                if (Customer != null)
                {
                    CustomersList.Add(Customer);

                    NotificationsToCustomer.Add(new tbl_NotificationsToCustomer()
                    {
                        Customer_FK = Customer.CustomerID,
                        SendToAll = false,
                        Notifications_FK = Notifications.Id
                    });


                }
            }
            _context.AddRange(NotificationsToCustomer);
            _context.SaveChanges();



            ViewBag.SuccessMessage = "با موفقیت ارسال شد";
            ViewBag.Return = true;
            return View(SMS);
        }
        public IActionResult SendSMSToAllCustomer(string Name, List<string> CustomValues, string Code, string Mobile, string Birth, string DayAndMonth, string State, string City, string FromDate, string ToDate, string InactiveFromDate, string InactiveToDate, string CustomerGroup, int MinCountBuy)
        {
            var AdminId = GetAdminId();
            var Customers = _context.tbl_Customer.Include(i => i.address).Include(d => d.tbl_Buy).Include(l => l.tbl_FieldToCustomer).ThenInclude(t => t.tbl_CustomField).Where(w => w.IsActive == true && w.Admin_FK == AdminId && w.GiftCart == false && w.Accepted == true).ToList();
            ViewBag.SMSItems = _service.GetSMSItemsString();
            var CustomFields = _service.GetCustomFields().ToList();

            if (CustomValues != null && CustomValues.Count() > 0)
            {
                var NewCustomer = new List<tbl_FieldToCustomer>();
                var OneTime = false;
                for (var i = 0; i < CustomValues.Count(); i++)
                {
                    if (!String.IsNullOrEmpty(CustomValues[i]))
                    {

                        if (!OneTime)
                        {
                            NewCustomer = _context.tbl_FieldToCustomer.Include(i => i.tbl_Customer).Include(l => l.tbl_CustomField).Where(w => w.tbl_CustomField.IsActive == true && w.CustomFieldFK == CustomFields[i].Id && w.FieldValue == CustomValues[i]).ToList();
                            OneTime = true;

                        }
                        else
                        {
                            foreach (var Customer in NewCustomer.ToList())
                            {
                                var CheckExist = _context.tbl_FieldToCustomer.SingleOrDefault(f => f.CustomFieldFK == CustomFields[i].Id && f.CustomerFK == Customer.CustomerFK && f.FieldValue == CustomValues[i]);
                                if (CheckExist == null)
                                {
                                    NewCustomer.Remove(Customer);
                                }
                            }
                        }
                    }
                }


                if (OneTime)
                {
                    Customers = NewCustomer.Select(s => s.tbl_Customer).ToList();
                    Customers = Customers.Where(w => w.Accepted == true && w.IsActive == true).ToList();
                }



            }



            if (!String.IsNullOrEmpty(Code))
            {
                Customers = Customers.Where(w => w.Code == Code).ToList();
            }
            if (!String.IsNullOrEmpty(Mobile))
            {
                Customers = Customers.Where(w => w.Mobile == Mobile).ToList();
            }
            if (!String.IsNullOrEmpty(Name))
            {
                Customers = Customers = Customers.Where(w => w.Name.Contains(Name) || w.Family.Contains(Name) || (w.Name + " " + w.Family).Contains(Name)).ToList();
            }
            if (!String.IsNullOrEmpty(State))
            {
                Customers = Customers.Where(w => w.addressFk != null && w.address.State != null && w.address.State.Contains(State)).ToList();
            }
            if (!String.IsNullOrEmpty(City))
            {
                Customers = Customers.Where(w => w.addressFk != null && w.address.City != null && w.address.City.Contains(City)).ToList();
            }
            if (CheckItems.PersianDateIsValid(Birth))
            {
                var BirthSplit = Birth.Split("/");

                if (DayAndMonth == "on")
                {
                    Customers = Customers.Where(w => w.Birth != "" && w.Birth != null).ToList();
                    foreach (var Item in Customers.ToList())
                    {
                        if (Item.Birth.Split("/")[1] + Item.Birth.Split("/")[2] != BirthSplit[1] + BirthSplit[2])
                        {
                            Customers.Remove(Item);
                        }

                    }
                }
                else
                {
                    Customers = Customers.Where(w => w.Birth == Birth).ToList();

                }

            }
            if (CustomerGroup != "همه")
            {
                if (CustomerGroup == "مشتریان بدون گروه")
                {
                    Customers = Customers.Where(w => w.CustomerGroup_FK == null).ToList();
                }
                else
                {
                    var CheckCustomerGroup = _service.FindCustomerGroupByName(CustomerGroup);
                    if (CheckCustomerGroup != null)
                    {
                        Customers = Customers.Where(w => w.CustomerGroup_FK == CheckCustomerGroup.Id).ToList();
                    }

                }
            }
            var pe = new PersianCalendar();

            if (CheckItems.PersianDateIsValid(FromDate) && CheckItems.PersianDateIsValid(ToDate))
            {
                var SplitFrom = FromDate.Split("/");
                var SplitTo = ToDate.Split("/");
                foreach (var Item in Customers.ToList())
                {

                    DateTime MinDate = new DateTime(Convert.ToInt32(SplitFrom[0]), Convert.ToInt32(SplitFrom[1]), Convert.ToInt32(SplitFrom[2]), pe);
                    DateTime MaxDate = new DateTime(Convert.ToInt32(SplitTo[0]), Convert.ToInt32(SplitTo[1]), Convert.ToInt32(SplitTo[2]), pe);

                    if ((DateTime.Parse(DateTime.Parse(Item.Date).ToString("MM/dd/yyyy")) < MinDate) || (DateTime.Parse(DateTime.Parse(Item.Date).ToString("MM/dd/yyyy")) > MaxDate))
                    {
                        Customers.Remove(Item);
                    }
                }
            }
            if (MinCountBuy > 0)
            {
                Customers = Customers.Where(w => w.tbl_Buy.Where(h => h.IsActive == true).ToList().Count() >= MinCountBuy).ToList();
            }
            if (CheckItems.PersianDateIsValid(InactiveFromDate) && CheckItems.PersianDateIsValid(InactiveToDate))
            {
                var FromDateSplit = InactiveFromDate.Split("/");
                var ToDateSplit = InactiveToDate.Split("/");

                DateTime FromDateTime = new DateTime(Convert.ToInt32(FromDateSplit[0]), Convert.ToInt32(FromDateSplit[1]), Convert.ToInt32(FromDateSplit[2]), pe);
                DateTime ToDateTime = new DateTime(Convert.ToInt32(ToDateSplit[0]), Convert.ToInt32(ToDateSplit[1]), Convert.ToInt32(ToDateSplit[2]), pe);
                var RemoveCustomers = Customers.Where(w => w.tbl_Buy.Where(h => h.IsActive == true && Convert.ToDateTime(h.Date) >= FromDateTime && Convert.ToDateTime(h.Date) <= ToDateTime).Any()).ToList();
                foreach (var Item in RemoveCustomers)
                {
                    Customers.Remove(Item);
                }
            }
            var model = new SendSMSToAllCustomerViewModel()
            {
                CustomersCount = Customers.Count()
            };
            return View(model);

        }
        [HttpPost]
        public IActionResult SendSMSToAllCustomer(SendSMSToAllCustomerViewModel SMS, string Name, List<string> CustomValues, string Code, string Mobile, string Birth, string DayAndMonth, string State, string City, string FromDate, string ToDate, string InactiveFromDate, string InactiveToDate, string CustomerGroup, int MinCountBuy)
        {

            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == GetAdminId());
            var Customers = _context.tbl_Customer.Include(i => i.address).Include(d => d.tbl_Buy).Include(l => l.tbl_FieldToCustomer).ThenInclude(t => t.tbl_CustomField).Where(w => w.IsActive == true && w.Admin_FK == admin.AdminID && w.GiftCart == false && w.Accepted == true).ToList();
            ViewBag.SMSItems = _service.GetSMSItemsString();
            var CustomFields = _service.GetCustomFields().ToList();

            if (CustomValues != null && CustomValues.Count() > 0)
            {
                var NewCustomer = new List<tbl_FieldToCustomer>();
                var OneTime = false;
                for (var i = 0; i < CustomValues.Count(); i++)
                {
                    if (!String.IsNullOrEmpty(CustomValues[i]))
                    {

                        if (!OneTime)
                        {
                            NewCustomer = _context.tbl_FieldToCustomer.Include(i => i.tbl_Customer).Include(l => l.tbl_CustomField).Where(w => w.tbl_CustomField.IsActive == true && w.CustomFieldFK == CustomFields[i].Id && w.FieldValue == CustomValues[i]).ToList();
                            OneTime = true;

                        }
                        else
                        {
                            foreach (var Customer in NewCustomer.ToList())
                            {
                                var CheckExist = _context.tbl_FieldToCustomer.SingleOrDefault(f => f.CustomFieldFK == CustomFields[i].Id && f.CustomerFK == Customer.CustomerFK && f.FieldValue == CustomValues[i]);
                                if (CheckExist == null)
                                {
                                    NewCustomer.Remove(Customer);
                                }
                            }
                        }
                    }
                }


                if (OneTime)
                {
                    Customers = NewCustomer.Select(s => s.tbl_Customer).ToList();
                    Customers = Customers.Where(w => w.Accepted == true && w.IsActive == true).ToList();
                }



            }



            if (!String.IsNullOrEmpty(Code))
            {
                Customers = Customers.Where(w => w.Code == Code).ToList();
            }
            if (!String.IsNullOrEmpty(Mobile))
            {
                Customers = Customers.Where(w => w.Mobile == Mobile).ToList();
            }
            if (!String.IsNullOrEmpty(Name))
            {
                Customers = Customers = Customers.Where(w => w.Name.Contains(Name) || w.Family.Contains(Name) || (w.Name + " " + w.Family).Contains(Name)).ToList();
            }
            if (!String.IsNullOrEmpty(State))
            {
                Customers = Customers.Where(w => w.addressFk != null && w.address.State != null && w.address.State.Contains(State)).ToList();
            }
            if (!String.IsNullOrEmpty(City))
            {
                Customers = Customers.Where(w => w.addressFk != null && w.address.City != null && w.address.City.Contains(City)).ToList();
            }
            if (CheckItems.PersianDateIsValid(Birth))
            {
                var BirthSplit = Birth.Split("/");

                if (DayAndMonth == "on")
                {
                    Customers = Customers.Where(w => w.Birth != "" && w.Birth != null).ToList();
                    foreach (var Item in Customers.ToList())
                    {
                        if (Item.Birth.Split("/")[1] + Item.Birth.Split("/")[2] != BirthSplit[1] + BirthSplit[2])
                        {
                            Customers.Remove(Item);
                        }

                    }
                }
                else
                {
                    Customers = Customers.Where(w => w.Birth == Birth).ToList();

                }

            }
            if (CustomerGroup != "همه")
            {
                if (CustomerGroup == "مشتریان بدون گروه")
                {
                    Customers = Customers.Where(w => w.CustomerGroup_FK == null).ToList();
                }
                else
                {
                    var CheckCustomerGroup = _service.FindCustomerGroupByName(CustomerGroup);
                    if (CheckCustomerGroup != null)
                    {
                        Customers = Customers.Where(w => w.CustomerGroup_FK == CheckCustomerGroup.Id).ToList();
                    }

                }
            }
            var pe = new PersianCalendar();

            if (CheckItems.PersianDateIsValid(FromDate) && CheckItems.PersianDateIsValid(ToDate))
            {
                var SplitFrom = FromDate.Split("/");
                var SplitTo = ToDate.Split("/");
                foreach (var Item in Customers.ToList())
                {

                    DateTime MinDate = new DateTime(Convert.ToInt32(SplitFrom[0]), Convert.ToInt32(SplitFrom[1]), Convert.ToInt32(SplitFrom[2]), pe);
                    DateTime MaxDate = new DateTime(Convert.ToInt32(SplitTo[0]), Convert.ToInt32(SplitTo[1]), Convert.ToInt32(SplitTo[2]), pe);

                    if ((DateTime.Parse(DateTime.Parse(Item.Date).ToString("MM/dd/yyyy")) < MinDate) || (DateTime.Parse(DateTime.Parse(Item.Date).ToString("MM/dd/yyyy")) > MaxDate))
                    {
                        Customers.Remove(Item);
                    }
                }
            }
            if (MinCountBuy > 0)
            {
                Customers = Customers.Where(w => w.tbl_Buy.Where(h => h.IsActive == true).ToList().Count() >= MinCountBuy).ToList();
            }
            if (CheckItems.PersianDateIsValid(InactiveFromDate) && CheckItems.PersianDateIsValid(InactiveToDate))
            {
                var FromDateSplit = InactiveFromDate.Split("/");
                var ToDateSplit = InactiveToDate.Split("/");

                DateTime FromDateTime = new DateTime(Convert.ToInt32(FromDateSplit[0]), Convert.ToInt32(FromDateSplit[1]), Convert.ToInt32(FromDateSplit[2]), pe);
                DateTime ToDateTime = new DateTime(Convert.ToInt32(ToDateSplit[0]), Convert.ToInt32(ToDateSplit[1]), Convert.ToInt32(ToDateSplit[2]), pe);
                var RemoveCustomers = Customers.Where(w => w.tbl_Buy.Where(h => h.IsActive == true && Convert.ToDateTime(h.Date) >= FromDateTime && Convert.ToDateTime(h.Date) <= ToDateTime).Any()).ToList();
                foreach (var Item in RemoveCustomers)
                {
                    Customers.Remove(Item);
                }
            }
            SMS.CustomersCount = Customers.Count();
            if (!ModelState.IsValid)
            {
                return View(SMS);
            }
            
            
            var SMSTextCount = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(SMS.SMSText.Length) / 50));
            if (!_service.CheckSMSCount(Customers.Count() * SMSTextCount, admin))
            {
                ViewBag.errorMessage = "تعداد پیامک ها کافی نیست";
                return View(SMS);
            }
            
            var SentCustomers = new List<tbl_SentSMSToCustomer>();

            var SentSMS = new tbl_SentSMS()
            {
                IsGroup = false,
                DateSend = DateTime.Now,
                SMSText = SMS.SMSText,
                AdminId = admin.AdminID,
                IsAutomatic = false
            };
            _context.Add(SentSMS);
            _context.SaveChanges();
            string SMSText = "";
            var SMSPanel = new NikSMS(admin);
            var SMSList = new List<string>();
            foreach (var Item in Customers)
            {
               
                    

                    SentCustomers.Add(new tbl_SentSMSToCustomer()
                    {
                        Customer_FK = Item.CustomerID,
                        SentSMS_FK = SentSMS.Id
                    });
                    SMSText = SMS.SMSText;
                    SMSText = SMSText.Replace("[(Name)]", Item.Name)
                        .Replace("[(Family)]", Item.Family)
                        .Replace("[(Code)]", Item.Code)
                        .Replace("[(Credit)]", Item.Price.ToString("n0"))
                        .Trim();
                    SMSText = _service.ReplaceCustomFieldsSMSText(SMSText, Item.CustomerID);
                    SMSList.Add(SMSText);
                    
                        
                    


                
            }
            SMSPanel.SendGroup(Customers.Select(s=> s.Mobile).ToList(), SMSList);
            _context.AddRange(SentCustomers);
            _context.SaveChanges();



            _service.CalculateSMS(Customers.Count() * SMSTextCount, admin);
            ViewBag.SuccessMessage = "با موفقیت ارسال شد";
            ViewBag.Return = true;
            SMS.CustomersCount = Customers.Count();
            return View(SMS);

        }
        [CheckAccess(AccessTo = "ToSMS")]

        public IActionResult SendSMSToCustomer(List<int> Users, string SendNotification)
        {
            if (!string.IsNullOrEmpty(SendNotification))
            {
                return RedirectToAction("SendNotificationToCustomer", new { Users = Users });
            }
            ViewBag.SMSItems = _service.GetSMSItemsString();
            var CustomersList = new List<tbl_Customer>();
            foreach (var Item in Users)
            {
                var CheckExist = _context.tbl_Customer.SingleOrDefault(s => s.CustomerID == Item && s.Admin_FK == GetAdminId() && s.IsActive == true && s.Accepted == true);
                if (CheckExist != null)
                {
                    CustomersList.Add(CheckExist);
                }
            }
            var model = new SendSMSCustomerViewModel()
            {
                Customers = CustomersList
            };
            return View(model);
        }
       
        [HttpPost]
        [CheckAccess(AccessTo = "ToSMS")]

        public IActionResult SendSMSToCustomer(SendSMSCustomerViewModel SMS, List<int> Users)
        {
           
            SMS.Customers = new List<tbl_Customer>();
            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == GetAdminId());
            ViewBag.SMSItems = _service.GetSMSItemsString();
            foreach (var Item in Users)
            {
                var CheckExist = _context.tbl_Customer.SingleOrDefault(s => s.CustomerID == Item && s.IsActive == true && s.Accepted == true && s.Admin_FK == admin.AdminID);
                if (CheckExist != null)
                {
                    SMS.Customers.Add(CheckExist);
                }
            }
            if (!ModelState.IsValid)
            {
                return View(SMS);
            }
            
            var SMSTextCount = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(SMS.SMSText.Length) / 50));
            if (!_service.CheckSMSCount(SMS.SelectedCustomers.Count() * SMSTextCount, admin))
            {
                ViewBag.errorMessage = "تعداد پیامک ها کافی نیست";
                return View(SMS);
            }
            var CustomersList = new List<tbl_Customer>();
            var SentCustomers = new List<tbl_SentSMSToCustomer>();

            var SentSMS = new tbl_SentSMS()
            {
                IsGroup = false,
                DateSend = DateTime.Now,
                SMSText = SMS.SMSText,
                AdminId = admin.AdminID,
                IsAutomatic = false
            };
            _context.Add(SentSMS);
            _context.SaveChanges();
            string SMSText = "";
            var SMSPanel = new NikSMS(admin);
            var SMSList = new List<string>();
            var MobileList = new List<string>();
            foreach (var Item in SMS.SelectedCustomers)
            {
                var Customer = _context.tbl_Customer.SingleOrDefault(s => s.CustomerID == Item && s.IsActive == true && s.Accepted == true && s.Admin_FK == admin.AdminID);
                if (Customer != null)
                {
                    CustomersList.Add(Customer);

                    SentCustomers.Add(new tbl_SentSMSToCustomer()
                    {
                        Customer_FK = Item,
                        SentSMS_FK = SentSMS.Id
                    });
                    SMSText = SMS.SMSText;
                    SMSText = SMSText.Replace("[(Name)]", Customer.Name)
                        .Replace("[(Family)]", Customer.Family)
                        .Replace("[(Code)]", Customer.Code)
                        .Replace("[(Credit)]", Customer.Price.ToString("n0"))
                        .Trim();
                    SMSText = _service.ReplaceCustomFieldsSMSText(SMSText, Customer.CustomerID);
                    SMSList.Add(SMSText);
                    MobileList.Add(Customer.Mobile);




                }
            }
            SMSPanel.SendGroup(MobileList, SMSList);
            _context.AddRange(SentCustomers);
            _context.SaveChanges();



            _service.CalculateSMS(CustomersList.Count() * SMSTextCount, admin);
            ViewBag.SuccessMessage = "با موفقیت ارسال شد";
            ViewBag.Return = true;
            return View(SMS);
        }
        [CheckAccess(AccessTo = "ToSMS")]

        public IActionResult ShowSMSCustomerSent(int Page = 1)
        {
            
            if (Page == 0)
            {
                return RedirectToAction("ShowSMSCustomerSent", "Home");
            }
            ViewBag.PageNow = Page;
            ViewBag.PageCount = 0;
            var SMS = _context.tbl_SentSMS.OrderByDescending(o => o.Id).Include(i => i.tbl_SentSMSToCustomer).ThenInclude(t => t.tbl_Customer).Where(w => w.AdminId == GetAdminId() && w.IsGroup == false && w.IsAutomatic == false).ToList();
            var x = 20;
            if (SMS.Count() > 0)
            {
                double PageCount = Convert.ToDouble(SMS.Count()) / x;
                if (PageCount > (SMS.Count() / x) && PageCount > 1)
                {
                    PageCount += 1;
                }
                ViewBag.PageCount = Convert.ToInt32(Math.Floor(PageCount));

            }
            var skip = (Page - 1) * x;
            var model = SMS.Skip(skip).Take(x).ToList();
            return View(model);
        }

        public IActionResult CustomField()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("NotAccess");
            }
            var model = new CustomFieldViewModel()
            {
                CustomFieldList = _context.tbl_CustomField.Where(w => w.IsActive == true && w.Admin_Fk == GetAdminId()).ToList(),
                FieldName = new List<string>()
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult CustomField(CustomFieldViewModel model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("NotAccess");
            }
            var AdminId = GetAdminId();
            model.CustomFieldList = _context.tbl_CustomField.Where(w => w.IsActive == true && w.Admin_Fk == AdminId).ToList();
            if (model.FieldName.Where(w => w.Length > 20).Any())
            {
                ViewBag.ErrorMessage = "نام فیلد ها نباید بیشتر از 20 کاراکتر باشد";

                return View(model);
            }
            var CustomFieldList = new List<tbl_CustomField>();
            foreach (var Item in model.FieldName)
            {
                CustomFieldList.Add(new tbl_CustomField()
                {
                    Admin_Fk = AdminId,
                    FieldName = Item,
                    IsActive = true
                });
            }
            _context.AddRange(CustomFieldList);
            _context.SaveChanges();

            var NewModel = new CustomFieldViewModel()
            {
                CustomFieldList = _context.tbl_CustomField.Where(w => w.IsActive == true && w.Admin_Fk == AdminId).ToList(),
                FieldName = new List<string>()
            };
            return View(NewModel);
        }
        public IActionResult EditCustomField(int Id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("NotAccess");
            }
            var CustomField = _context.tbl_CustomField.SingleOrDefault(s => s.IsActive == true && s.Id == Id);
            if (CustomField != null)
            {
                return View(CustomField);
            }
            return RedirectToAction("CustomField", "Home");
        }
        [HttpPost]
        public IActionResult EditCustomField(int Id, tbl_CustomField model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("NotAccess");
            }
            var CustomField = _context.tbl_CustomField.SingleOrDefault(s => s.IsActive == true && s.Id == Id);
            if (CustomField != null)
            {
                CustomField.FieldName = model.FieldName;
                _context.SaveChanges();
            }
            return RedirectToAction("CustomField", "Home");
        }
        public IActionResult DeleteField(int Id)
        {

            if (!IsAdmin())
            {
                return RedirectToAction("NotAccess");
            }
            var Field = _context.tbl_CustomField.SingleOrDefault(s => s.Id == Id && s.Admin_Fk == GetAdminId() && s.IsActive == true);
            if (Field == null)
            {
                return Redirect("/Home/CustomField");
            }
            Field.IsActive = false;
            _context.SaveChanges();
            return Redirect("/Home/CustomField");
        }
        [CheckAccess(AccessTo = "ToCustomer")]

        public IActionResult Requests(int Page = 1)
        {
            if (Page == 0)
            {
                return RedirectToAction("Requests", "Home");
            }
            var AdminId = GetAdminId();
            ViewBag.PageNow = Page;
            ViewBag.PageCount = 0;
            var x = 20;
            List<tbl_Customer> Customers = _context.tbl_RequestBuy.Include(i=> i.tbl_Customer).Where(w => w.Admin_FK == AdminId && w.IsActive == true).OrderByDescending(o=> o.ID).Select(s=> s.tbl_Customer).ToList();
            Customers.AddRange(_context.tbl_Customer.Where(w => w.Admin_FK == AdminId && w.IsActive == true && w.GiftCart == false && w.Accepted == false).OrderByDescending(o => o.CustomerID).ToList());
            if (Customers.Count() > 0)
            {
                double PageCount = Convert.ToDouble(Customers.Count()) / x;
                if (PageCount > Customers.Count() / x && PageCount > 1)
                {
                    PageCount += 1;
                }
                ViewBag.PageCount = Convert.ToInt32(Math.Floor(PageCount));

            }
            var skip = (Page - 1) * x;


            return View(Customers.Skip(skip).Take(x).ToList());
        }
        public IActionResult Invoice(int Id)
        {
            var buy = _context.tbl_Buy.Include(i => i.tbl_Customer).SingleOrDefault(s => s.CashID == Id && s.Admin_FK == GetAdminId());
            if (buy == null)
            {
                ViewBag.ErrorMessage = "خرید پیدا نشد";
                return View("Err");
            }
            var model = new InvoiceViewModel()
            {
                CustomerGroup = _context.tbl_CustomerGroup.SingleOrDefault(s => s.Id == buy.CustomerID_FK),
                tbl_Buy = buy,
                tbl_ProductToBuy = _context.tbl_ProductToBuy.Where(w => w.CashId == buy.CashID).ToList()
            };
            return View(model);
        }
        public async Task<bool> SeeNotification()
        {
            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == GetAdminId());
            var Notifications = _context.tbl_NotificationsToCustomer.OrderByDescending(o => o.Id).Include(i => i.tbl_Notifications).Where(w => (w.SendToAdmin_FK == admin.AdminID || w.SendToAll == true) && w.tbl_Notifications.IsBigAdminSend == true && w.tbl_Notifications.IsActive == true).ToList();

            if (Notifications.FirstOrDefault() != null)
            {
                admin.LastNotification = Notifications.FirstOrDefault().Id;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;

        }
        public IActionResult ShowFullNotification(int Id)
        {
            var Notif = _context.tbl_NotificationsToCustomer.Include(i => i.tbl_Notifications).SingleOrDefault(s => s.Id == Id && (s.SendToAdmin_FK == GetAdminId() || s.SendToAll == true));
            if (Notif == null)
            {
                ViewBag.ErrorMessage = "اعلان پیدا نشد";
                return View("Err");
            }
            return View(Notif.tbl_Notifications);

        }
        [CheckAccess(AccessTo = "ToSMS")]

        public IActionResult ShowNotificationSentToGroup(int Page = 1)
        {
            
            if (Page == 0)
            {
                return RedirectToAction("ShowNotificationsent", "Home");
            }
            ViewBag.PageNow = Page;
            ViewBag.PageCount = 0;
            var x = 20;

            var Notifications = _context.tbl_Notifications.OrderByDescending(o => o.Id).Include(i => i.tbl_NotificationsToCustomer).ThenInclude(t => t.tbl_CustomerGroup).Where(w => w.Admin_FK == GetAdminId() && (w.IsGroup == true || w.SendToAll == true) && w.IsBigAdminSend == false && w.IsActive == true).ToList();
            if (Notifications.Count() > 0)
            {
                double PageCount = Convert.ToDouble(Notifications.Count()) / x;
                if (PageCount > (Notifications.Count() / x) && PageCount > 1)
                {
                    PageCount += 1;
                }
                ViewBag.PageCount = Convert.ToInt32(Math.Floor(PageCount));

            }
            var skip = (Page - 1) * x;

            var model = Notifications.Skip(skip).Take(x).ToList();
            return View(model);
        }
        [CheckAccess(AccessTo = "ToSMS")]

        public IActionResult ShowNotificationSentToCustomer(int Page = 1)
        {
            
            if (Page == 0)
            {
                return RedirectToAction("ShowSMSCustomerSent", "Home");
            }
            ViewBag.PageNow = Page;
            ViewBag.PageCount = 0;
            var Notif = _context.tbl_Notifications.OrderByDescending(o => o.Id).Include(i => i.tbl_NotificationsToCustomer).ThenInclude(t => t.tbl_Customer).Where(w => w.Admin_FK == GetAdminId() && w.IsGroup == false && w.IsBigAdminSend == false && w.IsActive == true).ToList();
            var x = 20;
            if (Notif.Count() > 0)
            {
                double PageCount = Convert.ToDouble(Notif.Count()) / x;
                if (PageCount > (Notif.Count() / x) && PageCount > 1)
                {
                    PageCount += 1;
                }
                ViewBag.PageCount = Convert.ToInt32(Math.Floor(PageCount));

            }
            var skip = (Page - 1) * x;
            var model = Notif.Skip(skip).Take(x).ToList();
            return View(model);
        }
        [SkipCheckCookie]
        public bool DeleteNotificationAjax(int Id)
        {
            if (!CheckAccess("ToSMS"))
            {
                return false;
            }
            var notif = _context.tbl_Notifications.SingleOrDefault(s => s.Admin_FK == GetAdminId() && s.IsActive == true && s.Id == Id);
            if (notif == null)
            {
                return false;
            }
            notif.IsActive = false;
            _context.SaveChanges();
            return true;
        }
       
        public IActionResult PaymentRecord()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("NotAccess");
            }
            var Pay = _context.tbl_AccountRenewal.Include(i=> i.tbl_AdminDiscountCode).Where(w => w.Admin_FK == GetAdminId()).ToList();
            return View(Pay);
        }
        [AllowAnonymous]
        public string CheckDiscountCode(string DiscountCode)
        {
            var CheckDiscountCode = _context.tbl_AdminDiscountCode.SingleOrDefault(s => s.DiscountCode == DiscountCode);
            if (CheckDiscountCode==null)
            {
                return "0";
            }
            
            if (CheckDiscountCode.Expire)
            {
                return "1";
            }
            if (!String.IsNullOrEmpty(CheckDiscountCode.ExpirationDate) && DateTime.Now > Convert.ToDateTime(CheckDiscountCode.ExpirationDate))
            {
                CheckDiscountCode.Expire = true;
                _context.SaveChanges();
                return "1";
            }
            if (CheckDiscountCode.Usable==0)
            {
                return "2";
            }
            return CheckDiscountCode.DiscountPercent.ToString() + "%";
        }
        [CheckAccess(AccessTo = "ToCustomer")]

        public IActionResult CustomerStorageSetting()
        {
            
            var adminID = GetAdminId();
            var model = new CustomerStorageSettingViewModel()
            {
                CustomerStorageSettings = _context.tbl_CustomerStorageSetting.Include(i => i.tbl_CustomField).Where(w => w.AdminFK == adminID).ToList(),
                CustomFields = _context.tbl_CustomField.Where(w => w.Admin_Fk == adminID && w.IsActive == true).ToList(),
                CustomerGroups = _context.tbl_CustomerGroup.Where(w => w.IsActive == true && w.AdminId_FK == adminID).ToList(),
                tbl_InvitationSetting = _context.tbl_InvitationSetting.SingleOrDefault(s => s.Admin_FK == adminID)
            };
            if (model.tbl_InvitationSetting==null)
            {
                model.tbl_InvitationSetting = new tbl_InvitationSetting();
            }
            return View(model);
        }
        [HttpPost]
        [CheckAccess(AccessTo = "ToCustomer")]

        public IActionResult CustomerStorageSetting(string Mobile, CustomerStorageSettingViewModel Setting)
        {
           
            var AdminID = GetAdminId();

            Setting.CustomerStorageSettings = _context.tbl_CustomerStorageSetting.Include(i => i.tbl_CustomField).Where(w => w.AdminFK == AdminID).ToList();
            Setting.CustomFields = _context.tbl_CustomField.Where(w => w.Admin_Fk == AdminID && w.IsActive == true).ToList();
            Setting.CustomerGroups = _context.tbl_CustomerGroup.Where(w => w.IsActive == true && w.AdminId_FK == AdminID).ToList();
              

            
            if (Mobile == null)
            {
                ViewBag.errorMessage = "افزودن شماره موبایل اجباری است";
                return View(Setting);
            }
            
            if (!ModelState.IsValid)
            {
                return View(Setting);
            }
            var CustomerGroupFk = (Setting.tbl_InvitationSetting.CustomerGroup_Fk==null)?0: Setting.tbl_InvitationSetting.CustomerGroup_Fk;
            if (CustomerGroupFk != 0&& CustomerGroupFk != null&& _context.tbl_CustomerGroup.SingleOrDefault(s=> s.AdminId_FK== AdminID && s.IsActive==true&&s.Id== CustomerGroupFk)==null)
            {
                Setting.tbl_InvitationSetting.CustomerGroup_Fk = 0;
                ModelState.AddModelError("tbl_InvitationSetting.CustomerGroup_Fk", "گروه پیدا نشد");
                return View(Setting);
            }
            var InvitationSetting = _context.tbl_InvitationSetting.SingleOrDefault(s => s.Admin_FK == AdminID);
            if (InvitationSetting==null)
            {
                var NewInvitationSetting = new tbl_InvitationSetting()
                {
                    NoValidation=Setting.tbl_InvitationSetting.NoValidation,
                    SMSText= Setting.tbl_InvitationSetting.SMSText,
                    Admin_FK= AdminID,
                    CustomerGroup_Fk=(CustomerGroupFk == 0)?null: CustomerGroupFk
                };
                _context.Add(NewInvitationSetting);
            }
            else
            {
                InvitationSetting.NoValidation = Setting.tbl_InvitationSetting.NoValidation;
                InvitationSetting.SMSText = Setting.tbl_InvitationSetting.SMSText;
                InvitationSetting.CustomerGroup_Fk = (CustomerGroupFk == 0) ? null : CustomerGroupFk;
            }
            _context.SaveChanges();

            var ExistInDB = _context.tbl_CustomerStorageSetting.Where(w => w.AdminFK == AdminID).ToList();
            _context.RemoveRange(ExistInDB);
            _context.SaveChanges();
            var FormKeys = Request.Form.Keys;
            var CustomerStorageSettings = new List<tbl_CustomerStorageSetting>();
            foreach (var FormItem in FormKeys)
            {
                switch (FormItem)
                {
                    case "Name":
                        CustomerStorageSettings.Add(
                        new tbl_CustomerStorageSetting(){ 
                            AdminFK= AdminID,
                            NameKey=FormItem});
                        break;
                    case "Family":
                        CustomerStorageSettings.Add(
                        new tbl_CustomerStorageSetting()
                        {
                            AdminFK = AdminID,
                            NameKey = FormItem
                        });
                        break;
                    case "Mobile":
                        CustomerStorageSettings.Add(
                        new tbl_CustomerStorageSetting()
                        {
                            AdminFK = AdminID,
                            NameKey = FormItem
                        });
                        break;
                    case "BirthDay":
                        CustomerStorageSettings.Add(
                        new tbl_CustomerStorageSetting()
                        {
                            AdminFK = AdminID,
                            NameKey = FormItem
                        });
                        break;
                    case "__RequestVerificationToken":
                        break;
                    default:
                        int CustomFieldID;
                        var Try = int.TryParse(FormItem, out CustomFieldID);
                        if (!Try)
                        {
                            break;
                        }
                        var CustomField = _context.tbl_CustomField.SingleOrDefault(s => s.Id == CustomFieldID && s.IsActive==true);
                        if (CustomField!=null)
                        {
                         CustomerStorageSettings.Add(
                            new tbl_CustomerStorageSetting()
                            {
                                AdminFK = AdminID,
                                CustomFieldFK=CustomField.Id
                            });
                        }
                        break;
                }
                
            }
            _context.AddRange(CustomerStorageSettings);
            _context.SaveChanges();
            ViewBag.SuccessMessage = "با موفقیت ویرایش شد";
            
            return View(new CustomerStorageSettingViewModel()
            {
                CustomerStorageSettings = _context.tbl_CustomerStorageSetting.Include(i => i.tbl_CustomField).Where(w => w.AdminFK == AdminID).ToList(),
                CustomFields = _context.tbl_CustomField.Where(w => w.Admin_Fk == AdminID && w.IsActive == true).ToList(),
                CustomerGroups= _context.tbl_CustomerGroup.Where(w => w.IsActive == true && w.AdminId_FK == AdminID).ToList()
            });
        }
       [Route("Home/PaymentInvoice/{ID}")]
        public IActionResult PaymentInvoice(int ID)
        {
            var Invoice = _context.tbl_AccountRenewal.Include(i=> i.tbl_AdminDiscountCode).SingleOrDefault(s => s.Id == ID && s.Admin_FK == GetAdminId());
            if (Invoice==null)
            {
                return NotFound("خرید پیدا نشد");
            }
            return View(Invoice);
        }
        [CheckAccess(AccessTo = "ToBuy")]

        public IActionResult OnlineOrders(string search,string CustomerName,string CustomerCode,string FromDate,string ToDate, int Status,Int64 MinCash=0,Int64 MaxCash=0, int Page = 1)
        {
            
            var Orders = _context.tbl_CustomerBuyOnline.OrderByDescending(o=> o.ID).Include(i=> i.tbl_Customer).Include(l=> l.tbl_Product).Where(w=> w.Admin_FK==GetAdminId()).ToList();
            
            if (!String.IsNullOrEmpty(search))
            {
                if (Status != 10)
                {
                    Orders = Orders.Where(w => w.StatusCode == Status).ToList();
                }
                if (!String.IsNullOrEmpty(CustomerName))
                {
                    Orders = Orders.Where(w => w.tbl_Customer.Name.Contains(CustomerName)||w.tbl_Customer.Family.Contains(CustomerName)||(w.tbl_Customer.Name+" "+w.tbl_Customer.Family).Contains(CustomerName)).ToList();
                }
                if (!String.IsNullOrEmpty(CustomerCode))
                {
                    Orders = Orders.Where(w => w.tbl_Customer.Code==CustomerCode).ToList();
                }
                if (MinCash>0)
                {
                    Orders = Orders.Where(w => w.ProductPrice >= MinCash).ToList();
                }
                if (MaxCash > 0)
                {
                    Orders = Orders.Where(w => w.ProductPrice <= MaxCash).ToList();
                }
                if (!String.IsNullOrEmpty(FromDate)&& !String.IsNullOrEmpty(ToDate) && CheckItems.CheckPersianDate(FromDate) && CheckItems.CheckPersianDate(ToDate))
                {
                    
                        var SplitFrom = FromDate.Split("/");
                        var SplitTo = ToDate.Split("/");

                        if (SplitFrom.Length == 3 && SplitTo.Length == 3)
                        {
                        var pe = new PersianCalendar();
                            foreach (var Item in Orders.ToList())
                            {

                                DateTime MinDate = new DateTime(Convert.ToInt32(SplitFrom[0]), Convert.ToInt32(SplitFrom[1]), Convert.ToInt32(SplitFrom[2]), pe);
                                DateTime MaxDate = new DateTime(Convert.ToInt32(SplitTo[0]), Convert.ToInt32(SplitTo[1]), Convert.ToInt32(SplitTo[2]), pe);

                                if ((DateTime.Parse(DateTime.Parse(Item.Time).ToString("MM/dd/yyyy")) < MinDate) || (DateTime.Parse(DateTime.Parse(Item.Time).ToString("MM/dd/yyyy")) > MaxDate))
                                {
                                   Orders.Remove(Item);
                                }
                            }


                        }

                    
                }
            }
            if (Page == 0)
            {
                Page = 1;
            }
            ViewBag.PageNow = Page;
            ViewBag.PageCount = 0;
            var x = 20;
            var skip = (Page - 1) * x;
            if (Orders.Count() > 0)
            {
                double PageCount = Convert.ToDouble(Orders.Count()) / x;
                if (PageCount > Orders.Count() / x && PageCount > 1)
                {
                    PageCount += 1;
                }
                ViewBag.PageCount = Convert.ToInt32(Math.Floor(PageCount));
                
            }
            ViewBag.CustomerName = CustomerName;
            ViewBag.CustomerCode = CustomerCode;
            ViewBag.FromDate = FromDate;
            ViewBag.ToDate = ToDate;
            ViewBag.Status = Status;
            ViewBag.MinCash = MinCash;
            ViewBag.MaxCash = MaxCash;
            return View(Orders.Skip(skip).Take(x).ToList());
        }
        public void ChangeOrderStatus(List<int> Id,List<int> Status)
        {
            var AdminID = GetAdminId();
            if (CheckAccess("ToBuy"))
            {
                var BuyStatus = new List<int>() { 2, 6, 7, 8 };
                var ReserveStatus = new List<int>() { 5, 9 };
                for (int i = 0; i < Id.Count(); i++)
                {

                    var BuyOnline = _context.tbl_CustomerBuyOnline.Include(n => n.tbl_Product).ThenInclude(h => h.tbl_ProductGroup).Include(i => i.tbl_Customer).ThenInclude(t => t.tbl_CustomerGroup).SingleOrDefault(s => s.ID == Id[i]&&s.Admin_FK==AdminID);
                    if (BuyOnline == null)
                    {
                        continue;
                    }
                    if (BuyOnline.StatusCode != 0 && BuyOnline.StatusCode != 1)
                    {
                        continue;
                    }
                    if (Status[i] == 0 || Status[i] == 1)
                    {
                        continue;
                    }
                    int? CashierId = null;
                    if (!IsAdmin())
                    {
                        CashierId = Convert.ToInt32(User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
                    }
                    if (BuyOnline.Buy)
                    {
                        if (BuyStatus.SingleOrDefault(s => s == Status[i]) == null)
                        {
                            continue;
                        }
                        if (Status[i] == 2)
                        {
                            BuyOnline.StatusCode = Status[i];
                            BuyOnline.Cashier_FK = CashierId;
                            _context.SaveChanges();
                            BuyOnline.tbl_Customer.Price += BuyOnline.ProductPrice;
                            _context.SaveChanges();
                        }
                        else if (Status[i] == 7 || Status[i] == 8)
                        {

                            BuyOnline.StatusCode = Status[i];
                            BuyOnline.Cashier_FK = CashierId;
                            _context.SaveChanges();
                            string CustomerGroupName = null;
                            if (BuyOnline.tbl_Customer.CustomerGroup_FK != null)
                            {
                                CustomerGroupName = BuyOnline.tbl_Customer.tbl_CustomerGroup.Name;
                            }
                            var buy = new tbl_Buy()
                            {
                                CashierEdit = null,
                                CustomerID_FK = Convert.ToInt32(BuyOnline.Customer_FK),
                                Date = DateTime.Now.ToString("MM/dd/yyyy"),
                                UseCredit = true,
                                Cash = BuyOnline.ProductPrice,
                                ReceivedCash = 0,
                                time = DateTime.Now.TimeOfDay.ToString(),
                                CustomerGroupId = BuyOnline.tbl_Customer.CustomerGroup_FK,
                                CashierId = CashierId,
                                Admin_FK = AdminID,
                                IsActive = true,
                                SubPrice = 0,
                                CustomerGroupName = CustomerGroupName,
                                DisableDiscount = false,
                                SaveProductOffToCard = false,
                                BuybyCustomer = true



                            };
                            _context.Add(buy);
                            _context.SaveChanges();

                            _context.Add(new tbl_ProductToBuy()
                            {
                                ProductId = Convert.ToInt32(BuyOnline.Product_FK),
                                CashId = buy.CashID,
                                Count = 1,
                                IsActive = true,
                                PrcentOff = 0,
                                ProductName = BuyOnline.tbl_Product.Name,
                                ProductPrice = Convert.ToInt32(BuyOnline.ProductPrice),
                                ProductGroupName = BuyOnline.tbl_Product.tbl_ProductGroup?.Name


                            });
                            _context.SaveChanges();
                            _service.SendAutoSMS("BuyOnline", BuyOnline.tbl_Customer.Mobile, BuyOnline.tbl_Customer, buy);
                        }
                        else
                        {
                            BuyOnline.StatusCode = Status[i];
                            BuyOnline.Cashier_FK = CashierId;
                            _context.SaveChanges();
                        }
                    }
                    else
                    {
                        if (ReserveStatus.SingleOrDefault(s => s == Status[i]) == null)
                        {
                            continue;
                        }
                        BuyOnline.StatusCode = Status[i];
                        BuyOnline.Cashier_FK = CashierId;
                        _context.SaveChanges();

                    }

                }
            }
            
        }
        public IActionResult NikSMSPanel()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("NotAccess");
            }
            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == GetAdminId());
            var model = new NikSMSViewModel()
            {
                SMSPassword=admin.SMSPassword,
                SMSSenderNumber= admin.SMSSenderNumber,
                SMSUsername= admin.SMSUsername
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult NikSMSPanel(NikSMSViewModel model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("NotAccess");
            }
            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == GetAdminId());

            admin.SMSPassword = model.SMSPassword;
            admin.SMSSenderNumber = model.SMSSenderNumber;
            admin.SMSUsername = model.SMSUsername;
            _context.SaveChanges();
            ViewBag.SuccessMessage = "تغییرات با موفقیت اعمال شد";
            return View(model);
        }
        [CheckAccess(AccessTo = "ToSMS")]
        public IActionResult AddSMSReminder()
        {
            var SMSReminders = _context.tbl_SMSReminder.OrderByDescending(o=> o.ID).Where(w => w.Admin_FK == GetAdminId() && w.IsActive == true).ToList();
            var model = new SMSReminderViewModel()
            {
                tbl_SMSReminder= SMSReminders
            };
            return View(model);
        }
        [CheckAccess(AccessTo = "ToSMS")]
        [HttpPost]
        public IActionResult AddSMSReminder(SMSReminderViewModel model)
        {
            var AdminID = GetAdminId();
            var SMSReminders = _context.tbl_SMSReminder.OrderByDescending(o => o.ID).Where(w => w.Admin_FK == AdminID && w.IsActive == true).ToList();
            model.tbl_SMSReminder = SMSReminders;
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int Days = 0;
            Days += model.Day;
            Days += model.Month * 30;
            Days += model.year * 365;
            if (Days==0)
            {
                ViewBag.ErrorMessage = "تاریخ یادآوری نمی تواند 0 باشد";
                return View(model);
            }
            var SMSReminder = new tbl_SMSReminder()
            {
                Admin_FK = AdminID,
                IsActive = true,
                Text = model.Text,
                Title = model.Title,
                Days=Days,
                Times=model.Times
            };
            _context.Add(SMSReminder);
            _context.SaveChanges();
            SMSReminders.Add(SMSReminder);
            var NewModel = new SMSReminderViewModel()
            {
                tbl_SMSReminder = SMSReminders.OrderByDescending(o => o.ID).ToList()
            };
            ModelState.Clear();
            ViewBag.SuccessMessage = "پیامک یادآوری با موفقیت افزوده شد";
            return View(NewModel);
        }
        [CheckAccess(AccessTo = "ToSMS")]
        [Route("Home/EditSMSReminder/{Id}")]
        public IActionResult EditSMSReminder(int Id)
        {
            var SMSReminder = _context.tbl_SMSReminder.SingleOrDefault(s=> s.ID==Id&&s.IsActive==true&&s.Admin_FK==GetAdminId());
            if (SMSReminder==null)
            {
                ViewBag.ErrorMessage = "پیامک یادآدوری پیدا نشد ممکن است حذف شده باشد";
                return View("Err");
            }
            int year = 0;
            int month = 0;
            if (SMSReminder.Days >= 365)
            {
                year = SMSReminder.Days / 365;
                SMSReminder.Days = SMSReminder.Days % 365;
                
                
            }
            if (SMSReminder.Days >= 30)
            {
                month = SMSReminder.Days / 30;
                SMSReminder.Days = SMSReminder.Days % 30;

            }
            int days = SMSReminder.Days;
            var model = new SMSReminderViewModel() 
            { 
                Title= SMSReminder.Title,
                Text= SMSReminder.Text,
                Day=days,
                Month=month,
                year=year,
                Times=SMSReminder.Times
                
            };
            return View("AddSMSReminder", model);
        }
        [CheckAccess(AccessTo = "ToSMS")]
        [Route("Home/EditSMSReminder/{Id}")]
        [HttpPost]
        public IActionResult EditSMSReminder(int Id, SMSReminderViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("AddSMSReminder", model);
            }
            var SMSReminder = _context.tbl_SMSReminder.SingleOrDefault(s => s.ID == Id && s.IsActive == true && s.Admin_FK == GetAdminId());
            if (SMSReminder == null)
            {
                ViewBag.ErrorMessage = "پیامک یادآدوری پیدا نشد ممکن است حذف شده باشد";
                return View("Err");
            }
            int Days = 0;
            Days += model.Day;
            Days += model.Month * 30;
            Days += model.year * 365;
            if (Days == 0)
            {
                ViewBag.ErrorMessage = "تاریخ یادآوری نمی تواند 0 باشد";
                return View(model);
            }
            SMSReminder.Title = model.Title;
            SMSReminder.Text = model.Text;
            SMSReminder.Times = model.Times;
            SMSReminder.Days = Days;
            _context.SaveChanges();
            ViewBag.SuccessMessage = "تغییرات با موفقیت اعمال شد";
            ViewBag.Return = true;
            return View("AddSMSReminder", model);
        }
        [SkipCheckCookie]
        public bool DeleteSMSReminderAjax(int Id)
        {
            if (!CheckAccess("ToSMS"))
            {
                return false;
            }
            var SMSReminder = _context.tbl_SMSReminder.SingleOrDefault(s => s.ID == Id && s.IsActive == true && s.Admin_FK == GetAdminId());
            if (SMSReminder==null)
            {
                return false;
            }
            SMSReminder.IsActive=false;
            _context.SaveChanges();
            var SendSMSReminder = _context.tbl_SendSMSReminder.Where(w => w.IsActive == true && w.SMSReminder_FK == Id).ToList();
            foreach (var Item in SendSMSReminder)
            {
                Item.IsActive = false;
            }
            _context.SaveChanges();
            return true;
        }
        public IActionResult AddBuy(int ID)
        {
            var request = _context.tbl_RequestBuy.FirstOrDefault(f => f.IsActive == true && f.Customer_FK == ID);
            if (request!=null)
            {
                request.IsActive = false;
                _context.SaveChanges();
            }
            return RedirectToAction("BuyCustomer", new { Id = ID });
        }
        [SkipCheckCookie]
        public bool DeleteRequestAjax(int Id)
        {
            var request = _context.tbl_RequestBuy.FirstOrDefault(f => f.IsActive == true && f.Customer_FK == Id);
            if (request!=null)
            {
                request.IsActive = false;
                _context.SaveChanges();
                return true;
            }
            return false;
        }
        [CheckAccess(AccessTo = "ToSMS")]
        public IActionResult AddAutoSMS()
        {
            var AutoSMSList = _context.tbl_AutoSMS.Where(w => w.IsActive == true && w.Admin_Fk == GetAdminId()).ToList();
            var ViewModel = new AutoSMSViewModel()
            {
                tbl_AutoSMS = new tbl_AutoSMS(),
                AutoSMSList = AutoSMSList
            };
            return View(ViewModel);
        }
        [CheckAccess(AccessTo = "ToSMS")]
        [HttpPost]
        public IActionResult AddAutoSMS(AutoSMSViewModel AutoSMS)
        {
            var AdminID = GetAdminId();
            var AutoSMSList = _context.tbl_AutoSMS.Where(w => w.IsActive == true && w.Admin_Fk == AdminID).ToList();
            AutoSMS.AutoSMSList = AutoSMSList;
            if (!ModelState.IsValid)
            {
                return View(AutoSMS);
            }
            var InsertDB = AutoSMS.tbl_AutoSMS;
            InsertDB.IsActive = true;
            InsertDB.Admin_Fk = AdminID;
            _context.Add(InsertDB);
            _context.SaveChanges();
            ViewBag.SuccessMessage = "پیامک خودکار با موفقیت ثبت شد";
            AutoSMSList.Insert(0, InsertDB);
            ModelState.Clear();
            var model = new AutoSMSViewModel()
            {
                AutoSMSList = AutoSMSList,
                tbl_AutoSMS = new tbl_AutoSMS()
            };
            return View(model);
        }
        [CheckAccess(AccessTo = "ToSMS")]
        public IActionResult EditAutoSMS(int Id)
        {
            var AutoSMS = _context.tbl_AutoSMS.SingleOrDefault(s => s.IsActive == true && s.Admin_Fk == GetAdminId() && s.ID == Id);
            if (AutoSMS==null)
            {
                ViewBag.ErrorMessage = "پیامک خودکار پیدا نشد ممکن است حذف شده باشد";
                return View("Err");
            }
            var ViewModel = new AutoSMSViewModel()
            {
                tbl_AutoSMS = AutoSMS
            };
            return View("AddAutoSMS", ViewModel);
        }
        [CheckAccess(AccessTo = "ToSMS")]
        [HttpPost]
        public IActionResult EditAutoSMS(int Id, AutoSMSViewModel AutoSMSVM)
        {
            var AdminID = GetAdminId();
            var AutoSMS = _context.tbl_AutoSMS.SingleOrDefault(s => s.IsActive == true && s.Admin_Fk == AdminID && s.ID == Id);
            if (AutoSMS == null)
            {
                ViewBag.ErrorMessage = "پیامک خودکار پیدا نشد ممکن است حذف شده باشد";
                return View("Err");
            }
            if (!ModelState.IsValid)
            {
                return View("AddAutoSMS", AutoSMSVM);
            }
            var Update = AutoSMSVM.tbl_AutoSMS;
            AutoSMS.Title = Update.Title;
            AutoSMS.AddCustomerTxt = Update.AddCustomerTxt;
            AutoSMS.BirthDayTxt = Update.BirthDayTxt;
            AutoSMS.BuyCardTxt = Update.BuyCardTxt;
            AutoSMS.BuyCashTxt = Update.BuyCashTxt;
            _context.SaveChanges();
            ViewBag.CustomRout = "/Home/AddAutoSMS";
            ViewBag.Return = true;
            ViewBag.SuccessMessage = "تغییرات با موفقیت اعمال شد";
            return View("AddAutoSMS", AutoSMSVM);
        }
        [SkipCheckCookie]
        public bool DeleteAutoSMSAjax(int Id)
        {
            if (!CheckAccess("ToSMS"))
            {
                return false;
            }
            var AdminID = GetAdminId();
            var AutoSMS = _context.tbl_AutoSMS.SingleOrDefault(s => s.ID == Id && s.IsActive == true && s.Admin_Fk == AdminID);
            if (AutoSMS == null)
            {
                return false;
            }
            
            AutoSMS.IsActive = false;
            _context.SaveChanges();
            var CustomerGroup = _context.tbl_CustomerGroup.Where(w => w.AdminId_FK == AdminID && w.AutoSMS_FK == Id).ToList();
            foreach (var Item in CustomerGroup)
            {
                Item.AutoSMS_FK = null;
            }
            _context.SaveChanges();
            return true;
        }
        [SkipCheckCookie]
        public IActionResult CheckBirthDay(string Birth)
        {
            if (!CheckItems.CheckPersianDate(Birth))
                return Json(data: "فرمت تاریخ ورودی صحیح نیست");

            return Json(data: true);
        }
        [SkipCheckCookie]
        public IActionResult CheckPersianDate(string Date)
        {
            if (!CheckItems.CheckPersianDate(Date))
                return Json(data: "فرمت تاریخ ورودی صحیح نیست");

            return Json(data: true);
        }
        [SkipCheckCookie]
        public IActionResult CheckExpiryDate(string ExpiryDate)
        {
            if (!CheckItems.CheckPersianDate(ExpiryDate))
                return Json(data: "فرمت تاریخ ورودی صحیح نیست");

            return Json(data: true);
        }

        public IActionResult ContactSupport()
        {
            return View(new ContactSupportViewModel()
            {
                ContactMethodList=_service.GetContactMethods().ToList()
            });
        }
        [HttpPost]
        public IActionResult ContactSupport(ContactSupportViewModel Model)
        {
            Model.ContactMethodList = _service.GetContactMethods().ToList();
            if (!ModelState.IsValid)
            {
                return View(Model);
            }
            var res = _service.AddTicket(Model);
            if (!res)
            {
                ViewBag.errorMessage = "مشکلی پیش آمده لطفا بعدا دوباره امتحان کنید";
                return View(Model);
            }
            ViewBag.SuccessMessage = "با موفقیت ثبت شد";
            ViewBag.Return = true;
            ViewBag.CustomRout = "/Home/Dashboard";
            var SMSPanel = new NikSMS(new tbl_admin());
            SMSPanel.SendGroup(new List<string>() { "09013880983" }, new List<string>() { "تیکت جدید دارید"});
            return View(Model);
        }
        [Route("pass")]
        [AllowAnonymous]
        public string pass()
        {
           return SecurityHelper.EncodePasswordMd5("13667191");

        }
    }

    
}
