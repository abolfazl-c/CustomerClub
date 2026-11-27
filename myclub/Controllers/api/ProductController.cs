using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using myclub.Data;
using myclub.Dependencies;
using myclub.DTOs.Admin;
using myclub.Helpers;
using myclub.Models.ApiModels;
using myclub.Services;
using myClub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductController : ControllerBase
    {
        private MyClubContext _context;
        private ApiDependencies _ApiDependencies;
        private AdminService _service;
        public ProductController(MyClubContext context, ApiDependencies ApiDependencies, AdminService service)
        {
            _context = context;
            _ApiDependencies = ApiDependencies;
            _service= service;
        }
        [HttpGet("GetAllProductGroups", Name = "GetAllProductGroups")]
        public IActionResult GetAllProductGroups()
        {
            var res = _service.GetProductGroups().Select(s => new ProductGroupModel()
            {
                id = s.ProductGroupID,
                Name = s.Name,
                PercentOff = s.PercentOff,
                DiscountUntilDate = s.Date
            });
            return Ok(res);
        }
        [HttpGet("GetProductGroup/{ID}", Name = "GetProductGroup")]
        public IActionResult GetProductGroup(int ID)
        {
            var ProductGroup = _service.FindProductGroup(ID);
            if (ProductGroup==null)
            {
                return NotFound("پیدا نشد");
            }
            return Ok(new ProductGroupModel()
            {
                id = ProductGroup.ProductGroupID,
                Name = ProductGroup.Name,
                PercentOff = ProductGroup.PercentOff,
                DiscountUntilDate = ProductGroup.Date
            });
        }
        [HttpGet("GetAllProduct/{Count}/{Page?}", Name = "GetAllProduct")]
        public IActionResult GetAllProduct([FromRoute] int Count, [FromRoute] int Page = 1)
        {
            if (Page == 0)
            {
                Page = 1;
            }
            if (Count <= 0)
            {
                return BadRequest();
            }
            var Products = _service.GetProducts(true).ToList();
            var pageCount = 0;
            var x = Count;
            pageCount = paging.GetPageCount(Products.Count(), Page);
            var skip = (Page - 1) * x;
            Request.HttpContext.Response.Headers.Add("Page-Count", pageCount.ToString());
            Request.HttpContext.Response.Headers.Add("Product-Count", Products.Count().ToString());
            Products = Products.Skip(skip).Take(x).ToList();
            var res = Products.Select(s=> new ProductModel()
            { 
                ProductID=s.ProductID,
                Name=s.Name,
                Code = s.Code,
                Price = Convert.ToInt64(s.Price),
                PercentOff =s.PercentOff,
                GroupID=s.GroupId,
                BuyOnlineCapability=s.BuyOnline,
                BuyOnlineCount=s.BuyOnlineCount,
                ReservationCapability=s.Reserve,
                ReserveCount= s.ReserveCount,
                Description = s.Description,
            });

            return Ok(res);
        }
        [HttpGet("{id}")]
        public IActionResult Get([FromRoute]int id)
        {
            var Product = _service.FindProduct(id).SingleOrDefault();
            if (Product == null)
            {
                return NotFound("محصول مورد نظر پیدا نشد");
            }
            var model = new ProductModel()
            {
                ProductID = Product.ProductID,
                Name = Product.Name,
                Code = Product.Code,
                Price = Convert.ToInt64(Product.Price),
                PercentOff = Product.PercentOff,
                GroupID = Product.GroupId,
                BuyOnlineCapability = Product.BuyOnline,
                BuyOnlineCount = Product.BuyOnlineCount,
                ReservationCapability = Product.Reserve,
                ReserveCount = Product.ReserveCount,
                Description = Product.Description,
            };
            return Ok(model);
        }
        [HttpPost]
        public IActionResult Post([FromBody] ProductModel product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var StandardModel = new ProductViewModel()
            {
                BuyOnline=product.BuyOnlineCapability,
                BuyOnlineCount=product.BuyOnlineCount,
                Code=product.Code,
                Description=product.Description,
                Name=product.Name,
                PercentOff=product.PercentOff,
                Price = (int)product.Price,
                Reserve = product.ReservationCapability,
                ReserveCount=product.ReserveCount,
                SMSReminderID = "none",
                ProductGroup=(_service.FindProductGroup(Convert.ToInt32(product.GroupID))!=null)? _service.FindProductGroup(Convert.ToInt32(product.GroupID)).Name: product.GroupID.ToString(),
                
            };
            var Errors = _service.AddProductDataValidation(StandardModel);
            if (Errors.Count() > 0)
            {
                string message = "";
                foreach (var error in Errors)
                {
                    message += error.Value + "\n";
                }
                return BadRequest(message);
            }
            _service.AddProduct(StandardModel);
            return Ok("محصول با موفقیت افزوده شد");
        }
        [HttpPut("{id}")]
        public IActionResult Put(int id,ProductModel product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(product);
            }
            var admin = _ApiDependencies.GetAdmin();
            var OldProduct = _service.FindProduct(id).SingleOrDefault();
            if (OldProduct == null)
            {
                return NotFound("محصول مورد نظر پیدا نشد");
            }
            var StandardModel = new ProductViewModel()
            {
                BuyOnline = product.BuyOnlineCapability,
                BuyOnlineCount = product.BuyOnlineCount,
                Code = product.Code,
                Description = product.Description,
                Name = product.Name,
                PercentOff = product.PercentOff,
                Price = (int)product.Price,
                Reserve = product.ReservationCapability,
                ReserveCount = product.ReserveCount,
                SMSReminderID = "none",
                ProductGroup = (_service.FindProductGroup(Convert.ToInt32(product.GroupID)) != null) ? _service.FindProductGroup(Convert.ToInt32(product.GroupID)).Name : product.GroupID.ToString(),

            };
            var Errors = _service.EditProductDataValidation(StandardModel, OldProduct);
            if (Errors.Count() > 0)
            {
                string message = "";
                foreach (var error in Errors)
                {
                    message += error.Value + "\n";
                }
                return BadRequest(message);
            }

            _service.UpdateProduct(StandardModel, OldProduct);
            return Ok("محصول با موفقیت ویرایش شد");
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            
            var Product = _service.DeleteProduct(id);
            if (!Product)
            {
                return NotFound("محصول مورد نظر پیدا نشد");
            }
            return Ok("محصول با موفقیت حذف شد");
        }
    }
}
