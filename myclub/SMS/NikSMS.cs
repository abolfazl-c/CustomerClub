using NikSms.Library.Net.WebApi;
using NikSms.Library.Net.ViewModels;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using myclub.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using myClub.Models;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace myclub.SMS
{
    public class NikSMS
    {

        private tbl_admin admin;
        private string username;
        private string password;
        private string SenderNumber;
        public NikSMS(tbl_admin _admin)
        {
            admin = _admin;

            if (!String.IsNullOrEmpty(admin.SMSUsername) && !String.IsNullOrEmpty(admin.SMSPassword) && !String.IsNullOrEmpty(admin.SMSSenderNumber))
            {
                username = admin.SMSUsername;
                password = admin.SMSPassword;
                SenderNumber = admin.SMSSenderNumber;
            }

        }
        private bool CheckUrl(string url)
        {
            if (url == null || url == "")
            {
                return false;
            }
            string pattern = @"(http|ftp|https):\/\/([\w\-_]+(?:(?:\.[\w\-_]+)+))([\w\-\.,@?^=%&amp;:/~\+#]*[\w\-\@?^=%&amp;/~\+#])?";
            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            return reg.IsMatch(url);


        }
        public async Task SendGroup(List<string> numbers, List<string> message)
        {
           
            if (String.IsNullOrEmpty(admin.SMSUsername) || String.IsNullOrEmpty(admin.SMSPassword) || String.IsNullOrEmpty(admin.SMSSenderNumber))
            {
                return;
            }
            string path = "https://niksms.com/fa/publicapi/ptpSms";
            var NewList = new List<string>();
            foreach (var Item in message)
            {
                NewList.Add(Item.Replace(',', '،'));
            }
            message = NewList;
            for (; numbers.Count() > 0;)
            {
                var sendMessage = message.Take(90).ToList();
                message = message.Skip(90).ToList();
                var sendnumbers = numbers.Take(90).ToList();
                numbers = numbers.Skip(90).ToList();
                var aa = string.Join(",", sendnumbers);
                var vv = string.Join(",", sendMessage);
                var formContent = new FormUrlEncodedContent(new[]
                {
                            new KeyValuePair<string, string>("username", username),
                            new KeyValuePair<string, string>("password", password),
                            new KeyValuePair<string, string>("senderNumber", SenderNumber),
                            new KeyValuePair<string, string>("numbers",string.Join(",", sendnumbers)),
                            new KeyValuePair<string, string>("message",string.Join(",", sendMessage))
                });
                using (HttpClient myHttpClient = new HttpClient())
                {
                    var res = await myHttpClient.PostAsync(path, formContent).Result.Content.ReadAsStringAsync();
                }

            }

        }


    }
}
