using System.Collections.Generic;
using System.Net.Http;

namespace myclub.SMS
{
    public static class SendActiveCode
    {
        public static void SendSMS(string message,string number)
        {
            string username= "**********";
            string password = "*************";
            string SenderNumber="***********";
            string path = "https://niksms.com/fa/publicapi/ptpSms";
            var formContent = new FormUrlEncodedContent(new[]
                {
                            new KeyValuePair<string, string>("username", username),
                            new KeyValuePair<string, string>("password", password),
                            new KeyValuePair<string, string>("senderNumber", SenderNumber),
                            new KeyValuePair<string, string>("numbers",number),
                            new KeyValuePair<string, string>("message",message)
                });
            using (HttpClient myHttpClient = new HttpClient())
            {
                var res =  myHttpClient.PostAsync(path, formContent).Result.Content.ReadAsStringAsync();
            }
        }
    }
}
