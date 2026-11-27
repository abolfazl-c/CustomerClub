using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using myclub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using myclub.Data;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using myclub.Dependencies;
using System.Globalization;
using myclub.Models.ApiModels;

namespace myclub.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private MyClubContext _context;
        private AuthenticationDependencies _AuthRepository;

        public AuthController(MyClubContext context, AuthenticationDependencies AuthRepository)
        {
            _context = context;
            _AuthRepository = AuthRepository;
        }
        [HttpPost]
        public IActionResult Post([FromBody] APILogin login)
        {
           
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var admin = _context.tbl_admin.SingleOrDefault(s => s.UserName == login.UserName && s.Password == login.Password);
            if (admin==null)
            {
                return Unauthorized("اطلاعات وارد شده اشتباه است");
            }
            if (admin.IsActive==false)
            {
                return Unauthorized("حساب کاربری شما غیر فعال است");
            }
            var pe = new PersianCalendar();
            if (admin.Date != "" && admin.Date != null)
            {

                var SplitDate = admin.Date.Split("/");
                DateTime ExpiryDate = new DateTime(Convert.ToInt32(SplitDate[0]), Convert.ToInt32(SplitDate[1]), Convert.ToInt32(SplitDate[2]), pe);
                if (DateTime.Compare(ExpiryDate, DateTime.Now) < 0)
                {
                    return Unauthorized("تاریخ اعتبار حساب شما به پایان رسیده است");
                }
            }
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Od4aAac1HsD@c2fGC34A89cs$"));

            var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var tokenOption = new JwtSecurityToken(
                issuer: "https://localhost:44305",
                claims: new List<Claim>
                {
                    new Claim(ClaimTypes.Name, admin.UserName),
                    new Claim("ID", admin.AdminID.ToString()),
                    new Claim("UserType", "admin"),
                    new Claim("AccessToAdmin","true")
                },
                expires: DateTime.Now.AddDays(1),
                signingCredentials: signinCredentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOption);

            return Ok(new { token = tokenString });
        }
    }
}
