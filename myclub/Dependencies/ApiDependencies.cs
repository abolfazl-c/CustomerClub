using Microsoft.AspNetCore.Http;
using myclub.Data;
using myClub.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Dependencies
{
    public class ApiDependencies
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private MyClubContext _context;
        public ApiDependencies(IHttpContextAccessor httpContextAccessor, MyClubContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }
        public int GetAdminId()
        {
            return Convert.ToInt32(_httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
        }
        public tbl_admin GetAdmin()
        {
            return _context.tbl_admin.SingleOrDefault(s => s.AdminID == GetAdminId());
        }
        public bool CheckPersianDate(string DateInput)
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
    }
}
