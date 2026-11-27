using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using myclub.Data;
using myclub.Models;
using myclub.SMS;
using myClub.Models;

namespace myclub.Dependencies
{
    public class AuthenticationDependencies
    {
        private MyClubContext _context;
        public AuthenticationDependencies(MyClubContext context)
        {
            _context = context;
        }
        public void CalculateSMS(int SMSCount, tbl_admin admin)
        {
            if (String.IsNullOrEmpty(admin.SMSUsername))
            {
                admin.SMSLimit -= SMSCount;
                _context.SaveChanges();
            }
        }
        public bool CheckSMSCount(int SMSCount, tbl_admin admin)
        {
            if (String.IsNullOrEmpty(admin.SMSUsername))
            {
                if (admin.SMSLimit >= SMSCount)
                {
                    return true;
                }
                return false;
            }
            return true;
        }
        public bool CheckUrl(string url)
        {
            if (url == null || url == "")
            {
                return false;
            }
            string pattern = @"(http|ftp|https):\/\/([\w\-_]+(?:(?:\.[\w\-_]+)+))([\w\-\.,@?^=%&amp;:/~\+#]*[\w\-\@?^=%&amp;/~\+#])?";
            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            return reg.IsMatch(url);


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
        public void SendBirhSMS(int AdminId)
        {
            var pe = new PersianCalendar();
            var admin = _context.tbl_admin.SingleOrDefault(s => s.AdminID == AdminId);
            var SMSPanel = new NikSMS(admin);
            var Customers = _context.tbl_Customer.Where(w => w.IsActive == true && w.GiftCart == false && w.Admin_FK == admin.AdminID).ToList();
            if (admin.SMSSetting_FK != null)
            {
                if (admin.tbl_SMSSetting.BirthDay)
                {
                    if (admin.LastSentbirthday != DateTime.Now.ToString("yyyy-MM-dd"))
                    {
                        admin.LastSentbirthday = DateTime.Now.ToString("yyyy-MM-dd");
                        _context.SaveChanges();
                        var BirthdayCustomers = new List<tbl_Customer>();

                        var DateNow = DateTime.Now.AddDays(3);
                        foreach (var Item in Customers)
                        {
                            if (Item.Birth != "" && Item.Birth != null && CheckPersianDate(Item.Birth))
                            {


                                var SplitDate = Item.Birth.Split("/");
                                if (SplitDate[1] == pe.GetMonth(DateNow).ToString("00") && SplitDate[2] == pe.GetDayOfMonth(DateNow).ToString("00"))
                                {
                                    BirthdayCustomers.Add(Item);
                                }
                            }

                        }
                        string SMSText = "";
                        int SMSTextCount = 0;
                        var Numbers = new List<string>();
                        var SMSList = new List<string>();
                        foreach (var Item in BirthdayCustomers.ToList())
                        {
                            if (!CheckSMSCount(0, admin))
                            {
                                break;
                            }
                            tbl_AutoSMS AutoSMS = null;
                            if (Item.CustomerGroup_FK != null)
                            {
                                AutoSMS = _context.tbl_CustomerGroup.Include(i => i.tbl_AutoSMS).SingleOrDefault(s => s.Id == Item.CustomerGroup_FK).tbl_AutoSMS;
                            }
                            if (!admin.tbl_SMSSetting.BirthDay && AutoSMS == null)
                            {
                                continue;
                            }
                            SMSText = (AutoSMS != null) ? AutoSMS.BirthDayTxt : admin.tbl_SMSSetting.BirthDayTxt;
                            if (String.IsNullOrEmpty(SMSText))
                            {
                                continue;
                            }
                            SMSText = SMSText.Replace("[(Name)]", Item.Name)
                                .Replace("[(Family)]", Item.Family)
                                .Replace("[(Birth)]", Item.Birth).Trim();
                            SMSTextCount = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(SMSText.Length) / 50));
                            if (!CheckSMSCount(SMSTextCount, admin))
                            {
                                break;
                            }
                            
                            
                            var SentSMS = new tbl_SentSMS()
                            {
                                SMSText = SMSText,
                                DateSend = DateTime.Now,
                                AdminId = admin.AdminID,
                                IsAutomatic = true,
                                IsGroup = false
                            };
                            _context.tbl_SentSMS.Add(SentSMS);
                            Numbers.Add(Item.Mobile);
                            SMSList.Add(SMSText);
                            

                            CalculateSMS(SMSTextCount, admin);
                        }
                        SMSPanel.SendGroup(Numbers, SMSList);
                    }
                }
            }
        }
        public void SendEXSMS()
        {
            /*var pe = new PersianCalendar();
            var ThreeDay = DateTime.Now.AddDays(3);
            var PersianThreeday = pe.GetYear(ThreeDay).ToString() + "/" + pe.GetMonth(ThreeDay).ToString("00") + "/" + pe.GetDayOfMonth(ThreeDay).ToString("00");
            var OneDay = DateTime.Now.AddDays(1);
            var PersianOneDay = pe.GetYear(OneDay).ToString() + "/" + pe.GetMonth(OneDay).ToString("00") + "/" + pe.GetDayOfMonth(OneDay).ToString("00");
            var admins = _context.tbl_admin.Where(w => w.PhoneNumber != null && w.IsActive == true && (w.Date == PersianOneDay || w.Date == PersianThreeday)).ToList();
            var AdminsThreeDay = new List<tbl_admin>();
            var AdminsOneDay = new List<tbl_admin>();
            foreach (var Item in admins)
            {
                if (Item.Date == PersianOneDay)
                {
                    AdminsOneDay.Add(Item);
                }
                else
                {
                    AdminsThreeDay.Add(Item);
                }
            }
            var SMSPanel = new NikSMS(new tbl_admin());
            SMSPanel.SendGroup(AdminsThreeDay.Select(s => s.PhoneNumber).ToList(), new List<string>() { "مشترک گرامی از اعتبار زمانی پنل شما تنها ۳ روز باقی مانده است لطفا جهت تمدید به پنل باشگاه مشتریان نرم افزاران مراجعه فرمایید." });
            SMSPanel.SendGroup(AdminsOneDay.Select(s => s.PhoneNumber).ToList(), new List<string>() { "مشترک گرامی از اعتبار زمانی پنل شما تنها 1 روز باقی مانده است لطفا جهت تمدید به پنل باشگاه مشتریان نرم افزاران مراجعه فرمایید." });
            */
           
        }
        public void SendSMSReminder()
        {
            var DateNow = DateTime.Now;
            var SMSReminders = _context.tbl_SendSMSReminder
                .Include(c => c.tbl_Product)
                .Include(n=> n.tbl_SMSReminder)
                .Include(i=> i.tbl_Customer).ThenInclude(t=> t.tbl_admin)
                .Where(w => w.IsActive == true && w.Date == DateNow.ToString("MM/dd/yyyy")).ToList();
            foreach (var Item in SMSReminders)
            {
                var admin = Item.tbl_Customer.tbl_admin;
                var SMSText = Item.tbl_SMSReminder.Text;
                SMSText= SMSText.Replace("[(Name)]", Item.tbl_Customer.Name)
                                .Replace("[(Family)]", Item.tbl_Customer.Family)
                                .Replace("[(Code)]", Item.tbl_Customer.Code)
                                .Replace("[(ProductName)]", Item.tbl_Product.Name)
                                .Replace("[(Credit)]", Item.tbl_Customer.Price.ToString("n0")).Trim();
                var SMSTextCount = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(SMSText.Length) / 50));
                if (!CheckSMSCount(SMSTextCount, admin))
                {
                    return;
                }
                var SentSMS = new tbl_SentSMS()
                {
                    SMSText = SMSText,
                    DateSend = DateTime.Now,
                    AdminId = admin.AdminID,
                    IsAutomatic = true,
                    IsGroup = false
                };
                _context.Add(SentSMS);
                _context.SaveChanges();
                var SMSPanel = new NikSMS(admin);
                SMSPanel.SendGroup(new List<string>() {Item.tbl_Customer.Mobile }, new List<string>() { SMSText });
                CalculateSMS(SMSTextCount, admin);
                Item.SentCount++;
                _context.SaveChanges();
                if (Item.tbl_SMSReminder.Times<=Item.SentCount)
                {
                    Item.IsActive = false;

                }
                else
                {
                    Item.Date = DateTime.Now.AddDays(Item.tbl_SMSReminder.Days).ToString("MM/dd/yyyy");
                }
                _context.SaveChanges();
            }
        }
    }
}
