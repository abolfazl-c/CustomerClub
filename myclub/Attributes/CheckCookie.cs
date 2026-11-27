using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using myclub.Helpers;
using myclub.Services;
using System;
using System.Linq;

namespace myclub.Attributes
{
    public class CheckCookie : Attribute, IActionFilter
    {
        
        public void OnActionExecuted(ActionExecutedContext context)
        {
            var hasSkip = context.ActionDescriptor.EndpointMetadata
            .Any(em => em.GetType() == typeof(SkipCheckCookie));
            if (hasSkip)
            {
                return;
            }

            var specialclaim = context.HttpContext.User.Claims.FirstOrDefault(f => f.Type == "sec")?.Value;
            if (specialclaim != SecurityHelper.GenCookie(context.HttpContext))
            {
                context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                context.Result = new RedirectToActionResult("index", "Account", new { });
            }
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            //nothing
        }
    }
}
