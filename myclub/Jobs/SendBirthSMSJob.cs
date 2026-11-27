using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using myclub.Data;
using myclub.Dependencies;
using myclub.SMS;
using Quartz;

namespace myclub.Jobs
{
    [DisallowConcurrentExecution]
    public class SendBirthSMSJob : IJob
    {


        
        public Task Execute(IJobExecutionContext context)
        {
           var option = new DbContextOptionsBuilder<MyClubContext>();
            option.UseSqlServer("Data Source =.;Initial Catalog=ClubDB;Integrated Security=true");

            using (MyClubContext _context = new MyClubContext(option.Options))
            {
                var AdminBirth = _context.tbl_admin.Include(i => i.tbl_SMSSetting).Where(w => w.IsActive == true && w.SMSLimit > 0&&w.Demo==false).ToList();
                var _AuthRepository = new AuthenticationDependencies(_context);
                foreach (var Item in AdminBirth)
                {
                    _AuthRepository.SendBirhSMS(Item.AdminID);
                }
                _AuthRepository.SendEXSMS();
                _AuthRepository.SendSMSReminder();
            }
            return Task.CompletedTask;
        }
        
    }
}
