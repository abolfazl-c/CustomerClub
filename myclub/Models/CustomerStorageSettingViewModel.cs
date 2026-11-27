using myClub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Models
{
    public class CustomerStorageSettingViewModel
    {
        public List<tbl_CustomerStorageSetting> CustomerStorageSettings { get; set; }
        public List<tbl_CustomField> CustomFields { get; set; }
        public tbl_InvitationSetting tbl_InvitationSetting { get; set; }
        public List<tbl_CustomerGroup> CustomerGroups { get; set; }
    }
}
