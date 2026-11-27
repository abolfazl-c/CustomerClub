using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using myclub.Data;
using myclub.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using myclub.SMS;
using System.Globalization;
using myClub.Models;
using System.Text.RegularExpressions;
using myclub.Dependencies;
using myclub.Recaptcha;
using Microsoft.AspNetCore.Authorization;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;
using Newtonsoft.Json.Linq;
using Microsoft.AspNetCore.Http;
using System.IO;
using Microsoft.VisualStudio.Web.CodeGeneration.Contracts.Messaging;
using myclub.Helpers;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace myclub.Controllers
{
    public class AccountController : Controller
    {
        private MyClubContext _context;
        private AuthenticationDependencies _AuthRepository;
        private GoogleRecaptcha _Recaptcha;
        private HttpClient http;
        public AccountController(MyClubContext context, AuthenticationDependencies AuthRepository, GoogleRecaptcha Recaptcha)
        {
            _context = context;
            _AuthRepository = AuthRepository;
            _Recaptcha = Recaptcha;
            http = new HttpClient();

        }
        private bool CheckUrl(string url)
        {
            if (url == null || url == "")
            {
                return false;
            }
            string pattern = @"(http|ftp|https):\/\/([\w\-_]+(?:(?:\.[\w\-_]+)+))([\w\-\.,@?^=%&amp;:/~\+#]*[\w\-\@?^=%&amp;/~\+#])?";
            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            return reg.IsMatch(url);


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

        [Route("/")]
        public IActionResult Index(string ReturnUrl)
        {
            
            if (ReturnUrl != null)
            {
                
                if (ReturnUrl.IndexOf("/Customer/") == 0)
                {
                    return RedirectToAction("CustomerLogin", "Account");
                }
            }
            if (User.Identity.IsAuthenticated)
            {
                if (User.FindFirstValue("Expiration")=="True")
                {
                    return RedirectToAction("AccountRenewal");
                }
                if (User.FindFirstValue("UserType") == "admin" || User.FindFirstValue("UserType") == "cashier")
                {
                    return RedirectToAction("Dashboard", "Home");
                }
                else if (User.FindFirstValue("UserType") == "customer")
                {
                    return RedirectToAction("CustomerDashboard", "Customer");
                }
                else
                {
                    return RedirectToAction("Index", "Admin");
                }

            }
            return View();
        }
        [HttpPost]
        [Route("/")]
        public IActionResult Index(LoginViewModel login)
        {
            if (!ModelState.IsValid)
            {
                return View(login);
            }
            if (!Captcha.Captcha.ValidateCaptchaCode(login.CaptchaCode, HttpContext))
            {
                ModelState.AddModelError("CaptchaCode", "مقدار کپچا صحیح نیست");
                return View(login);
            }
            var admin = _context.tbl_admin.Include(i=> i.tbl_SMSSetting).SingleOrDefault(s => s.UserName == login.UserName && s.Password == SecurityHelper.EncodePasswordMd5(login.Password));
            if (admin == null)
            {
                var CheckAdminOldPass = _context.tbl_admin.Include(i => i.tbl_SMSSetting).SingleOrDefault(s => s.UserName == login.UserName && s.Password == login.Password);
                if (CheckAdminOldPass == null)
                {
                    ModelState.AddModelError("UserName", "کاربری با این مشخصات پیدا نشد");
                    return View(login);
                }

                var Checksms = _context.tbl_AdminCode.SingleOrDefault(s => s.AdminID == CheckAdminOldPass.AdminID);
                
                string RandomCode = CreateCode();
                if (Checksms != null)
                {
                    DateTime DateNow = DateTime.Now;
                    DateTime LastDate = Checksms.SendLastCode;
                    TimeSpan ts = DateNow - LastDate;
                    if (ts.TotalMinutes >= 2)
                    {
                        Checksms.Code = RandomCode;
                        Checksms.SendLastCode = DateNow;
                        _context.SaveChanges();

                    }
                    else
                    {
                        ModelState.AddModelError("UserName", "دو دقیقه دیگر  دوباره امتحان کنید");
                        return View(login);
                    }
                }
                else
                {
                    _context.Add(new tbl_AdminCode()
                    {
                        Code = RandomCode,
                        AdminID = CheckAdminOldPass.AdminID,
                        SendLastCode = DateTime.Now
                    });
                    _context.SaveChanges();
                    
                }
                RandomCode = "کد ورود شما به سیستم باشگاه مشتریان نرم افزاران : " + RandomCode;
                if (!string.IsNullOrEmpty(CheckAdminOldPass.PhoneNumber))
                {
                    SendActiveCode.SendSMS(RandomCode, CheckAdminOldPass.PhoneNumber);
                }
                return RedirectToAction("ChangePass", "Account", new { Id = CheckAdminOldPass.AdminID});

            }
            bool Expiration = false;
            var pe = new PersianCalendar();
            if (admin.Date != "" && admin.Date != null)
            {
                
                var SplitDate = admin.Date.Split("/");
                DateTime ExpiryDate = new DateTime(Convert.ToInt32(SplitDate[0]), Convert.ToInt32(SplitDate[1]), Convert.ToInt32(SplitDate[2]), pe);
                if (DateTime.Compare(ExpiryDate, DateTime.Now) < 0)
                {
                    Expiration = true;
                }
            }
            if (!admin.IsActive)
            {
                ModelState.AddModelError("UserName", "حساب کاربری غبر فعال شده است");
                return View(login);
            }

            _AuthRepository.SendBirhSMS(admin.AdminID);
            var claims = new List<Claim>
            {

                new Claim(ClaimTypes.Name, admin.UserName),
                new Claim("ID", admin.AdminID.ToString()),
                new Claim("UserType", "admin"),
                new Claim("AccessToAdmin","true"),
                new Claim("Expiration",Expiration.ToString()),
                new Claim("sec", SecurityHelper.GenCookie(HttpContext))


            };
            if (admin.Demo)
            {
                claims.Add(new Claim("Demo", "True"));
            }
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            var properties = new AuthenticationProperties
            {
                IsPersistent = true
            };

            HttpContext.SignInAsync(principal, properties);
            if (Expiration)
            {
                return RedirectToAction("AccountRenewal");
            }
            return RedirectToAction("Dashboard", "Home");



        }
        [Route("/CashierLogin")]
        public IActionResult CashierLogin()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Dashboard", "Home");
            }
            return View();
        }
        [HttpPost]
        [Route("/CashierLogin")]
        public IActionResult CashierLogin(CashierLoginViewModel login)
        {
            if (!ModelState.IsValid)
            {
                return View(login);
            }
            if (!Captcha.Captcha.ValidateCaptchaCode(login.CaptchaCode, HttpContext))
            {
                ModelState.AddModelError("CaptchaCode", "مقدار کپچا صحیح نیست");
                return View(login);
            }
            var Cashier = _context.tbl_Cashier
                .Include(i => i.tbl_admin)
                .SingleOrDefault(s => s.IsActive == true
                && s.UserName == login.UserName
                && s.tbl_admin.UserName == login.AdminUsername
                && s.Pass == login.Password);
            if (Cashier == null)
            {
                ModelState.AddModelError("UserName", "کاربری با این مشخصات پیدا نشد");
                return View(login);

            }
            var pe = new PersianCalendar();

            if (Cashier.tbl_admin.Date != "" && Cashier.tbl_admin.Date != null)
            {
                
                var SplitDate = Cashier.tbl_admin.Date.Split("/");
                DateTime ExpiryDate = new DateTime(Convert.ToInt32(SplitDate[0]), Convert.ToInt32(SplitDate[1]), Convert.ToInt32(SplitDate[2]), pe);
                if (DateTime.Compare(ExpiryDate, DateTime.Now) < 0)
                {
                    
                    ModelState.AddModelError("UserName", "تاریخ حساب به پایان رسیده است");
                    return View(login);
                }
            }
            if (!Cashier.tbl_admin.IsActive)
            {
                ModelState.AddModelError("UserName", "حساب کاربری غبر فعال شده است");
                return View(login);
            }
            var admin= _context.tbl_admin.Include(i => i.tbl_SMSSetting).SingleOrDefault(s => s.UserName == login.AdminUsername);
            
            var claims = new List<Claim>
                {

                new Claim(ClaimTypes.Name, Cashier.UserName),
                new Claim("ID", Cashier.CashierID.ToString()),
                new Claim("UserType", "cashier"),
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
        public string CreateCode()
        {
            var random = "";
            Random generator = new Random();

            for (var i = 0; i <= 6; i++)
            {
                random += generator.Next(10).ToString();
            }
            return random;
        }
        [Route("/CustomerLogin")]
        public IActionResult CustomerLogin()
        {
            if (User.Identity.IsAuthenticated)
            {
                if (User.FindFirstValue("UserType") == "customer")
                {
                    return RedirectToAction("CustomerDashboard", "Customer");
                }
            }
            return View();
        }
        [Route("/CustomerLogin")]
        [HttpPost]
        public IActionResult CustomerLogin(CustomerLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var customer = _context.tbl_Customer.FirstOrDefault(f => f.Mobile == model.Mobile && f.IsActive == true);
            if (customer == null)
            {
                ModelState.AddModelError("Mobile", "شماره موبایل پیدا نشد");
                return View(model);
            }
            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == customer.Admin_FK);
            bool SingleCustomer = false;
            if (_context.tbl_Customer.Where(w => w.Mobile == model.Mobile && w.IsActive == true).ToList().Count()==1)
            {
                SingleCustomer = true;
               
            }

            var Checksms = _context.tbl_SendSmsCode.SingleOrDefault(s => s.CustomerID == customer.CustomerID);
            var SMSPanel = new NikSMS(admin);
            var Numbers = new List<string>();
            Numbers.Add(model.Mobile);
            string RandomCode = CreateCode();
            if (Checksms != null)
            {
                DateTime DateNow = DateTime.Now;
                DateTime LastDate = Checksms.SendLastCode;
                TimeSpan ts = DateNow - LastDate;
                if (ts.TotalMinutes >= 2)
                {
                    Checksms.Code = RandomCode;
                    Checksms.SendLastCode = DateNow;
                    _context.SaveChanges();
                  
                }
                else
                {
                    ModelState.AddModelError("Mobile", "چند دقیقه دیگر  دوباره امتحان کنید");
                    return View(model);
                }
            }
            else
            {
                _context.tbl_SendSmsCode.Add(new tbl_SendSmsCode()
                {
                    Code = RandomCode,
                    CustomerID = customer.CustomerID,
                    SendLastCode = DateTime.Now
                });
                _context.SaveChanges();
               
            }
            RandomCode = "کد ورود شما به سیستم باشگاه مشتریان نرم افزاران : " + RandomCode;
            SMSPanel.SendGroup(Numbers, new List<string>() { RandomCode });
            if (SingleCustomer)
            {
                _AuthRepository.CalculateSMS(1, admin);
            }
            return RedirectToAction("CustomerCode");
        }
        [Route("/CustomerCode")]
        public IActionResult CustomerCode()
        {
            return View();
        }
        [HttpPost]
        [Route("/CustomerCode")]
        public async Task<IActionResult> CustomerCode(CustomerCodeViewModel model)
        {
            if (!Captcha.Captcha.ValidateCaptchaCode(model.CaptchaCode, HttpContext))
            {
                ModelState.AddModelError("CaptchaCode","مقدار کپچا صحیح نیست");
                return View(model);
            }
            var ChecKCode = _context.tbl_SendSmsCode.Include(i => i.tbl_Customer).SingleOrDefault(s => s.Code == model.Code && s.tbl_Customer.IsActive == true);
            if (ChecKCode == null)
            {
                ModelState.AddModelError("Code", "کد اشتباه است");
                return View(model);
            }
            ChecKCode.Code = "";
            _context.SaveChanges();
            bool DuplicateCustomer = false;
            var CheckDuplicate = _context.tbl_Customer.Where(w => w.Mobile == ChecKCode.tbl_Customer.Mobile && w.IsActive == true).ToList();
            if (CheckDuplicate.Count() > 1)
            {
                DuplicateCustomer = true;
            }
            var claims = new List<Claim>
                {

                new Claim(ClaimTypes.Name, ChecKCode.tbl_Customer.Name+" "+ChecKCode.tbl_Customer.Family),
                new Claim("ID", ChecKCode.tbl_Customer.CustomerID.ToString()),
                new Claim("UserType", "customer"),
                new Claim("AdminId", ChecKCode.tbl_Customer.Admin_FK.ToString()),
                new Claim("AccessToAdmin","false"),
                new Claim("sec", SecurityHelper.GenCookie(HttpContext))
                };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            var properties = new AuthenticationProperties
            {
                IsPersistent = true
            };

            HttpContext.SignInAsync(principal, properties);
            if (DuplicateCustomer)
            {
                return RedirectToAction("SelectShop", "Customer");
            }
            return RedirectToAction("CustomerDashboard", "Customer");


        }
        public IActionResult AccessDenied()
        {
            return Redirect("/");
        }
        [Route("LogOut")]
        public IActionResult LogOut()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/");
        }
        [Route("CustomerLogOut")]
        public IActionResult CustomerLogOut()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Redirect("/CustomerLogin");
        }
        [Route("/formvorudmodirbesite")]
        public IActionResult AdminLogin()
        {

            return View();
        }
        [HttpPost]
        [Route("/formvorudmodirbesite")]
        public IActionResult AdminLogin(BigAdminLoginViewModel login)
        {
            if (!Captcha.Captcha.ValidateCaptchaCode(login.CaptchaCode,HttpContext))
            {
                ModelState.AddModelError("CaptchaCode","مقدار کپچا صحیح نیست");
                return View();
            }
            var pass=SecurityHelper.EncodePasswordMd5(login.Password);
            var admin = _context.tbl_BigAdmin.FirstOrDefault(f => f.UserName == login.UserName && f.Password == pass);
            if (admin!=null)
            {

                var claims = new List<Claim>
                {
                 new Claim(ClaimTypes.Name, "محمدی صومعه"),
                 new Claim("UserType", "B_i_gA_dmi_n"),
                 new Claim("sec", SecurityHelper.GenCookie(HttpContext))
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new ClaimsPrincipal(identity);

                var properties = new AuthenticationProperties
                {
                    IsPersistent = true
                };

                HttpContext.SignInAsync(principal, properties);
                return RedirectToAction("Index", "Admin");
            }
            return RedirectToAction("index");
        }
        
        [Route("/r/{ShopUserName?}")]
        public IActionResult Invitation(string ShopUserName)
        {
            var admin = _context.tbl_admin.SingleOrDefault(s => s.UserName == ShopUserName);
            if (admin == null)
            {
                ViewBag.ErrorMessage = "فروشگاه موجود نیست";
                return View("OutError");
            }
            InvitationViewModel model = new InvitationViewModel()
            {
               
                tbl_CustomField = _context.tbl_CustomField.Where(w => w.IsActive == true && w.Admin_Fk == admin.AdminID).ToList(),
                CustomValues = new List<string>()
            };
            ViewBag.ShopName = admin.ShopName;
            return View(model);
        }
        [HttpPost]
        [Route("/r/{ShopUserName?}")]
        public IActionResult Invitation(string ShopUserName, InvitationViewModel customer)
        {
            var admin = _context.tbl_admin.SingleOrDefault(s => s.UserName == ShopUserName);
            if (admin == null)
            {
                ViewBag.ErrorMessage = "فروشگاه موجود نیست";
                return View("OutError");
            }
            ViewBag.ShopName = admin.ShopName;
            customer.tbl_CustomField = _context.tbl_CustomField.Where(w => w.IsActive == true && w.Admin_Fk == admin.AdminID).ToList();
            if (!ModelState.IsValid)
            {
                ViewBag.ErrorMessage = "تمام فیلد های داراری * را پر کنید";
                return View(customer);
            }
            if (customer.CustomValues != null && customer.CustomValues.Count() > 0)
            {
                if (customer.CustomValues.Where(w => w == null).Any())
                {
                    ViewBag.ErrorMessage = "فیلد های اختصاصی نباید خالی باشند";

                    return View(customer);
                }
            
                if (customer.CustomValues.Where(w => w != null && w.Length > 50).Any())
                {
                    ViewBag.ErrorMessage = "فیلد های اختصاصی نباید بیشتر از 50 کاراکتر باشند";

                    return View(customer);
                }
            }
            if (_context.tbl_Customer.SingleOrDefault(s => s.Mobile == customer.Mobile && s.Admin_FK == admin.AdminID && s.IsActive == true) != null)
            {
                ModelState.AddModelError("Mobile", "تلفن همراه در سیستم موجود است");
                return View(customer);
            }
            if (customer.Birth != null && customer.Birth != "")
            {
                if (!_AuthRepository.CheckPersianDate(customer.Birth))
                {

                    ModelState.AddModelError("Birth", "فرمت تاریخ ورودی صحیح نیست");
                    return View(customer);

                }

            }
            if (customer.SubMobile != null && customer.SubMobile != "")
            {
                if (customer.Mobile == customer.SubMobile)
                {
                    ModelState.AddModelError("SubMobile", "شماره معتبر نیست میتوانید این قسمت را خالی بگذارید");
                    return View(customer);
                }
                if (_context.tbl_Customer.SingleOrDefault(s => s.IsActive == true && s.Admin_FK == admin.AdminID && s.Mobile == customer.SubMobile) == null)
                {
                    ModelState.AddModelError("SubMobile", "شماره معتبر نیست میتوانید این قسمت را خالی بگذارید");
                    return View(customer);

                }
            }


            tbl_Customer InsertCustomer = new tbl_Customer()
            {
                Birth = customer.Birth,
                Date = DateTime.Now.ToString(),
                Email = customer.Email,
                Family = customer.Family,
                info = customer.info,
                IsActive = true,
                Mobile = customer.Mobile,
                Name = customer.Name,
                Price = 0,
                Tell = customer.Tell,
                time = DateTime.Now.TimeOfDay.ToString(),
                SubMobile = customer.SubMobile,
                Admin_FK=admin.AdminID
            };
            _context.tbl_Customer.Add(InsertCustomer);
            _context.SaveChanges();

            _context.tbl_Address.Add(new tbl_Address()
            {
                City = customer.City,
                State = customer.State,
                Extra = customer.Extra,
                CustomerID_FK = InsertCustomer.CustomerID
            });
            _context.SaveChanges();

            var FieldToCustomer = new List<tbl_FieldToCustomer>();

            for (var i = 0; i < customer.CustomValues.Count(); i++)
            {
                if (customer.CustomValues[i] != null)
                {
                    FieldToCustomer.Add(new tbl_FieldToCustomer()
                    {
                        FieldValue = customer.CustomValues[i],
                        CustomerFK = InsertCustomer.CustomerID,
                        CustomFieldFK = customer.tbl_CustomField[i].Id
                    });
                }
            }
            _context.AddRange(FieldToCustomer);
            _context.SaveChanges();
            ViewBag.SuccessMessage = "با موفقیت افزوده شدید";
            var model = new InvitationViewModel()
            {
                tbl_CustomField = _context.tbl_CustomField.Where(w => w.IsActive == true && w.Admin_Fk == admin.AdminID).ToList(),
                CustomValues = new List<string>()
            };
            _context.SaveChanges();
            ModelState.Clear();
            return View(model);
        }

        [Authorize(Policy = "AccountRenewal")]
        [Route("/AccountRenewal")]
        public IActionResult AccountRenewal()
        {

            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == Convert.ToInt32(User.FindFirstValue("ID")));
            PersianCalendar pc = new PersianCalendar();
            var SplitDate = admin.Date.Split("/");
            DateTime dt = new DateTime(Convert.ToInt32(SplitDate[0]), Convert.ToInt32(SplitDate[1]), Convert.ToInt32(SplitDate[2]), pc);
            var DateNow = DateTime.Now;
            var day = (dt - DateNow).Days;
            if (day < 0)
            {
                day = 0;
            }
            var model = new AccountParameters()
            {
                SMSInventory = admin.SMSLimit,
                CashierInventory = admin.CashierLimit,
                CustomerInventory = admin.CustomerLimit,
                DayInventory = day,
                tbl_price = _context.tbl_price.SingleOrDefault()
            };
            ViewBag.expired = "false";
            if (day<=3|| admin.Demo)
            {
                ViewBag.expired = "true";
            }
            return View(model);
        }
        [Authorize(Policy = "AccountRenewal")]
        [Route("/AccountRenewal")]
        [HttpPost]
        public async Task<IActionResult> AccountRenewal(AccountParameters Parameters)
        {
            Parameters.tbl_price = _context.tbl_price.SingleOrDefault();
            if (Parameters.SMS == 0 && Parameters.Month == 0 && Parameters.Cashier == 0&& Parameters.Customer==0)
            {
              return RedirectToAction("AccountRenewal");
            }
            var DiscountCode = new tbl_AdminDiscountCode();
            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == Convert.ToInt32(User.FindFirstValue("ID")));
            PersianCalendar pc = new PersianCalendar();
            var SplitDate = admin.Date.Split("/");
            DateTime dt = new DateTime(Convert.ToInt32(SplitDate[0]), Convert.ToInt32(SplitDate[1]), Convert.ToInt32(SplitDate[2]), pc);
            var DateNow = DateTime.Now;
            var day = (dt - DateNow).Days;
            int price = (int)((Parameters.Cashier * Parameters.tbl_price.CashierPrice) + (Parameters.Customer * Parameters.tbl_price.CustomerPrice) + (Parameters.Month * Parameters.tbl_price.MonthPrice) + (Parameters.SMS * Parameters.tbl_price.SMSPrice));

            if (day <= 3 || admin.Demo)
            {
                
                if (Parameters.Month<3)
                {
                    return RedirectToAction("AccountRenewal");
                }
            }
            if (day > 3 && !admin.Demo)
            {
                if (Parameters.Month >=1)
                {
                    return RedirectToAction("AccountRenewal");
                }
            }
            if (Parameters.Month!=0)
            {
                price += Convert.ToInt32(Parameters.tbl_price.PeriodicPayment);
            }
            
            if (Parameters.DiscountCode!=null)
            {
                DiscountCode = _context.tbl_AdminDiscountCode.SingleOrDefault(s => s.DiscountCode == Parameters.DiscountCode);
                if (DiscountCode == null)
                {
                    ViewBag.errorMessage = "کد تخفیف اشتباه است";
                    return View(Parameters);
                }

                if (DiscountCode.Expire)
                {
                    ViewBag.errorMessage = "کد تخفیف منقضی شده است";
                    return View(Parameters);
                }
                if (!String.IsNullOrEmpty(DiscountCode.ExpirationDate) && DateTime.Now > Convert.ToDateTime(DiscountCode.ExpirationDate))
                {
                    DiscountCode.Expire = true;
                    _context.SaveChanges();
                    ViewBag.errorMessage = "کد تخفیف منقضی شده است";
                    return View(Parameters);
                }
                if (DiscountCode.Usable == 0)
                {
                    ViewBag.errorMessage = "کد تخفیف تمام شده است";
                    return View(Parameters);
                }
                var SMSPrice = (int)(Parameters.SMS * Parameters.tbl_price.SMSPrice);
                price -= SMSPrice;
                price = price - ((price * DiscountCode.DiscountPercent) / 100);
                price += SMSPrice;
            }
            price *= 10;
            if (price < 0)
            {
                return RedirectToAction("AccountRenewal");
            }
            var factor = new tbl_AccountRenewal()
            {
                Admin_FK = admin.AdminID,
                Cashier = Parameters.Cashier,
                Customer = Parameters.Customer,
                Month = Parameters.Month,
                SMS = Parameters.SMS,
                IsFinally = false,
                Price = price,
                CreateTime = DateTime.Now.ToString()

            };
            if (DiscountCode.ID != 0)
            {
                factor.DiscountCodeID= DiscountCode.ID;
            }
            _context.Add(factor);
            _context.SaveChanges();
            string merchant = "b011cc80-1c46-11e7-843e-000c295eb8fc";
            string amount = price.ToString();
            string authority;
            string description = $"تعداد مشتری : {Parameters.Customer} تعداد صندوقدار : {Parameters.Cashier} تعداد پیامک : {Parameters.SMS} تعداد ماه : {Parameters.Month}";
            string callbackurl = "https://panel.narmafzaran.com/Payment/" + factor.Id;
            
            RequestParameters parameters = new RequestParameters(merchant, amount, description, callbackurl, "", "");
            var json = JsonConvert.SerializeObject(parameters);

            HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");
            using (var client = new HttpClient())
            {
                HttpResponseMessage response = await client.PostAsync(URLs.requestUrl, content);
                string responseBody = await response.Content.ReadAsStringAsync();

                JObject jo = JObject.Parse(responseBody);
                string errorscode = jo["errors"].ToString();

                JObject jodata = JObject.Parse(responseBody);
                string dataauth = jodata["data"].ToString();
                if (dataauth != "[]")
                {


                    authority = jodata["data"]["authority"].ToString();

                    string gatewayUrl = URLs.gateWayUrl + authority;
                    factor.TrackingCode = authority;
                    _context.SaveChanges();
                    return Redirect(gatewayUrl);

                }
                else
                {
                    ViewBag.ErrorMessage = "درگاه پرداخت دچار مشکل میباشد لطفا بعدا دوباره امتحان فرمایید";
                    return View("Err");
                }
            }
            
        }
        [Authorize(Policy = "AccountRenewal")]
        [Route("/Payment/{id}")]
        public async Task<IActionResult> payment(int id)
        {
            var factor = _context.tbl_AccountRenewal.SingleOrDefault(s => s.Id == id && s.IsFinally == false);
            if (factor == null)
            {
                return RedirectToAction("AccountRenewal");
            }
            VerifyParameters parameters = new VerifyParameters();
            string authority="";

            if (HttpContext.Request.Query["Authority"] != "")
            {
                authority = HttpContext.Request.Query["Authority"];
            }

            parameters.authority = authority;

            parameters.amount = factor.Price.ToString();

            parameters.merchant_id = "b011cc80-1c46-11e7-843e-000c295eb8fc";


            using (HttpClient client = new HttpClient())
            {

                var json = JsonConvert.SerializeObject(parameters);

                HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(URLs.verifyUrl, content);

                string responseBody = await response.Content.ReadAsStringAsync();

                JObject jodata = JObject.Parse(responseBody);

                string data = jodata["data"].ToString();

                JObject jo = JObject.Parse(responseBody);

                string errors = jo["errors"].ToString();

                if (data != "[]")
                {
                    string refid = jodata["data"]["ref_id"].ToString();

                    var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == Convert.ToInt32(User.FindFirstValue("ID")));
                    factor.IsFinally = true;
                    factor.TrackingCode = refid;
                    factor.PayTime = DateTime.Now.ToString();
                    _context.SaveChanges();
                    if (factor.DiscountCodeID != null)
                    {
                        var DiscountCode = _context.tbl_AdminDiscountCode.SingleOrDefault(s => s.ID == factor.DiscountCodeID);
                        DiscountCode.Usable--;
                        _context.SaveChanges();
                    }
                    bool Expiration = false;
                    PersianCalendar pc = new PersianCalendar();
                    var DateSplit = admin.Date.Split("/");
                    DateTime AdminDate = new DateTime(Convert.ToInt32(DateSplit[0]), Convert.ToInt32(DateSplit[1]), Convert.ToInt32(DateSplit[2]), pc);
                    if (factor.Month != 0)
                    {
                        if (AdminDate <= DateTime.Now)
                        {
                            var AddMonth = DateTime.Now.AddMonths(factor.Month);
                            admin.Date = pc.GetYear(AddMonth).ToString("00") + "/" + pc.GetMonth(AddMonth).ToString("00") + "/" + pc.GetDayOfMonth(AddMonth).ToString("00");
                        }
                        else
                        {
                            AdminDate = AdminDate.AddMonths(factor.Month);
                            admin.Date = pc.GetYear(AdminDate).ToString("00") + "/" + pc.GetMonth(AdminDate).ToString("00") + "/" + pc.GetDayOfMonth(AdminDate).ToString("00");
                        }

                        _context.SaveChanges();
                    }
                    DateSplit = admin.Date.Split("/");
                    AdminDate = new DateTime(Convert.ToInt32(DateSplit[0]), Convert.ToInt32(DateSplit[1]), Convert.ToInt32(DateSplit[2]), pc);

                    if (AdminDate <= DateTime.Now)
                    {
                        Expiration = true;
                    }
                    admin.SMSLimit += factor.SMS;
                    admin.CashierLimit += factor.Cashier;
                    admin.CustomerLimit += factor.Customer;
                    admin.Demo = false;
                    _context.SaveChanges();
                    if (admin.PhoneNumber != null)
                    {
                        var SMSPanel = new NikSMS(new tbl_admin());
                        SMSPanel.SendGroup(new List<string>() { admin.PhoneNumber }, new List<string>() { $"با تشکر از خرید شما مجموعه نرم افزاران کد پیگیری : " + refid });

                    }
                    var claims = new List<Claim>
                    {

                        new Claim(ClaimTypes.Name, admin.UserName),
                        new Claim("ID", admin.AdminID.ToString()),
                        new Claim("UserType", "admin"),
                        new Claim("AccessToAdmin","true"),
                        new Claim("Expiration",Expiration.ToString()),
                        new Claim("sec", SecurityHelper.GenCookie(HttpContext))


                     };
                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    var principal = new ClaimsPrincipal(identity);

                    var properties = new AuthenticationProperties
                    {
                        IsPersistent = true
                    };

                    await HttpContext.SignInAsync(principal, properties);
                    return RedirectToAction("Dashboard", "Home");
                }
                else
                {

                    string errorscode = jo["errors"]["code"].ToString();

                    ViewBag.ErrorMessage = $"پرداخت انجام نشد({errorscode})";
                    return View("OutError");

                }
            }


               
               
            

        }
        [Route("N/{ShopUserName}")]
        public IActionResult CustomInvitation(string ShopUserName)
        {
            var admin = _context.tbl_admin.SingleOrDefault(s => s.UserName == ShopUserName);
            if (admin == null)
            {
                ViewBag.ErrorMessage = "فروشگاه موجود نیست";
                return View("OutError");
            }
            var CustomerStorageSetting = _context.tbl_CustomerStorageSetting.Include(i=> i.tbl_CustomField).Where(w => w.AdminFK == admin.AdminID).ToList();
            if (!CustomerStorageSetting.Any())
            {
                ViewBag.ErrorMessage = "این بخش غیر فعال است";
                return View("OutError");
            }
            var CustomValues = new List<string>();
            ViewBag.ShopName = admin.ShopName;
            foreach (var Item in CustomerStorageSetting.Where(w=> w.CustomFieldFK!=null).ToList())
            {
                CustomValues.Add("");
            }
            var model = new CustomInvitationViewModel()
            {

                CustomerStorageSettings= CustomerStorageSetting,
                CustomValues=CustomValues
            };
            return View(model);
        }
        [Route("N/{ShopUserName}")]
        [HttpPost]
        public IActionResult CustomInvitation(string ShopUserName, CustomInvitationViewModel model)
        {
            var admin = _context.tbl_admin.SingleOrDefault(s => s.UserName == ShopUserName);
            
            if (admin == null)
            {
                ViewBag.ErrorMessage = "فروشگاه موجود نیست";
                return View("OutError");
            }
            var CustomerStorageSetting = _context.tbl_CustomerStorageSetting.Include(i => i.tbl_CustomField).Where(w => w.AdminFK == admin.AdminID).ToList();
            if (!CustomerStorageSetting.Any())
            {
                ViewBag.ErrorMessage = "این بخش غیر فعال است";
                return View("OutError");
            }

            ViewBag.ShopName = admin.ShopName;
            model.CustomerStorageSettings = CustomerStorageSetting;

            if (model.CustomValues!=null)
            {
                var CustomFieldERR = model.CustomValues.FirstOrDefault(f => f.Length > 20);
                if (CustomFieldERR != null)
                {
                    var CustomFieldName = model.CustomerStorageSettings.Where(w => w.CustomFieldFK != null).ToList()[model.CustomValues.IndexOf(CustomFieldERR)].tbl_CustomField.FieldName;
                    ViewBag.ErrorMessage = $"فیلد {CustomFieldName} نباید بیشتر از 20 کاراکتر باشد";
                    return View(model);

                }
            }
            if (CustomerStorageSetting.FirstOrDefault(f=> f.NameKey== "BirthDay") !=null&&!CheckPersianDate(model.BirthDay))
            {
                ViewBag.ErrorMessage = "لطفا فرمت صحیح تاریخ را وارد کنید (yyyy/mm/dd)";
                ModelState.AddModelError("BirthDay", "لطفا فرمت صحیح تاریخ را وارد کنید (yyyy/mm/dd)");
                return View(model);
            }
            if (_context.tbl_Customer.FirstOrDefault(s => s.IsActive == true && s.Admin_FK == admin.AdminID && s.Mobile == model.Mobile&&s.Accepted==false)!=null)
            {
                ViewBag.ErrorMessage = "درخواست شما قبلا یک بار ثبت شده است";
                return View(model);
            }
            var InvitationSetting = _context.tbl_InvitationSetting.SingleOrDefault(s => s.Admin_FK == admin.AdminID);
            if (InvitationSetting==null)
            {
                InvitationSetting = new tbl_InvitationSetting();
            }
            var CheckCustomerExist = _context.tbl_Customer.FirstOrDefault(s => s.IsActive == true && s.Admin_FK == admin.AdminID && s.Mobile == model.Mobile&& s.Accepted == true);
            if (CheckCustomerExist != null)
            {
                var Request = new tbl_RequestBuy() { 
                    Admin_FK=admin.AdminID,
                    Customer_FK=CheckCustomerExist.CustomerID,
                    IsActive=true
                };
                _context.Add(Request);
                _context.SaveChanges();
            }
            else
            {

                var Accepted = InvitationSetting.NoValidation;
                if (admin.CustomerLimit <= 0)
                {
                    Accepted = false;
                }
                var Customer = new tbl_Customer()
                {
                    Name = (model.Name == null) ? model.Mobile : model.Name,
                    Family = (model.Family == null) ? model.Mobile : model.Family,
                    Birth = model.BirthDay,
                    Mobile = model.Mobile,
                    IsActive = true,
                    Accepted = Accepted,
                    time = DateTime.Now.TimeOfDay.ToString(),
                    Date = DateTime.Now.ToString(),
                    Admin_FK = admin.AdminID,
                    CustomerGroup_FK = InvitationSetting.CustomerGroup_Fk
                };
                if (InvitationSetting.NoValidation)
                {
                    Customer.Code = model.Mobile;
                }
                _context.Add(Customer);
                _context.SaveChanges();

                _context.tbl_Address.Add(new tbl_Address()
                {

                    CustomerID_FK = Customer.CustomerID
                });
                _context.SaveChanges();

                var SMSText = InvitationSetting.SMSText;
                SMSText = (SMSText == null) ? "" : SMSText;
                SMSText = SMSText.Replace("[(Name)]", model.Name)
                    .Replace("[(Family)]", model.Family)
                    .Replace("[(Mobile)]", model.Mobile)
                    .Replace("[(BirthDay)]", Customer.Birth).Trim();

                var FieldToCustomerList = new List<tbl_FieldToCustomer>();
                var AdminCustomField = CustomerStorageSetting.Where(w => w.CustomFieldFK != null).ToList();
                foreach (var Item in AdminCustomField)
                {
                    var FieldToCustomer = new tbl_FieldToCustomer()
                    {
                        CustomerFK = Customer.CustomerID,
                        CustomFieldFK = (int)Item.CustomFieldFK,
                        FieldValue = model.CustomValues[AdminCustomField.IndexOf(Item)]
                    };
                    FieldToCustomerList.Add(FieldToCustomer);
                    SMSText = SMSText.Replace("[(" + FieldToCustomer.CustomFieldFK + ")]", FieldToCustomer.FieldValue).Trim();
                }


                var SMSTextCount = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(SMSText.Length) / 50));

                if (_AuthRepository.CheckSMSCount(SMSTextCount, admin))
                {
                    var SentSMS = new tbl_SentSMS()
                    {
                        SMSText = SMSText,
                        DateSend = DateTime.Now,
                        AdminId = admin.AdminID,
                        IsAutomatic = true,
                        IsGroup = false
                    };
                    _context.tbl_SentSMS.Add(SentSMS);
                    _context.SaveChanges();
                    var SMSPanel = new NikSMS(admin);
                   
                    SMSPanel.SendGroup(new List<string>() { model.Mobile }, new List<string>() { SMSText });
                    
                    _AuthRepository.CalculateSMS(SMSTextCount, admin);
                }
                _context.AddRange(FieldToCustomerList);
                _context.SaveChanges();
            }

            ModelState.Clear();
            var CustomValues = new List<string>();
            ViewBag.ShopName = admin.ShopName;
            foreach (var Item in CustomerStorageSetting.Where(w => w.CustomFieldFK != null).ToList())
            {
                CustomValues.Add("");
            }
            var model2 = new CustomInvitationViewModel()
            {

                CustomerStorageSettings = _context.tbl_CustomerStorageSetting.Include(i => i.tbl_CustomField).Where(w => w.AdminFK == admin.AdminID).ToList(),
                CustomValues = CustomValues
            };

            ViewBag.SuccessMessage = "با موفقیت ثبت شد";

            return View(model2);
        }
        [Route("/get-captcha-image")]
        public IActionResult GetCaptchaImage()
        {
            int width = 100;
            int height = 36;
            var captchaCode = Captcha.Captcha.GenerateCaptchaCode();
            var result = Captcha.Captcha.GenerateCaptchaImage(width, height, captchaCode);
            HttpContext.Session.SetString("CaptchaCode", result.CaptchaCode);
            Stream s = new MemoryStream(result.CaptchaByteData);
            return new FileStreamResult(s, "image/png");
        }
        [Route("/changepass/{Id}")]
        public IActionResult ChangePass(int Id)
        {
            var CheckCode = _context.tbl_AdminCode.SingleOrDefault(s => s.AdminID == Id);
            if (CheckCode==null|| string.IsNullOrEmpty(CheckCode.Code))
            {
                return NotFound();
            }
            return View();
        }
        [Route("/changepass/{Id}")]
        [HttpPost]
        public IActionResult ChangePass(int Id,ChangePasswithCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            var CheckCodeExist = _context.tbl_AdminCode.SingleOrDefault(s => s.AdminID == Id);
            if (CheckCodeExist == null || string.IsNullOrEmpty(CheckCodeExist.Code))
            {
                return NotFound();
            }
            if (!Captcha.Captcha.ValidateCaptchaCode(model.CaptchaCode, HttpContext))
            {
                ModelState.AddModelError("CaptchaCode", "مقدار کپچا صحیح نیست");
                return View(model);
            }
            var CheckCode = _context.tbl_AdminCode.Include(i=> i.tbl_admin).SingleOrDefault(s => s.Code == model.Code&&s.AdminID==Id);
            if (CheckCode == null)
            {
                ModelState.AddModelError("Code", "کد اشتباه است");
                return View(model);
            }
            DateTime DateNow = DateTime.Now;
            DateTime LastDate = CheckCode.SendLastCode;
            TimeSpan ts = DateNow - LastDate;
            if (ts.TotalMinutes >= 5)
            {
                ModelState.AddModelError("Code", "کد منقضی شده است لطفا دوباره اقدام به ورود کنید");
                return View(model);

            }
            CheckCode.Code = "";
            _context.SaveChanges();
            CheckCode.tbl_admin.Password = SecurityHelper.EncodePasswordMd5(model.Password);
            _context.SaveChanges();
            ViewBag.SuccessMessage = "کلمه عبور تغییر پیدا کرد";
            ViewBag.Return = "True";
            ViewBag.CustomUrl = "/";
            return View();
        }

    }
}
