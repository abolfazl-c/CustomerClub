using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Helpers
{
    public static class paging
    {
        public static int GetPageCount(int Count,int Paging)
        {
            if (Count > 0)
            {
                double PageCount = Convert.ToDouble(Count) / Paging;
                if (PageCount > Count / Paging && PageCount > 1)
                {
                    PageCount += 1;
                }
                return Convert.ToInt32(Math.Floor(PageCount));

            }
            return 0;
        }
    }
}
