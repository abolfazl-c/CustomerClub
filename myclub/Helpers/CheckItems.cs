using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace myclub.Helpers
{
    public static class CheckItems
    {
        public static bool CheckPersianDate(string DateInput)
        {
            if (!String.IsNullOrEmpty(DateInput))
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
            }
           
            return true;
        }
        public static bool PersianDateIsValid(string DateInput)
        {
            if (String.IsNullOrEmpty(DateInput))
            {
                return false;
            }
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
        private static bool CheckUrl(string url)
        {
            if (url == null || url == "")
            {
                return false;
            }
            string pattern = @"(http|ftp|https):\/\/([\w\-_]+(?:(?:\.[\w\-_]+)+))([\w\-\.,@?^=%&amp;:/~\+#]*[\w\-\@?^=%&amp;/~\+#])?";
            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            return reg.IsMatch(url);


        }
    }
}
