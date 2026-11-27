using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using myclub.Data;
using myclub.Models;
using myclub.Services;
using myClub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Attributes
{
    public class CheckAccess : Attribute, IActionFilter
    {
        private ActionExecutingContext _accessor;
        private AdminService _service;
        
        public string AccessTo { get; set; }
        private bool IsAdmin()
        {
            return (_accessor.HttpContext.User.Claims.FirstOrDefault(f => f.Type == "UserType").Value == "admin") ? true : false;
        }
        private bool CheckAccessToAction()
        {
            if (IsAdmin())
            {
                return true;
            }
            return _service.CheckAccess(AccessTo);
        }
        public void OnActionExecuting(ActionExecutingContext context)
        {
            _accessor = context;
            _service= context.HttpContext.RequestServices.GetService<AdminService>();
            if (!CheckAccessToAction())
            {
                context.Result = new RedirectToActionResult("NotAccess","Home",new { });
            }


            
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {


            //To do : after the action executes  
        }
    }
}
