using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using myclub.Services;
using System;

namespace myclub.Attributes
{
    public class CheckActiveAdmin : Attribute, IActionFilter
    {
        private AdminService _service;
        public void OnActionExecuted(ActionExecutedContext context)
        {
            _service = context.HttpContext.RequestServices.GetService<AdminService>();
            if (!_service.GetAdmin().IsActive)
            {
                context.Result = new RedirectToActionResult("LogOut", "Account", new { });
            }
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            //nothing
        }
    }
}
