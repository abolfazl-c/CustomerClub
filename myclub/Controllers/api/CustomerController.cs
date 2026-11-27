using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using myclub.Data;
using Microsoft.EntityFrameworkCore;
using myclub.Dependencies;
using System.Text.Json;
using myClub.Models;
using myclub.Models;
using myclub.Helpers;
using myclub.Services;
using myclub.Models.ApiModels;
using myclub.DTOs.Admin;

namespace myclub.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        private MyClubContext _context;
        private ApiDependencies _ApiDependencies;
        private AdminService _service;

        public CustomerController(MyClubContext context, ApiDependencies ApiDependencies, AdminService service)
        {
            _context = context;
            _ApiDependencies = ApiDependencies;
            _service = service;
        }
        [HttpGet("GetAllGroups", Name = "GetAllGroups")]
        public IActionResult GetAllGroups()
        {
            var res = _service.GetCustomerGroups()
                .Select(s=> new CustomerGroupModel() 
                { 
                    Id=s.Id,
                    AmountToUpgrade=s.PriceToUpgrade,
                    BuyPercent=s.BuyPercent,
                    Cycle=s.Cycle,
                    MaxBuyDey=s.MaxBuyDey,
                    Name=s.Name,
                    SubPercent=s.SubPercent,
                    UpgradeGroup=s.UpgradeGroup
                })
                .ToList();
            return Ok(res);
        }
        [HttpGet("GetAllCustomer/{Count}/{Page?}", Name = "GetAllCustomer")]
        public IActionResult GetAllCustomer([FromRoute] int Count, [FromRoute] int Page=1)
        {
            if (Page == 0)
            {
                Page = 1;
            }
            if (Count <= 0)
            {
                return BadRequest();
            }
            var Customers = _service.GetActiveCustomers(true).ToList();
            var pageCount = 0;
            var x = Count;
            pageCount = paging.GetPageCount(Customers.Count(), Count);
            
            var skip = (Page - 1) * x;
            Request.HttpContext.Response.Headers.Add("Page-Count", pageCount.ToString());
            Request.HttpContext.Response.Headers.Add("Customer-Count", Customers.Count().ToString());
            var ReturnCustomer = new List<CustomerModel>();
            Customers = Customers.Skip(skip).Take(x).ToList();

            foreach (var Item in Customers)
            {
                var address = _service.FindCustomerAddress(Item.CustomerID);
                var NewModel =  new CustomerModel()
                {
                    Id = Item.CustomerID,
                    Birth = Item.Birth,
                    Code = Item.Code,
                    Email = Item.Email,
                    Family = Item.Family,
                    info = Item.info,
                    Mobile = Item.Mobile,
                    Name = Item.Name,
                    Tell = Item.Tell,
                    Credit = Convert.ToInt64(Item.Price),
                    City = address.City,
                    Extra = address.Extra,
                    State = address.State,
                    GroupId = Item.CustomerGroup_FK
                };
                ReturnCustomer.Add(NewModel);
            }
            
            return Ok(ReturnCustomer.ToList());
        }
        [HttpGet("{id}")]
        public IActionResult Get([FromRoute] int id)
        {

            var customer = _service.FindCustomerById(id).Include(i => i.tbl_CustomerGroup).SingleOrDefault();
            if (customer == null)
            {
                return NotFound("مشتری مورد نظر پیدا نشد");
            }
            var address = _service.FindCustomerAddress(customer.CustomerID);

            var Customer = new CustomerModel()
            {
                Id = customer.CustomerID,
                Birth = customer.Birth,
                Code = customer.Code,
                Email = customer.Email,
                Family = customer.Family,
                info = customer.info,
                Mobile = customer.Mobile,
                Name = customer.Name,
                Tell = customer.Tell,
                Credit = Convert.ToInt64(customer.Price),
                City = address.City,
                Extra = address.Extra,
                State = address.State,
                GroupId = customer.CustomerGroup_FK


            };
            var CustomField = _context.tbl_CustomField
                .Include(i => i.tbl_FieldToCustomer)
                .Where(w => w.IsActive == true && w.Admin_Fk == _ApiDependencies.GetAdminId())
                .Select(s => new CustomFieldModel()
                {
                    Id = s.Id,
                    FieldName = s.FieldName,
                    Value = s.tbl_FieldToCustomer.Where(h => h.CustomerFK == customer.CustomerID).Select(e => e.FieldValue).SingleOrDefault()
                }).ToList();
            return Ok(new FullCustomer() { Customer = Customer, CustomFields = CustomField });
        }
        [HttpPost]
        public IActionResult Post([FromBody]FullCustomer Customer)
        {
            var admin = _ApiDependencies.GetAdmin();
            if (admin.CustomerLimit == 0)
            {
                return StatusCode(406, "شما تمام مشتریان خود را استفاده کرده اید");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var AddCustomer = new AddCustomerViewModel()
            {
                Name = Customer.Customer.Name,
                Birth = Customer.Customer.Birth,
                City = Customer.Customer.City,
                Code = Customer.Customer.Code,
                CustomerGroup = (Customer.Customer.GroupId != null) ? _service.FindCustomerGroup(Convert.ToInt32(Customer.Customer.GroupId)).Name : null,
                Email = Customer.Customer.Email,
                Extra = Customer.Customer.Extra,
                Family = Customer.Customer.Family,
                Mobile = Customer.Customer.Mobile,
                Price = Customer.Customer.Credit,
                State = Customer.Customer.State,
                SubMobile = Customer.Customer.SubMobile,
                Tell = Customer.Customer.Tell
            };
            
            var Errors = _service.AddCustomerDataValidation(AddCustomer);
            if (Customer.Customer.Birth!=null && !_ApiDependencies.CheckPersianDate(Customer.Customer.Birth))
            {
                Errors.Add("Birth", "تاریخ تولد معتبر نمی باشد");
            }
            if (Errors.Count() > 0)
            {
                foreach (var error in Errors)
                {
                    ModelState.AddModelError(error.Key, error.Value);
                }
                return BadRequest(ModelState);
            }
            var InsertCustomer = _service.AddCustomer(AddCustomer);
            var FieldToCustomer = new List<tbl_FieldToCustomer>();
            if (Customer.CustomFields==null)
            {
                Customer.CustomFields = new List<CustomFieldModel>();
            }
            foreach (var Item in Customer.CustomFields)
            {
                if (!String.IsNullOrEmpty(Item.Value)&&_service.FindCustomField(Item.Id)!=null)
                {
                    FieldToCustomer.Add(new tbl_FieldToCustomer()
                    {
                        FieldValue = Item.Value,
                        CustomerFK = InsertCustomer.CustomerID,
                        CustomFieldFK = Item.Id
                    });
                }
            }
            _context.AddRange(FieldToCustomer);
            _context.SaveChanges();
            
            return Ok(InsertCustomer.CustomerID);
        }
        [HttpPut("{id}")]
        public IActionResult Put([FromRoute] int id,[FromBody] FullCustomer Customer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var admin = _ApiDependencies.GetAdmin();
            var customer= _context.tbl_Customer.Include(i => i.tbl_CustomerGroup).SingleOrDefault(s => s.Admin_FK == admin.AdminID && s.CustomerID == id && s.IsActive == true);
            if (customer==null)
            {
                return NotFound("کاربر مورد نظر پیدا نشد");
            }
            bool BadReq = false;

            if (_context.tbl_Customer.SingleOrDefault(s => s.Code == Customer.Customer.Code && s.CustomerID != id && s.Admin_FK == admin.AdminID && s.IsActive == true) != null)
            {
                ModelState.AddModelError("Code", "کد کاربری تکراری است");
                BadReq = true;
            }
            if (_context.tbl_Customer.SingleOrDefault(s => s.Mobile == Customer.Customer.Mobile && s.Admin_FK == admin.AdminID && s.IsActive == true && s.CustomerID != id) != null)
            {
                ModelState.AddModelError("Mobile", "شماره موبایل در سیستم موجود است");
                BadReq = true;

            }
            if (!String.IsNullOrEmpty(Customer.Customer.Birth))
            {
                if (!_ApiDependencies.CheckPersianDate(Customer.Customer.Birth))
                {

                    ModelState.AddModelError("Birth", "فرمت تاریخ ورودی صحیح نیست");
                    BadReq = true;

                }

            }
            if (!String.IsNullOrEmpty(Customer.Customer.SubMobile))
            {
                var SubMobileIsValid = _service.SubMobileIsValid(Customer.Customer.SubMobile);
                if (Customer.Customer.Mobile == Customer.Customer.SubMobile || !SubMobileIsValid)
                {
                    ModelState.AddModelError("SubMobile", "شماره معتبر نیست میتوانید این قسمت را خالی بگذارید");
                    BadReq = true;
                }

            }
            if (Customer.Customer.GroupId != null)
            {

                var Group = _service.FindCustomerGroup(Convert.ToInt32(Customer.Customer.GroupId));
                if (Group == null)
                {

                    ModelState.AddModelError("GroupId", "گروه پیدا نشد میتوانید این بخش را خالی بگذارید");
                    BadReq = true;
                }

            }

            if (BadReq)
            {
                return BadRequest(ModelState);
            }
            var address = _context.tbl_Address.SingleOrDefault(s => s.CustomerID_FK == id);
            customer.Name = Customer.Customer.Name;
            customer.Family = Customer.Customer.Family;
            customer.Mobile = Customer.Customer.Mobile;
            customer.Birth = Customer.Customer.Birth;
            customer.Code = Customer.Customer.Code;
            customer.Tell = Customer.Customer.Tell;
            customer.Email = Customer.Customer.Email;
            customer.Price = Convert.ToDecimal(Customer.Customer.Credit);
            customer.info = Customer.Customer.info;
            customer.CustomerGroup_FK = Customer.Customer.GroupId;
            customer.SubMobile = Customer.Customer.SubMobile;
            _context.SaveChanges();
            address.State = Customer.Customer.State;
            address.City = Customer.Customer.City;
            address.Extra = Customer.Customer.Extra;
            _context.SaveChanges();
            var FieldToCustomer = new List<tbl_FieldToCustomer>();
            if (Customer.CustomFields!=null)
            {
                var AllFields = _context.tbl_FieldToCustomer.Where(w => w.CustomerFK == customer.CustomerID).ToList();
                _context.RemoveRange(AllFields);
                _context.SaveChanges();
                foreach (var Item in Customer.CustomFields)
                {
                    if (!String.IsNullOrEmpty(Item.Value) && _service.FindCustomField(Item.Id) != null)
                    {
                        FieldToCustomer.Add(new tbl_FieldToCustomer()
                        {
                            FieldValue = Item.Value,
                            CustomerFK = customer.CustomerID,
                            CustomFieldFK = Item.Id
                        });
                    }
                }
                _context.AddRange(FieldToCustomer);
                _context.SaveChanges();
            }
            
            return Ok("کاربر با موفقیت ویرایش شد");
        }
        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute]int id)
        {

            var Delete = _service.DeleteCustomer(id);
            if (Delete)
            {
                return Ok("کاربر با موفقیت حذف شد");
            }
            return NotFound("کاربر مورد نظر پیدا نشد");
        }
    }
   
}
