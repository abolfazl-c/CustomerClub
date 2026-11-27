using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myclub.Data;
using myclub.Dependencies;
using myclub.Helpers;
using myclub.Models;
using myclub.Models.ApiModels;
using myclub.Services;
using myClub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace myclub.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BuyController : ControllerBase
    {
        private MyClubContext _context;
        private ApiDependencies _ApiDependencies;
        private AdminService _service;
        public BuyController(MyClubContext context, ApiDependencies ApiDependencies, AdminService service)
        {
            _context = context;
            _ApiDependencies = ApiDependencies;
            _service = service;
        }
        [HttpGet("GetAllBuy/{Count}/{Page?}",Name = "GetAllBuy")]
        public IActionResult GetAllBuy([FromRoute] int Count, [FromRoute] int Page = 1)
        {
            if (Page == 0)
            {
                Page = 1;
            }
            if (Count == 0)
            {
                return BadRequest();
            }
            var Buys = _context.tbl_Buy.Where(w => w.Admin_FK == _ApiDependencies.GetAdminId()).OrderByDescending(o => o.CashID).ToList();
            var pageCount = 0;
            var x = Count;
            pageCount = paging.GetPageCount(Buys.Count(), Count);
            var skip = (Page - 1) * x;
            Request.HttpContext.Response.Headers.Add("Page-Count", pageCount.ToString());
            Request.HttpContext.Response.Headers.Add("Count", Buys.Count().ToString());
            var ReturnCustomer = new List<CustomerModel>();
            Buys = Buys.Skip(skip).Take(x).ToList();
            var res = Buys.Select(s=> 
            new InvoiceModel()
            {
                ID=s.CashID,
                CustomerGroup = s.CustomerGroupName,
                DisableDiscount = s.DisableDiscount,
                CustomerID = s.CustomerID_FK,
                FactorNumber = s.FactorNumber,
                ReceiveMoney = Convert.ToInt64((s.UseCredit) ? s.ReceivedCash : s.Cash),
                UseCredit = s.UseCredit,
                SaveProductOffToCard = s.SaveProductOffToCard,
                SaveToCard = Convert.ToInt32((s.UseCredit) ? 0 : s.Cash - s.ReceivedCash),
                SubsetAmount = s.SubPrice,
                Active = s.IsActive,
                Products = _context.tbl_ProductToBuy
                .Include(i => i.tbl_Product)
                .Where(w => w.IsActive == true && w.CashId == s.CashID)
                .Select(s => new BuyProductModel()
                {
                    Count = s.Count,
                    ProductID = s.Id
                })
                .ToList()
            }).ToList();
           
            return Ok(res);
        }
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var admin = _ApiDependencies.GetAdmin();
            var buy = _context.tbl_Buy.Include(i => i.tbl_Customer).SingleOrDefault(s => s.CashID == id && s.Admin_FK == admin.AdminID);
            if (buy == null)
            {
                return NotFound("خرید پیدا نشد");
            }
            var res = new InvoiceModel()
            {
                ID=buy.CashID,
                CustomerGroup=buy.CustomerGroupName,
                DisableDiscount=buy.DisableDiscount,
                CustomerID=buy.CustomerID_FK,
                FactorNumber=buy.FactorNumber,
                ReceiveMoney=Convert.ToInt64((buy.UseCredit) ? buy.ReceivedCash : buy.Cash),
                UseCredit=buy.UseCredit,
                SaveProductOffToCard=buy.SaveProductOffToCard,
                SaveToCard=Convert.ToInt32((buy.UseCredit) ? 0 : buy.Cash - buy.ReceivedCash),
                SubsetAmount=buy.SubPrice,
                Active=buy.IsActive,
                Products=_context.tbl_ProductToBuy
                .Include(i=> i.tbl_Product)
                .Where(w=> w.IsActive==true&&w.CashId==id)
                .Select(s=> new BuyProductModel()
                { 
                    Count=s.Count,
                    ProductID=s.Id
                })
                .ToList()
                
            };
            return Ok(res);
        }

        // POST api/<BuyController>
        [HttpPost("{CustomerID}")]
        public IActionResult Post([FromRoute] int CustomerID, BuyCustomerModel Buy)
        {
            var AdminId = _ApiDependencies.GetAdminId();
            if (!ModelState.IsValid)
            {
                return BadRequest(Buy);
            }
            var Customer = _service.FindCustomerById(CustomerID).Include(i=> i.tbl_CustomerGroup).SingleOrDefault();
            if (Customer == null)
            {
                return BadRequest("پیدا نشد");
            }

            if (!String.IsNullOrEmpty(Buy.Buy.FactorNumber) && _service.CheckBuyFactorNumber(Buy.Buy.FactorNumber))
            {
                return BadRequest("شماره فاکتور تکراری است");
            }

            var ReceivedCash = Buy.Buy.PurchaseAmount;
            var cash = Buy.Buy.PurchaseAmount;
            var DateNow = DateTime.Now.ToString("MM/dd/yyyy");
            var BuyToDay = _context.tbl_Buy.Where(s => s.CustomerID_FK == CustomerID && s.UseCredit == true && s.Date == DateNow && s.CustomerGroupId == Customer.CustomerGroup_FK && s.IsActive == true).ToList();
            var BuyToDayOnline = _context.tbl_CustomerBuyOnline.Where(w => w.Buy == true && w.StatusCode == 1 && w.DateSubmit == DateNow && w.Customer_FK == CustomerID).ToList();
            int? CustomerGroupId = null;
            int SubPrice = 0;
            int MaxBuyDay = Convert.ToInt32(Customer.Price);
            var SaveCash = 0;
            bool SaveProductOffToCard = (Buy.Products?.Count() != 0) ? Buy.Buy.SaveProductOffToCard : false;
            if (Customer.CustomerGroup_FK != null)
            {

                MaxBuyDay = Customer.tbl_CustomerGroup.MaxBuyDey - Convert.ToInt32(BuyToDay.Sum(s => s.Cash)) - Convert.ToInt32(BuyToDayOnline.Sum(s => s.ProductPrice));
                if (MaxBuyDay < 0)
                {
                    MaxBuyDay = 0;
                }
                SaveCash = (Convert.ToInt32(Buy.Buy.PurchaseAmount) * Customer.tbl_CustomerGroup.BuyPercent) / 100;
            }
            int? SubId = null;
            CustomerGroupId = Customer.CustomerGroup_FK;

            if (!Buy.Buy.DisableDiscount)
            {
                if (Buy.Buy.UseCredit)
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
                        ReceivedCash -= Convert.ToInt32(Customer.Price);
                        if (ReceivedCash < 0)
                        {
                            ReceivedCash = 0;
                        }
                    }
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
                        SubPrice = (Convert.ToInt32(Buy.Buy.PurchaseAmount) * Customer.tbl_CustomerGroup.SubPercent) / 100;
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
                CustomerID_FK = CustomerID,
                Date = DateNow,
                FactorNumber = Buy.Buy.FactorNumber,
                UseCredit = Buy.Buy.UseCredit,
                Cash = cash,
                ReceivedCash = Convert.ToInt32(ReceivedCash),
                time = DateTime.Now.TimeOfDay.ToString(),
                CustomerGroupId = CustomerGroupId,
                Admin_FK = AdminId,
                IsActive = true,
                SubPrice = SubPrice,
                CustomerGroupName = CustomerGroupName,
                SubId = SubId,
                DisableDiscount = Buy.Buy.DisableDiscount,
                SaveProductOffToCard = SaveProductOffToCard,
                BuybyCustomer = false



            };
            _context.Add(buy);
            _context.SaveChanges();

            if (Buy.Products != null)
            {
                int SaveToCardProductOff = 0;
                for (int i = 0; i < Buy.Products.Count(); i++)
                {
                    var product = _service.FindProduct(Buy.Products[i].ProductID).Include(n => n.tbl_SMSReminder).Include(i => i.tbl_ProductGroup).ThenInclude(t => t.tbl_SMSReminder).SingleOrDefault();
                    if (product == null)
                    {
                        continue;
                    }
                    var SMSReminder = product.tbl_SMSReminder;
                    if (product.UseGroupSMSReminder && product.tbl_ProductGroup?.SMSReminder_FK != null)
                    {
                        SMSReminder = product.tbl_ProductGroup.tbl_SMSReminder;

                    }
                    if (SMSReminder != null)
                    {
                        var CheckExistSMSReminder = _context.tbl_SendSMSReminder.SingleOrDefault(s => s.IsActive == true && s.Product_FK == product.ProductID && s.Customer_FK == Customer.CustomerID);
                        if (CheckExistSMSReminder != null)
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
                    if (Buy.Buy.SaveProductOffToCard && !Buy.Buy.DisableDiscount && !Buy.Buy.UseCredit)
                    {
                        SaveToCardProductOff += Convert.ToInt32(((product.Price * productOff) / 100));
                    }
                    _context.Add(new tbl_ProductToBuy()
                    {
                        ProductId = product.ProductID,
                        CashId = buy.CashID,
                        Count = Buy.Products[i].Count,
                        IsActive = true,
                        PrcentOff = productOff,
                        ProductName = product.Name,
                        ProductPrice = Convert.ToInt32(product.Price),
                        ProductGroupName = GroupName


                    });
                    _context.SaveChanges();

                }
                buy.ReceivedCash -= SaveToCardProductOff;
                _context.SaveChanges();
                Customer.Price += SaveToCardProductOff;
                _context.SaveChanges();
            }
            if (!Customer.GiftCart)
            {
                if (Buy.Buy.UseCredit)
                {
                    _service.SendAutoSMS("BuyCard", Customer.Mobile, Customer, buy);
                }
                else
                {
                    _service.SendAutoSMS("BuyCash", Customer.Mobile, Customer, buy);

                }
            }
            var message = "خرید با موفقیت انجام شد";
            if (!Buy.Buy.UseCredit)
            {
                if (Customer.CustomerGroup_FK != null)
                {
                    if (Customer.tbl_CustomerGroup.UpgradeGroup != null && Customer.tbl_CustomerGroup.UpgradeGroup != 0)
                    {
                        var AllBuy = _context.tbl_Buy.Where(s => s.CustomerID_FK == Customer.CustomerID && s.CustomerGroupId == Customer.CustomerGroup_FK && s.IsActive == true && s.UseCredit == false).ToList();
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
                            message = "خرید با موفقیت انجام شد و گروه مشتری ارتقا یافت";
                        }
                    }
                }
            }
            return Ok(new { message = message, ID =  buy.CashID});
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (_service.DeleteBuy(id))
            {
                return Ok("خرید با موفقیت حذف شد");
            }
            else 
            {
                return NotFound("پیدا نشد");
            }
        }
    }
}
