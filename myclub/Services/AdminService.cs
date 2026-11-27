using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using myclub.Data;
using myclub.DTOs.Admin;
using myclub.Helpers;
using myclub.Models;
using myclub.SMS;
using myClub.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace myclub.Services
{
    public class AdminService
    {
        private MyClubContext _context;
        private readonly IHttpContextAccessor _accessor;

        public AdminService(MyClubContext context, IHttpContextAccessor accessor)
        {
            _context = context;
            _accessor = accessor;
        }
        private bool IsAdmin()
        {

            return (_accessor.HttpContext.User.Claims.FirstOrDefault(f => f.Type == "UserType").Value == "admin") ? true : false;
        }
        private int GetAdminId()
        {
            if (!IsAdmin())
            {
                int ConvertToInt = Convert.ToInt32(_accessor.HttpContext.User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
                int Id = _context.tbl_Cashier.SingleOrDefault(s => s.CashierID == ConvertToInt).Admin_FK;
                return Id;
            }

            return Convert.ToInt32(_accessor.HttpContext.User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
        }
        public tbl_admin GetAdmin()
        {
            return _context.tbl_admin.SingleOrDefault(s => s.AdminID == GetAdminId());
        }
        public bool CheckAccess(string AccessTo)
        {
            tbl_Cashier Cashier;
            if (!IsAdmin())
            {
                int ConvertToInt = Convert.ToInt32(_accessor.HttpContext.User.Claims.FirstOrDefault(f => f.Type == "ID").Value);
                Cashier = _context.tbl_Cashier.SingleOrDefault(s => s.CashierID == ConvertToInt);
            }
            else
            {
                return true;
            }
            switch (AccessTo)
            {
                case "ToCustomer":
                    return Cashier.ToCustomer;
                case "ToCustomerGroup":
                    return Cashier.ToCustomerGroup;
                case "ToBuy":
                    return Cashier.ToBuy;
                case "ToReportBuy":
                    return Cashier.ToReportBuy;
                case "ToReportCustomer":
                    return Cashier.ToReportCustomer;
                case "ToProduct":
                    return Cashier.ToProduct;
                case "ToProductGroup":
                    return Cashier.ToProductGroup;
                case "ToCashier":
                    return Cashier.ToCashier;
                case "ToSMS":
                    return Cashier.ToSMS;
                default:
                    return false;

            }
        }
        public void CalculateSMS(int SMSCount, tbl_admin admin)
        {
            /*if (String.IsNullOrEmpty(admin.SMSUsername))
            {
                admin.SMSLimit -= SMSCount;
                _context.SaveChanges();
            }*/
        }
        public bool CheckSMSCount(int SMSCount, tbl_admin admin)
        {
            /*if (String.IsNullOrEmpty(admin.SMSUsername))
            {
                if (admin.SMSLimit >= SMSCount)
                {
                    return true;
                }
                return false;
            }*/
            return true;
        }
        public void SendAutoSMS(string SMSType, string number, tbl_Customer Customer, tbl_Buy Buy)
        {
            var admin = _context.tbl_admin.Include(i => i.tbl_SMSSetting).SingleOrDefault(s => s.AdminID == GetAdminId());
            int SMSTextCount = 0;
            if (CheckSMSCount(0, admin))
            {

                var SMSPanel = new NikSMS(admin);
                var Numbers = new List<string>();
                string SMSText = "";
                Numbers.Add(number);
                tbl_AutoSMS AutoSMS = null;
                if (Customer.CustomerGroup_FK != null)
                {
                    AutoSMS = _context.tbl_CustomerGroup.Include(i => i.tbl_AutoSMS).SingleOrDefault(s => s.Id == Customer.CustomerGroup_FK).tbl_AutoSMS;
                }
                switch (SMSType)
                {
                    case "AddCustomer":
                        {

                            if (!admin.tbl_SMSSetting.AddCustomer && AutoSMS == null)
                            {
                                break;
                            }
                            SMSText = (AutoSMS != null) ? AutoSMS.AddCustomerTxt : admin.tbl_SMSSetting.AddCustomerTxt;
                            if (String.IsNullOrEmpty(SMSText))
                            {
                                break;
                            }
                            SMSText = SMSText.Replace("[(Name)]", Customer.Name)
                                .Replace("[(Family)]", Customer.Family)
                                .Replace("[(Code)]", Customer.Code).Trim();
                            SMSText = ReplaceCustomFieldsSMSText(SMSText, Customer.CustomerID);
                            SMSTextCount = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(SMSText.Length) / 50));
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
                            _context.tbl_SentSMS.Add(SentSMS);
                            _context.SaveChanges();

                            SMSPanel.SendGroup(Numbers, new List<string>() { SMSText });


                            CalculateSMS(SMSTextCount, admin);

                            break;
                        }
                    case "BuyCard":
                        {
                            if (!admin.tbl_SMSSetting.BuyCard && AutoSMS == null)
                            {
                                break;
                            }
                            SMSText = (AutoSMS != null) ? AutoSMS.BuyCardTxt : admin.tbl_SMSSetting.BuyCardTxt;
                            if (String.IsNullOrEmpty(SMSText))
                            {
                                break;
                            }
                            SMSText = SMSText.Replace("[(Name)]", Customer.Name)
                                .Replace("[(Family)]", Customer.Family)
                                .Replace("[(UserCredit)]", Customer.Price.ToString("n0"))
                                .Replace("[(InvoiceNumber)]", Buy.FactorNumber)
                                .Replace("[(Price)]", Buy.Cash.ToString("n0")).Trim();
                            SMSText = ReplaceCustomFieldsSMSText(SMSText, Customer.CustomerID);
                            SMSTextCount = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(SMSText.Length) / 50));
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
                            _context.tbl_SentSMS.Add(SentSMS);
                            _context.SaveChanges();

                            SMSPanel.SendGroup(Numbers, new List<string>() { SMSText });


                            CalculateSMS(SMSTextCount, admin);

                            break;
                        }
                    case "BuyCash":
                        {
                            if (!admin.tbl_SMSSetting.BuyCash && AutoSMS == null)
                            {
                                break;
                            }
                            SMSText = (AutoSMS != null) ? AutoSMS.BuyCashTxt : admin.tbl_SMSSetting.BuyCashTxt;
                            if (String.IsNullOrEmpty(SMSText))
                            {
                                break;
                            }
                            SMSText = SMSText.Replace("[(Name)]", Customer.Name)
                                    .Replace("[(Family)]", Customer.Family)
                                    .Replace("[(UserCredit)]", Customer.Price.ToString("n0"))
                                    .Replace("[(InvoiceNumber)]", Buy.FactorNumber)
                                    .Replace("[(Price)]", Buy.Cash.ToString("n0"))
                                    .Replace("[(SaveToCard)]", (Buy.Cash - Buy.ReceivedCash).ToString("n0")).Trim();
                            SMSText = ReplaceCustomFieldsSMSText(SMSText, Customer.CustomerID);
                            SMSTextCount = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(SMSText.Length) / 50));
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
                            _context.tbl_SentSMS.Add(SentSMS);
                            _context.SaveChanges();
                            SMSPanel.SendGroup(Numbers, new List<string>() { SMSText });


                            CalculateSMS(SMSTextCount, admin);

                            break;
                        }
                    case "BuyOnline":
                        {
                            if (!admin.tbl_SMSSetting.BuyCard && AutoSMS == null)
                            {
                                break;
                            }
                            SMSText = (AutoSMS != null) ? AutoSMS.BuyCardTxt : admin.tbl_SMSSetting.BuyCardTxt;
                            if (String.IsNullOrEmpty(SMSText))
                            {
                                break;
                            }
                            SMSText = SMSText.Replace("[(Name)]", Customer.Name)
                                .Replace("[(Family)]", Customer.Family)
                                .Replace("[(UserCredit)]", Customer.Price.ToString("n0"))
                                .Replace("[(InvoiceNumber)]", "")
                                .Replace("[(Price)]", Buy.Cash.ToString("n0")).Trim();
                            SMSText = ReplaceCustomFieldsSMSText(SMSText, Customer.CustomerID);
                            SMSTextCount = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(SMSText.Length) / 50));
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
                            _context.tbl_SentSMS.Add(SentSMS);
                            _context.SaveChanges();


                            SMSPanel.SendGroup(Numbers, new List<string>() { SMSText });


                            CalculateSMS(SMSTextCount, admin);

                            break;
                        }



                }


            }
        }
        public IQueryable<tbl_Customer> GetActiveCustomers(bool Descending = false)
        {
            IQueryable<tbl_Customer> Customers = _context.tbl_Customer.Where(w => w.Admin_FK == GetAdminId() && w.IsActive == true && w.GiftCart == false && w.Accepted == true);
            if (Descending)
            {
                Customers = Customers.OrderByDescending(o => o.CustomerID);
            }
            return Customers;
        }
        public IQueryable<tbl_CustomerGroup> GetCustomerGroups(bool Descending = false, int? RemoveGroup = null)
        {
            IQueryable<tbl_CustomerGroup> CustomerGroups = _context.tbl_CustomerGroup.Where(w => w.AdminId_FK == GetAdminId() && w.IsActive == true);
            if (Descending)
            {
                CustomerGroups = CustomerGroups.OrderByDescending(o => o.Id);
            }
            if (RemoveGroup != null)
            {
                CustomerGroups = CustomerGroups.Where(w => w.Id != RemoveGroup);
            }
            return CustomerGroups;
        }
        public IQueryable<tbl_CustomField> GetCustomFields()
        {
            IQueryable<tbl_CustomField> CustomFields = _context.tbl_CustomField.Where(w => w.IsActive == true && w.Admin_Fk == GetAdminId());

            return CustomFields;
        }
        public tbl_Customer FindCustomerByCode(string Code)
        {
            return _context.tbl_Customer.SingleOrDefault(s => s.Code == Code && s.Admin_FK == GetAdminId() && s.IsActive == true);
        }
        public tbl_Customer FindCustomerByMobile(string Mobile)
        {
            return _context.tbl_Customer.SingleOrDefault(s => s.Mobile == Mobile && s.Admin_FK == GetAdminId() && s.IsActive == true);
        }
        public bool SubMobileIsValid(string SubMobile)
        {
            return _context.tbl_Customer.Any(s => s.IsActive == true && s.Admin_FK == GetAdminId() && s.Mobile == SubMobile && s.Accepted == true);
        }
        public Dictionary<string, string> AddCustomerDataValidation(AddCustomerViewModel Customer)
        {

            var Errors = new Dictionary<string, string>();

            if (FindCustomerByCode(Customer.Code) != null)
            {
                Errors.Add("Code", "کد تکراری است");

            }
            if (FindCustomerByMobile(Customer.Mobile) != null)
            {
                Errors.Add("Mobile", "در سیستم موجود است");

            }
            if (!String.IsNullOrEmpty(Customer.SubMobile))
            {

                if (!SubMobileIsValid(Customer.SubMobile))
                {
                    Errors.Add("SubMobile", "شماره معتبر نیست میتوانید این قسمت را خالی بگذارید");


                }
            }
            return Errors;
        }
        public tbl_CustomerGroup FindCustomerGroupByName(string Name)
        {
            if (String.IsNullOrEmpty(Name))
            {
                return null;
            }
            return _context.tbl_CustomerGroup.SingleOrDefault(s => s.AdminId_FK == GetAdminId() && s.Name == Name && s.IsActive == true);
        }
        public tbl_Customer AddCustomer(AddCustomerViewModel Customer)
        {
            var admin = GetAdmin();
            var Group = FindCustomerGroupByName(Customer.CustomerGroup);
            tbl_Customer InsertCustomer = new tbl_Customer()
            {
                Birth = Customer.Birth,
                Code = Customer.Code,
                Admin_FK = admin.AdminID,
                CustomerGroup_FK = (Group == null) ? null : Group.Id,
                Date = DateTime.Now.ToString(),
                Email = Customer.Email,
                Family = Customer.Family,
                info = Customer.info,
                IsActive = true,
                Mobile = Customer.Mobile,
                Name = Customer.Name,
                Price = Customer.Price,
                Tell = Customer.Tell,
                time = DateTime.Now.TimeOfDay.ToString(),
                SubMobile = Customer.SubMobile,
                Accepted = true
            };
            _context.Add(InsertCustomer);
            _context.SaveChanges();
            var address = new tbl_Address()
            {
                City = Customer.City,
                State = Customer.State,
                Extra = Customer.Extra,
                CustomerID_FK = InsertCustomer.CustomerID
            };
            _context.Add(address);
            _context.SaveChanges();
            InsertCustomer.addressFk = address.AddressID;
            _context.SaveChanges();
            var FieldToCustomer = new List<tbl_FieldToCustomer>();

            if (Customer.CustomValues != null)
            {
                for (var i = 0; i < Customer.CustomValues.Count(); i++)
                {
                    if (Customer.CustomValues[i] != null)
                    {
                        FieldToCustomer.Add(new tbl_FieldToCustomer()
                        {
                            FieldValue = Customer.CustomValues[i],
                            CustomerFK = InsertCustomer.CustomerID,
                            CustomFieldFK = Customer.tbl_CustomField[i].Id
                        });
                    }
                }
                _context.AddRange(FieldToCustomer);
                _context.SaveChanges();
            }
            admin.CustomerLimit--;
            _context.SaveChanges();
            return InsertCustomer;
        }
        public IQueryable<tbl_Customer> FindCustomerById(int ID)
        {
            var Customer = _context.tbl_Customer.Where(s => s.Admin_FK == GetAdminId() && s.CustomerID == ID && s.IsActive == true);
            return Customer;
        }
        public tbl_Address FindCustomerAddress(int CustomerID)
        {
            var address = _context.tbl_Address.FirstOrDefault(s => s.CustomerID_FK == CustomerID);
            return address;
        }
        public AddCustomerViewModel FillEditCustomerModel(tbl_Customer Customer)
        {
            var address = FindCustomerAddress(Customer.CustomerID);
            var CustomFields = GetCustomFields().ToList();
            var CustomValues = new List<string>();
            foreach (var item in CustomFields)
            {
                var FieldToCustomer = _context.tbl_FieldToCustomer.SingleOrDefault(s => s.CustomerFK == Customer.CustomerID && s.CustomFieldFK == item.Id);
                if (FieldToCustomer == null)
                {
                    CustomValues.Add(null);
                }
                else
                {
                    CustomValues.Add(FieldToCustomer.FieldValue);

                }
            }
            var model = new AddCustomerViewModel()
            {
                Birth = Customer.Birth,
                Code = Customer.Code,
                Email = Customer.Email,
                Family = Customer.Family,
                info = Customer.info,
                IsActive = true,
                Mobile = Customer.Mobile,
                Name = Customer.Name,
                Tell = Customer.Tell,
                Price = Convert.ToInt64(Customer.Price),
                City = address.City,
                Extra = address.Extra,
                State = address.State,
                ListCustomerGroup = GetCustomerGroups().ToList(),
                CustomerGroup = (Customer.CustomerGroup_FK != null) ? Customer.tbl_CustomerGroup.Name : "",
                Id = Customer.CustomerID,
                SubMobile = Customer.SubMobile,
                tbl_CustomField = CustomFields,
                CustomValues = CustomValues



            };
            return model;
        }
        public Dictionary<string, string> EditCustomerDataValidation(AddCustomerViewModel CustomerVM, tbl_Customer Customer)
        {
            var Errors = new Dictionary<string, string>();
            if (CustomerVM.Code != Customer.Code && FindCustomerByCode(CustomerVM.Code) != null)
            {
                Errors.Add("Code", "کد تکراری است");
            }
            if (CustomerVM.Mobile != Customer.Mobile && FindCustomerByMobile(CustomerVM.Mobile) != null)
            {
                Errors.Add("Mobile", "در سیستم موجود است");
            }
            if (!String.IsNullOrEmpty(CustomerVM.SubMobile))
            {
                if (!SubMobileIsValid(CustomerVM.SubMobile))
                {
                    Errors.Add("SubMobile", "شماره معتبر نیست میتوانید این قسمت را خالی بگذارید");
                }
            }
            return Errors;
        }
        public void UpdateCustomer(AddCustomerViewModel CustomerVM, tbl_Customer Customer)
        {
            var address = FindCustomerAddress(Customer.CustomerID);
            var GroupVM = FindCustomerGroupByName(CustomerVM.CustomerGroup);
            Customer.Name = CustomerVM.Name;
            Customer.Family = CustomerVM.Family;
            Customer.Mobile = CustomerVM.Mobile;
            Customer.Birth = CustomerVM.Birth;
            Customer.Code = CustomerVM.Code;
            Customer.Tell = CustomerVM.Tell;
            Customer.Email = CustomerVM.Email;
            Customer.Price = Convert.ToDecimal(CustomerVM.Price);
            Customer.info = CustomerVM.info;
            Customer.CustomerGroup_FK = (GroupVM != null) ? GroupVM.Id : null;
            Customer.SubMobile = CustomerVM.SubMobile;
            Customer.Accepted = true;
            _context.Update(Customer);
            _context.SaveChanges();
            address.State = CustomerVM.State;
            address.City = CustomerVM.City;
            address.Extra = CustomerVM.Extra;
            _context.Update(address);
            _context.SaveChanges();
            var CustomFields = GetCustomFields().ToList();
            if (CustomerVM.CustomValues != null)
            {
                for (var i = 0; i < CustomerVM.CustomValues.Count(); i++)
                {
                    var DBRecord = _context.tbl_FieldToCustomer.SingleOrDefault(s => s.CustomerFK == Customer.CustomerID && s.CustomFieldFK == CustomFields[i].Id);
                    bool ExistRecord = DBRecord != null;
                    bool NotNullValue = CustomerVM.CustomValues[i] != null;
                    if (ExistRecord)
                    {
                        if (NotNullValue)
                        {
                            DBRecord.FieldValue = CustomerVM.CustomValues[i];
                        }
                        else
                        {
                            _context.Remove(DBRecord);
                        }
                    }
                    else
                    {
                        if (NotNullValue)
                        {
                            _context.Add(new tbl_FieldToCustomer()
                            {
                                CustomerFK = Customer.CustomerID,
                                CustomFieldFK = CustomerVM.tbl_CustomField[i].Id,
                                FieldValue = CustomerVM.CustomValues[i]
                            });
                        }
                    }
                    _context.SaveChanges();
                }
            }
        }
        public bool DeleteCustomer(int CustomerID)
        {
            var Customer = FindCustomerById(CustomerID).SingleOrDefault();
            if (Customer != null)
            {
                Customer.IsActive = false;
                Customer.CustomerGroup_FK = null;
                _context.SaveChanges();
                return true;
            }
            return false;
        }
        public List<tbl_AutoSMS> GetAutoSMSList()
        {
            return _context.tbl_AutoSMS.Where(w => w.IsActive == true && w.Admin_Fk == GetAdminId()).ToList();
        }
        public Dictionary<string, string> AddCustomerGroupValidation(AddCustomerGroupViewModel CustomerGroup)
        {
            var Errors = new Dictionary<string, string>();

            if (FindCustomerGroupByName(CustomerGroup.Name) != null)
            {
                Errors.Add("Name", "نام گروه تکراری است");
            }
            if (!String.IsNullOrEmpty(CustomerGroup.UpgradeGroup))
            {

                if (FindCustomerGroupByName(CustomerGroup.UpgradeGroup) == null)
                {
                    Errors.Add("UpgradeGroup", "نام گروه پیدا نشد میتوانید این بخش را خالی بگذارید");
                }
            }
            if (CustomerGroup.AutoSMS != "0")
            {
                if (FindAutoSMS(Convert.ToInt32(CustomerGroup.AutoSMS)) == null)
                {
                    Errors.Add("AutoSMS", "پیامک خودکار پیدا نشد میتوانید این بخش را خالی بگذارید");
                }
            }

            return Errors;
        }
        public tbl_AutoSMS FindAutoSMS(int ID)
        {
            return _context.tbl_AutoSMS.SingleOrDefault(s => s.IsActive == true && s.ID == ID && s.Admin_Fk == GetAdminId());
        }
        public void AddCustomerGroup(AddCustomerGroupViewModel CustomerGroup)
        {
            var UpgradeGroup = FindCustomerGroupByName(CustomerGroup.UpgradeGroup);
            var AutoSMS = FindAutoSMS(Convert.ToInt32(CustomerGroup.AutoSMS));
            var InsertGroup = new tbl_CustomerGroup()
            {
                AdminId_FK = GetAdminId(),
                UpgradeGroup = (UpgradeGroup != null) ? UpgradeGroup.Id : null,
                Name = CustomerGroup.Name,
                BuyPercent = CustomerGroup.BuyPercent,
                MaxBuyDey = CustomerGroup.MaxBuyDey,
                SubPercent = CustomerGroup.SubPercent,
                PriceToUpgrade = CustomerGroup.PriceToUpgrade,
                IsActive = true,
                Cycle = CustomerGroup.Cycle,
                AutoSMS_FK = (AutoSMS != null) ? AutoSMS.ID : null

            };
            _context.Add(InsertGroup);
            _context.SaveChanges();
        }
        public tbl_CustomerGroup FindCustomerGroup(int CustomerGroupID)
        {
            return _context.tbl_CustomerGroup.SingleOrDefault(s => s.Id == CustomerGroupID && s.AdminId_FK == GetAdminId() && s.IsActive == true);
        }
        public AddCustomerGroupViewModel FillEditCustomerGroupModel(tbl_CustomerGroup CustomerGroup)
        {
            var UpGroup = FindCustomerGroup(Convert.ToInt32(CustomerGroup.UpgradeGroup));

            var model = new AddCustomerGroupViewModel()
            {
                BuyPercent = CustomerGroup.BuyPercent,
                MaxBuyDey = CustomerGroup.MaxBuyDey,
                Name = CustomerGroup.Name,
                PriceToUpgrade = CustomerGroup.PriceToUpgrade,
                SubPercent = CustomerGroup.SubPercent,
                UpgradeGroup = (UpGroup != null) ? UpGroup.Name : "",
                ListCustomerGroup = GetCustomerGroups(RemoveGroup: CustomerGroup.Id).ToList(),
                Id = CustomerGroup.Id,
                Cycle = CustomerGroup.Cycle,
                AutoSMSList = GetAutoSMSList(),
                AutoSMS = (CustomerGroup.AutoSMS_FK != null) ? CustomerGroup.AutoSMS_FK.ToString() : "0"

            };
            return model;
        }
        public Dictionary<string, string> EditCustomerGroupDataValidation(AddCustomerGroupViewModel GroupVM, tbl_CustomerGroup CustomerGroup)
        {
            var Errors = new Dictionary<string, string>();
            if (CustomerGroup.Name != GroupVM.Name && FindCustomerGroupByName(GroupVM.Name) != null)
            {
                Errors.Add("Name", "نام تکراری است");
            }
            if (!String.IsNullOrEmpty(GroupVM.UpgradeGroup))
            {
                if (FindCustomerGroupByName(GroupVM.UpgradeGroup) == null)
                {
                    Errors.Add("UpgradeGroup", "نام گروه پیدا نشد میتوانید این بخش را خالی بگذارید");
                }
            }

            if (GroupVM.AutoSMS != "0")
            {

                if (FindAutoSMS(Convert.ToInt32(GroupVM.AutoSMS)) == null)
                {
                    Errors.Add("AutoSMS", "پیامک خودکار پیدا نشد میتوانید این بخش را خالی بگذارید");
                }
            }

            return Errors;

        }
        public void UpdateCustomerGroup(AddCustomerGroupViewModel GroupVM, tbl_CustomerGroup CustomerGroup)
        {
            var UpGroup = FindCustomerGroupByName(GroupVM.UpgradeGroup);
            if (UpGroup?.Id == CustomerGroup.Id)
            {
                UpGroup = null;
            }
            var AutoSMS = FindAutoSMS(Convert.ToInt32(GroupVM.AutoSMS));
            CustomerGroup.UpgradeGroup = (UpGroup != null) ? UpGroup.Id : null;
            CustomerGroup.Name = GroupVM.Name;
            CustomerGroup.BuyPercent = GroupVM.BuyPercent;
            CustomerGroup.MaxBuyDey = GroupVM.MaxBuyDey;
            CustomerGroup.SubPercent = GroupVM.SubPercent;
            CustomerGroup.PriceToUpgrade = GroupVM.PriceToUpgrade;
            CustomerGroup.Cycle = GroupVM.Cycle;
            CustomerGroup.AutoSMS_FK = (AutoSMS != null) ? AutoSMS.ID : null;
            _context.Update(CustomerGroup);
            _context.SaveChanges();
        }
        public IQueryable<tbl_Customer> GetCustomerGroupMembers(int CustomerGroupID)
        {
            return _context.tbl_Customer.Where(w => w.CustomerGroup_FK == CustomerGroupID);
        }
        public IQueryable<tbl_CustomerGroup> GetCustomerGroupsByUpgradeGroup(int UpgradeGroupID)
        {
            return _context.tbl_CustomerGroup.Where(w => w.UpgradeGroup == UpgradeGroupID);
        }
        public void DeleteCustomerGroup(int CustomerGroupID)
        {
            var customerGroup = FindCustomerGroup(CustomerGroupID);
            if (customerGroup == null)
            {
                return;
            }
            customerGroup.IsActive = false;
            _context.SaveChanges();
            var CheckInvitationSetting = _context.tbl_InvitationSetting.SingleOrDefault(s => s.CustomerGroup_Fk == CustomerGroupID);
            if (CheckInvitationSetting != null)
            {
                CheckInvitationSetting.CustomerGroup_Fk = null;
                _context.SaveChanges();
            }
            var GroupMember = GetCustomerGroupMembers(CustomerGroupID).ToList();
            foreach (var Item in GroupMember)
            {
                Item.CustomerGroup_FK = null;
                _context.SaveChanges();
            }
            var UpgradeGroup = GetCustomerGroupsByUpgradeGroup(CustomerGroupID).ToList();
            foreach (var Item in UpgradeGroup)
            {
                Item.UpgradeGroup = null;
                _context.SaveChanges();
            }
        }
        public List<tbl_Cashier> GetCashierList()
        {
            return _context.tbl_Cashier.Where(w => w.Admin_FK == GetAdminId() && w.IsActive == true).ToList();
        }
        public tbl_Cashier FindCashierByUserName(string UserName)
        {
            return _context.tbl_Cashier.SingleOrDefault(s => s.IsActive == true && s.Admin_FK == GetAdminId() && s.UserName == UserName);
        }
        public void AddCashier(CashierViewModel Cashier)
        {
            _context.Add(new tbl_Cashier()
            {
                Admin_FK = GetAdminId(),
                Family = Cashier.Family,
                IsActive = true,
                Name = Cashier.Name,
                UserName = Cashier.UserName,
                Pass = Cashier.Pass,
                Position = Cashier.Position,
                ToBuy = Cashier.ToBuy,
                ToReportCustomer = Cashier.ToReportCustomer,
                ToReportBuy = Cashier.ToReportBuy,
                ToProductGroup = Cashier.ToProductGroup,
                ToProduct = Cashier.ToProduct,
                ToCustomerGroup = Cashier.ToCustomerGroup,
                ToCustomer = Cashier.ToCustomer,
                ToCashier = Cashier.ToCashier,
                ToSMS = Cashier.ToSMS
            });
            _context.SaveChanges();
        }
        public tbl_Cashier FindCashierByID(int CashierID)
        {
            return _context.tbl_Cashier.SingleOrDefault(s => s.IsActive == true && s.CashierID == CashierID && s.Admin_FK == GetAdminId());
        }
        public CashierViewModel FillEditCashierModel(tbl_Cashier Cashier)
        {
            var model = new CashierViewModel()
            {
                Family = Cashier.Family,
                UserName = Cashier.UserName,
                Name = Cashier.Name,
                Pass = Cashier.Pass,
                Position = Cashier.Position,
                ToBuy = Cashier.ToBuy,
                ToCustomer = Cashier.ToCustomer,
                ToCustomerGroup = Cashier.ToCustomerGroup,
                ToProduct = Cashier.ToProduct,
                ToProductGroup = Cashier.ToProductGroup,
                ToReportBuy = Cashier.ToReportBuy,
                ToReportCustomer = Cashier.ToReportCustomer,
                ToSMS = Cashier.ToSMS,
                Id = Cashier.CashierID,
                ToCashier = Cashier.ToCashier
            };
            return model;
        }
        public bool CashierUserNameValidation(int CashierID, string UserName)
        {
            return _context.tbl_Cashier.Any(a => a.IsActive == true && a.Admin_FK == GetAdminId() && a.CashierID != CashierID && a.UserName == UserName);
        }
        public void UpdateCashier(int CashierID, CashierViewModel CashierVM)
        {
            var UpdateCahier = FindCashierByID(CashierID);
            UpdateCahier.Family = CashierVM.Family;
            UpdateCahier.Name = CashierVM.Name;
            UpdateCahier.UserName = CashierVM.UserName;
            UpdateCahier.Pass = CashierVM.Pass;
            UpdateCahier.Position = CashierVM.Position;
            UpdateCahier.UserName = CashierVM.UserName;
            UpdateCahier.ToBuy = CashierVM.ToBuy;
            UpdateCahier.ToCustomer = CashierVM.ToCustomer;
            UpdateCahier.ToCustomerGroup = CashierVM.ToCustomerGroup;
            UpdateCahier.ToProduct = CashierVM.ToProduct;
            UpdateCahier.ToProductGroup = CashierVM.ToProductGroup;
            UpdateCahier.ToReportBuy = CashierVM.ToReportBuy;
            UpdateCahier.ToReportCustomer = CashierVM.ToReportCustomer;
            UpdateCahier.ToCashier = CashierVM.ToCashier;
            UpdateCahier.ToSMS = CashierVM.ToSMS;
            _context.SaveChanges();
        }
        public void DeleteCashier(int CashierID)
        {
            var Cashier = FindCashierByID(CashierID);
            Cashier.IsActive = false;
            _context.SaveChanges();
        }
        public IQueryable<tbl_Product> GetProducts(bool Descending = false)
        {
            var Products = _context.tbl_Product.Where(w => w.IsActive == true && w.Admin_Fk == GetAdminId());
            if (Descending)
            {
                Products = Products.OrderByDescending(o => o.ProductID);
            }
            return Products;
        }
        public IQueryable<tbl_ProductGroup> GetProductGroups()
        {
            return _context.tbl_ProductGroup.Where(w => w.Admin_FK == GetAdminId() && w.IsActive == true);
        }
        public IQueryable<tbl_SMSReminder> GetSMSReminders()
        {
            return _context.tbl_SMSReminder.Where(w => w.IsActive == true && w.Admin_FK == GetAdminId());
        }
        public tbl_Product FindProductByName(string Name)
        {
            return _context.tbl_Product.SingleOrDefault(s => s.Name == Name && s.Admin_Fk == GetAdminId() && s.IsActive == true);
        }
        public tbl_Product FindProductByCode(string Code)
        {
            return _context.tbl_Product.SingleOrDefault(s => s.Code == Code && s.Admin_Fk == GetAdminId() && s.IsActive == true);
        }
        public tbl_SMSReminder FindSMSReminder(int SMSReminderID)
        {
            return _context.tbl_SMSReminder.SingleOrDefault(s => s.ID == SMSReminderID && s.Admin_FK == GetAdminId() && s.IsActive == true);
        }
        public tbl_ProductGroup FindProductGroupByName(string GroupName)
        {
            return _context.tbl_ProductGroup.SingleOrDefault(s => s.Admin_FK == GetAdminId() && s.Name == GroupName && s.IsActive == true);
        }
        private Dictionary<string,string> ProductDataValidation(ProductViewModel Product)
        {
            var Errors = new Dictionary<string, string>();
            if (Product.SMSReminderID != "none" && Product.SMSReminderID != "UseGroup")
            {
                var CheckSMSReminder = FindSMSReminder(Convert.ToInt32(Product.SMSReminderID));
                if (CheckSMSReminder == null)
                {
                    Errors.Add("SMSReminderID", "پیامک یادآوری پیدا نشد");
                }
            }
            if (!String.IsNullOrEmpty(Product.ProductGroup))
            {

                var ProductGroup = FindProductGroupByName(Product.ProductGroup);
                if (ProductGroup == null)
                {
                    Errors.Add("ProductGroup", "گروه محصولات پیدا نشد");
                }

            }
            if (Product.Poster != null)
            {
                var format = Product.Poster.ContentType;
                if (format != "image/jpeg")
                {
                    Errors.Add("Poster", "فقط پسوند jpg");
                }
                var FileSize = Convert.ToDouble(Product.Poster.Length) / 1024 / 1024;
                if (FileSize > 0.488)
                {
                    Errors.Add("Poster", "حجم فایل نباید بیشتر از 500 kb باشد");
                }
            }
            return Errors;
        }
        public Dictionary<string, string> AddProductDataValidation(ProductViewModel Product)
        {
            var Errors = new Dictionary<string, string>();

            var CheckName = FindProductByName(Product.Name);
            if (CheckName != null)
            {
                Errors.Add("Name", "نام محصول تکراری است");
            }
            var CheckCode = FindProductByCode(Product.Code);
            if (CheckCode != null)
            {
                Errors.Add("Code", "کد محصول تکراری است");
            }
            var DataValidation = ProductDataValidation(Product);
            if (DataValidation.Count() > 0)
            {
                foreach (var err in DataValidation)
                {
                    Errors.Add(err.Key, err.Value);
                }
            }



            return Errors;
        }
        public void AddProduct(ProductViewModel Product)
        {
            var SMSReminder = FindSMSReminder((Product.SMSReminderID != "none" && Product.SMSReminderID != "UseGroup")?Convert.ToInt32(Product.SMSReminderID):0);
            var ProductGroup = FindProductGroupByName(Product.ProductGroup);
            string fileName = null;
            if (Product.Poster != null)
            {
                fileName = Guid.NewGuid().ToString();
                var filePath = Path.Combine(
                   Directory.GetCurrentDirectory(), "wwwroot/Images/ProductImage",
                   fileName + ".jpg");

                using (var stream = System.IO.File.Create(filePath))
                {
                    Product.Poster.CopyTo(stream);
                }
            }
            var InsertProduct = new tbl_Product()
            {
                Code = Product.Code,
                IsActive = true,
                Name = Product.Name,
                PercentOff = Product.PercentOff,
                Price = Product.Price,
                Admin_Fk = GetAdminId(),
                GroupId = (ProductGroup != null) ? ProductGroup.ProductGroupID : null,
                BuyOnline = Product.BuyOnline,
                BuyOnlineCount = Product.BuyOnlineCount,
                ImageName = fileName,
                Description = Product.Description,
                Reserve = Product.Reserve,
                ReserveCount = Product.ReserveCount,
                SMSReminder_FK = (SMSReminder != null) ? SMSReminder.ID : null

            };
            if (SMSReminder == null)
            {
                if (Product.SMSReminderID == "UseGroup")
                {
                    InsertProduct.UseGroupSMSReminder = true;
                }
            }
            _context.Add(InsertProduct);
            _context.SaveChanges();
        }
        public IQueryable<tbl_Product> FindProduct(int ProductID)
        {
            return _context.tbl_Product.Where(s => s.ProductID == ProductID && s.IsActive == true && s.Admin_Fk == GetAdminId());
        }
        public tbl_ProductGroup FindProductGroup(int GroupID)
        {
            return _context.tbl_ProductGroup.SingleOrDefault(s => s.ProductGroupID == GroupID && s.IsActive == true&&s.Admin_FK==GetAdminId());
        }
        public ProductViewModel FillEditProductModel(tbl_Product Product)
        {
            var AdminId = GetAdminId();
            var ProductGroup = FindProductGroup(Convert.ToInt32(Product.GroupId));
            
            string SMSReminderValue = (Product.UseGroupSMSReminder) ? "UseGroup" : "none";
            if (Product.SMSReminder_FK != null)
            {
                SMSReminderValue = Product.SMSReminder_FK.ToString();
            }
            var model = new ProductViewModel()
            {
                Code = Product.Code,
                Name = Product.Name,
                PercentOff = Product.PercentOff,
                Price = Convert.ToInt32(Product.Price),
                ProductGroup = (ProductGroup==null)?"": ProductGroup.Name,
                ListProductGroupName = GetProductGroups().ToList(),
                BuyOnline = Product.BuyOnline,
                BuyOnlineCount = Product.BuyOnlineCount,
                ImageName = Product.ImageName,
                Description = Product.Description,
                Reserve = Product.Reserve,
                ReserveCount = Product.ReserveCount,
                tbl_SMSReminder = GetSMSReminders().ToList(),
                SMSReminderID = SMSReminderValue
            };
            return model;
        }
        public Dictionary<string, string> EditProductDataValidation(ProductViewModel ProductVM,tbl_Product Product)
        {
            var Errors = new Dictionary<string, string>();
            if (ProductVM.Name!=Product.Name && FindProductByName(ProductVM.Name)!=null)
            {
                Errors.Add("Name", "نام محصول تکراری است");
            }
            if (ProductVM.Code!=Product.Code&& FindProductByCode(ProductVM.Code)!=null)
            {
                Errors.Add("Code", "کد محصول تکراری است");
            }

            var DataValidation = ProductDataValidation(ProductVM);
            if (DataValidation.Count() > 0)
            {
                foreach (var err in DataValidation)
                {
                    Errors.Add(err.Key, err.Value);
                }
            }
            return Errors;
        }
        public void UpdateProduct(ProductViewModel ProductVM, tbl_Product Product)
        {
            string fileName = Product.ImageName;
            if (ProductVM.Poster != null)
            {
               
                if (!String.IsNullOrEmpty(Product.ImageName))
                {
                    fileName = Product.ImageName;
                    var filePath = Path.Combine(
                       Directory.GetCurrentDirectory(), "wwwroot/Images/ProductImage",
                       fileName + ".jpg");

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        ProductVM.Poster.CopyTo(stream);
                    }
                }
                else
                {
                    fileName = Guid.NewGuid().ToString();
                    var filePath = Path.Combine(
                       Directory.GetCurrentDirectory(), "wwwroot/Images/ProductImage",
                       fileName + ".jpg");

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        ProductVM.Poster.CopyTo(stream);
                    }
                }

            }
            var SMSReminder = FindSMSReminder((ProductVM.SMSReminderID != "none" && ProductVM.SMSReminderID != "UseGroup")?Convert.ToInt32(ProductVM.SMSReminderID):0);
            var ProductGroup = FindProductGroupByName(ProductVM.ProductGroup);
            
            Product.SMSReminder_FK = (SMSReminder != null) ? SMSReminder.ID : null;
            Product.Price = ProductVM.Price;
            Product.PercentOff = ProductVM.PercentOff;
            Product.Name = ProductVM.Name;
            Product.Code = ProductVM.Code;
            Product.GroupId = (ProductGroup!=null)? ProductGroup.ProductGroupID:null;
            Product.Reserve = ProductVM.Reserve;
            Product.ReserveCount = ProductVM.ReserveCount;
            Product.BuyOnline = ProductVM.BuyOnline;
            Product.BuyOnlineCount = ProductVM.BuyOnlineCount;
            Product.Description = ProductVM.Description;
            Product.ImageName = fileName;

            if (SMSReminder == null)
            {
                if (ProductVM.SMSReminderID == "UseGroup")
                {
                    Product.UseGroupSMSReminder = true;
                }
                else
                {
                    Product.UseGroupSMSReminder = false;
                }
            }

            _context.SaveChanges();
        }
        public bool DeleteProduct(int ProductID)
        {
            var Product = FindProduct(ProductID).SingleOrDefault();
            if (Product != null)
            {
                Product.IsActive = false;
                _context.SaveChanges();
                return true;
            }
            return false;
        }
        public Dictionary<string,string> AddProductGroup(ProductGroupViewModel ProductGroup)
        {
            var Errors = new Dictionary<string, string>();
            tbl_SMSReminder CheckSMSReminder = null;
            if (ProductGroup.SMSReminderID != "none")
            {
                CheckSMSReminder = FindSMSReminder(Convert.ToInt32(ProductGroup.SMSReminderID));
                if (CheckSMSReminder == null)
                {
                    Errors.Add("SMSReminderID", "پیامک یادآوری پیدا نشد");
                }
            }
            if (Errors.Count()>0)
            {
                return Errors;
            }
            var InsertGroup = new tbl_ProductGroup()
            {
                Admin_FK = GetAdminId(),
                Date = ProductGroup.Date,
                IsActive = true,
                Name = ProductGroup.Name,
                PercentOff = ProductGroup.PercentOff,
                DateActive = true,
                SMSReminder_FK = (CheckSMSReminder != null) ? CheckSMSReminder.ID : null

            };
            _context.Add(InsertGroup);
            _context.SaveChanges();
            return Errors;
        }
        public ProductGroupViewModel FillEditProductGroupModel(int GroupID)
        {
            var productGroup = FindProductGroup(GroupID);
            if (productGroup==null)
            {
                return null;
            }
            var model = new ProductGroupViewModel()
            {
                Id = GroupID,
                Date = productGroup.Date,
                Name = productGroup.Name,
                PercentOff = productGroup.PercentOff,
                tbl_SMSReminder = GetSMSReminders().ToList(),
                SMSReminderID = (productGroup.SMSReminder_FK == null) ? "none" : productGroup.SMSReminder_FK.ToString()
            };

            return model;
        }
        public Dictionary<string, string> UpdateProductGroup(ProductGroupViewModel ProductGroupVM,tbl_ProductGroup ProductGroup)
        {
            var Errors = new Dictionary<string, string>();
            tbl_SMSReminder CheckSMSReminder = null;
            if (ProductGroupVM.SMSReminderID != "none")
            {
                CheckSMSReminder = FindSMSReminder(Convert.ToInt32(ProductGroupVM.SMSReminderID));
                if (CheckSMSReminder == null)
                {
                    Errors.Add("SMSReminderID", "پیامک یادآوری پیدا نشد");
                }
            }
            if (Errors.Count()>0)
            {
                return Errors;
            }

            ProductGroup.Date = ProductGroupVM.Date;
            ProductGroup.Name = ProductGroupVM.Name;
            ProductGroup.PercentOff = ProductGroupVM.PercentOff;
            ProductGroup.DateActive = true;
            ProductGroup.SMSReminder_FK = (CheckSMSReminder != null) ? CheckSMSReminder.ID : null;

            _context.SaveChanges();
            return Errors;
        }
        public IQueryable<tbl_Product> GetProductGroupProducts(int GroupID)
        {
            return _context.tbl_Product.Where(w => w.GroupId == GroupID);
        }
        public void DeleteProductGroup(int GroupID)
        {
            var productGroup = FindProductGroup(GroupID);
            if (productGroup == null)
            {
                return;
            }
            productGroup.IsActive = false;
            _context.SaveChanges();
            var GroupMember = GetProductGroupProducts(GroupID).ToList();
            foreach (var Item in GroupMember)
            {
                Item.GroupId = null;
                _context.SaveChanges();
            }
        }
        public IQueryable<tbl_Product> SearchProductByName(string ProductName)
        {
            return GetProducts().Where(w => w.Name.Contains(ProductName));
        }
        public IQueryable<tbl_Buy> BuyCustomerReport(string search, string Export, string CustomerName, string CashierName, int MinCash, int MaxCash, string FactorNumber, string DisableDiscount, string SaveProductOffToCard, string UseCredit, string GiftCard, string Status, string BuyType)
        {
            
            var BuyReport = _context.tbl_Buy.Where(w => w.Admin_FK == GetAdminId());
            if (!String.IsNullOrEmpty(search) || !String.IsNullOrEmpty(Export))
            {
                if (!String.IsNullOrEmpty(FactorNumber))
                {
                    BuyReport = BuyReport.Where(w => w.FactorNumber == FactorNumber);
                }
                if (Status != "0")
                {
                    if (Status == "1")
                    {
                        BuyReport = BuyReport.Where(w => w.IsActive == true);
                    }
                    else
                    {
                        BuyReport = BuyReport.Where(w => w.IsActive == false);
                    }
                }
                if (UseCredit != "0")
                {
                    if (UseCredit == "1")
                    {
                        BuyReport = BuyReport.Where(w => w.UseCredit == true);
                    }
                    else
                    {
                        BuyReport = BuyReport.Where(w => w.UseCredit == false);
                    }
                }
                if (GiftCard != "0")
                {
                    if (GiftCard == "1")
                    {
                        BuyReport = BuyReport.Where(w => w.tbl_Customer.GiftCart == true);
                    }
                    else
                    {
                        BuyReport = BuyReport.Where(w => w.tbl_Customer.GiftCart == false);
                    }
                }
                if (DisableDiscount != "0")
                {
                    if (DisableDiscount == "1")
                    {
                        BuyReport = BuyReport.Where(w => w.DisableDiscount == true);
                    }
                    else
                    {
                        BuyReport = BuyReport.Where(w => w.DisableDiscount == false);
                    }
                }
                if (SaveProductOffToCard != "0")
                {
                    if (SaveProductOffToCard == "1")
                    {
                        BuyReport = BuyReport.Where(w => w.SaveProductOffToCard == true);
                    }
                    else
                    {
                        BuyReport = BuyReport.Where(w => w.SaveProductOffToCard == false);
                    }
                }
                if (BuyType != "0")
                {
                    if (BuyType == "1")
                    {
                        BuyReport = BuyReport.Where(w => w.BuybyCustomer == true);
                    }
                    else
                    {
                        BuyReport = BuyReport.Where(w => w.BuybyCustomer == false);
                    }
                }
                if (MinCash != 0)
                {
                    BuyReport = BuyReport.Where(w => w.Cash >= MinCash);
                }
                if (MaxCash != 0)
                {
                    BuyReport = BuyReport.Where(w => w.Cash <= MaxCash);
                }
                if (!String.IsNullOrEmpty(CustomerName))
                {
                    BuyReport = BuyReport.Where(w => w.tbl_Customer.Name.Contains(CustomerName) || w.tbl_Customer.Family.Contains(CustomerName) || (w.tbl_Customer.Name + " " + w.tbl_Customer.Family).Contains(CustomerName));
                }
                if (!String.IsNullOrEmpty(CashierName))
                {
                    if (CashierName== "ادمین")
                    {
                        BuyReport = BuyReport.Where(w => w.CashierId ==null);
                    }
                    else
                    {
                        BuyReport = BuyReport.Where(w => w.tbl_Cashier.Name.Contains(CashierName) || w.tbl_Cashier.Family.Contains(CashierName) || (w.tbl_Cashier.Name + " " + w.tbl_Cashier.Family).Contains(CashierName));
                    }
                    
                }
            }
            
            
            

            return BuyReport;
        }
        public List<tbl_Buy> BuyCustomerReportDateFilter(string FromDate, string ToDate, List<tbl_Buy> BuyList)
        {
            if (!String.IsNullOrEmpty(ToDate) && !String.IsNullOrEmpty(FromDate)&& CheckItems.CheckPersianDate(FromDate) && CheckItems.CheckPersianDate(ToDate))
            {
                var SplitFrom = FromDate.Split("/");
                var SplitTo = ToDate.Split("/");
                var pe = new PersianCalendar();
                foreach (var Item in BuyList.ToList())
                {

                    DateTime MinDate = new DateTime(Convert.ToInt32(SplitFrom[0]), Convert.ToInt32(SplitFrom[1]), Convert.ToInt32(SplitFrom[2]), pe);
                    var compareMin = DateTime.Compare(DateTime.Parse(Item.Date), MinDate);
                    DateTime MaxDate = new DateTime(Convert.ToInt32(SplitTo[0]), Convert.ToInt32(SplitTo[1]), Convert.ToInt32(SplitTo[2]), pe);
                    var compareMax = DateTime.Compare(DateTime.Parse(Item.Date), MaxDate);
                    if ((compareMin != 1 && compareMin != 0) || (compareMax != -1 && compareMax != 0))
                    {
                        BuyList.Remove(Item);
                    }
                }

            }
            return BuyList;
        }
        public Byte[] GetBuyReportExcel(List<tbl_Buy> BuyList)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add(sheetName: "ReportBuy");
                int currentRow = 1;

                worksheet.Cell(currentRow, column: 1).Value = "نام مشتری";
                worksheet.Cell(currentRow, column: 2).Value = "کد کاربری مشتری";
                worksheet.Cell(currentRow, column: 3).Value = "گروه مشتری";
                worksheet.Cell(currentRow, column: 4).Value = "نام اپراتور ویرایش کننده";
                worksheet.Cell(currentRow, column: 5).Value = "نام اپراتور";
                worksheet.Cell(currentRow, column: 6).Value = "مبلغ خرید";
                worksheet.Cell(currentRow, column: 7).Value = "مبلغ ذخیره در کارت";
                worksheet.Cell(currentRow, column: 8).Value = "پورسانت معرف";
                worksheet.Cell(currentRow, column: 9).Value = "مبلغ دریافتی";
                worksheet.Cell(currentRow, column: 10).Value = "استفاده از اعتبار";
                worksheet.Cell(currentRow, column: 11).Value = "شماره فاکتور";
                worksheet.Cell(currentRow, column: 12).Value = "تاریخ";
                worksheet.Cell(currentRow, column: 13).Value = "کارت هدیه";
                worksheet.Cell(currentRow, column: 14).Value = "وضعیت خرید";
                worksheet.Cell(currentRow, column: 15).Value = "ذخیره تخفیف محصول در کارت";
                worksheet.Cell(currentRow, column: 16).Value = "صرف نظر از تخفیف";
                worksheet.Cell(currentRow, column: 17).Value = "خرید آنلاین";


                foreach (var buy in BuyList)
                {
                    string CashierAdd = "";

                    if (buy.CashierId != null)
                    {
                        CashierAdd = buy.tbl_Cashier.Name;
                    }
                    else
                    {
                        CashierAdd = buy.tbl_admin.Name;
                    }
                    currentRow++;
                    worksheet.Cell(currentRow, column: 1).Value = buy.tbl_Customer.Name + " " + buy.tbl_Customer.Family;
                    worksheet.Cell(currentRow, column: 2).SetValue<string>(buy.tbl_Customer.Code);
                    worksheet.Cell(currentRow, column: 3).Value = (buy.CustomerGroupId != null) ? buy.CustomerGroupName : "";
                    worksheet.Cell(currentRow, column: 4).Value = buy.CashierEdit;
                    worksheet.Cell(currentRow, column: 5).Value = CashierAdd;
                    worksheet.Cell(currentRow, column: 6).Value = buy.Cash.ToString("n0");
                    if (buy.UseCredit)
                    {
                        worksheet.Cell(currentRow, column: 7).Value = "0";
                        worksheet.Cell(currentRow, column: 8).Value = "0";
                        worksheet.Cell(currentRow, column: 9).Value = buy.ReceivedCash.ToString("n0");
                        worksheet.Cell(currentRow, column: 10).Value = "بله";


                    }
                    else
                    {
                        worksheet.Cell(currentRow, column: 7).Value = (buy.Cash - buy.ReceivedCash).ToString("n0");
                        worksheet.Cell(currentRow, column: 8).Value = buy.SubPrice;
                        worksheet.Cell(currentRow, column: 9).Value = buy.Cash.ToString("n0");
                        worksheet.Cell(currentRow, column: 10).Value = "خیر";


                    }
                    worksheet.Cell(currentRow, column: 11).Value = buy.FactorNumber;
                    worksheet.Cell(currentRow, column: 12).Value = buy.Date+" "+ buy.time;
                    worksheet.Cell(currentRow, column: 13).Value = (buy.tbl_Customer.GiftCart) ? "بله" : "خیر";
                    worksheet.Cell(currentRow, column: 14).Value = (buy.IsActive) ? "فعال" : "حذف شده";
                    worksheet.Cell(currentRow, column: 15).Value = (buy.SaveProductOffToCard) ? "بله" : "خیر";
                    worksheet.Cell(currentRow, column: 16).Value = (buy.DisableDiscount) ? "بله" : "خیر";
                    worksheet.Cell(currentRow, column: 17).Value = (buy.BuybyCustomer) ? "بله" : "خیر";


                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    return content;
                }
            }
        }
        public bool DeleteBuy(int ID)
        {
            var buy = _context.tbl_Buy.Include(i => i.tbl_CustomerGroup).Include(u => u.tbl_ProductToBuy).SingleOrDefault(s => s.IsActive == true && s.Admin_FK == GetAdminId() && s.CashID == ID);
            if (buy == null)
            {
                return false;
            }
            buy.IsActive = false;
            _context.SaveChanges();
            var Customer = _context.tbl_Customer.Include(i => i.tbl_CustomerGroup).SingleOrDefault(s => s.CustomerID == buy.CustomerID_FK);
            if (!buy.UseCredit)
            {
                Customer.Price -= buy.Cash - buy.ReceivedCash;
                _context.SaveChanges();
                if (buy.CustomerGroupId != null)
                {
                    if (buy.SubPrice != 0 && buy.SubId != null)
                    {
                        var Sub = _context.tbl_Customer.SingleOrDefault(s => s.CustomerID == buy.SubId);
                        if (Sub != null)
                        {
                            Sub.Price -= buy.SubPrice;
                            _context.SaveChanges();
                        }
                    }
                    if (Customer.CustomerGroup_FK != null)
                    {
                        if (buy.tbl_CustomerGroup.UpgradeGroup != null && buy.tbl_CustomerGroup.UpgradeGroup == Customer.CustomerGroup_FK)
                        {


                            var AllBuy = _context.tbl_Buy.Where(s => s.CustomerID_FK == ID && s.CustomerGroupId == Customer.CustomerGroup_FK && s.IsActive == true && s.UseCredit == false).ToList();
                            if (Customer.tbl_CustomerGroup.Cycle != 0)
                            {
                                foreach (var Items in AllBuy.ToList())
                                {
                                    if (DateTime.Parse(Items.Date) < DateTime.Now.AddDays(-Customer.tbl_CustomerGroup.Cycle))
                                    {
                                        AllBuy.Remove(Items);
                                    }
                                }
                            }
                            if (AllBuy.Sum(s => s.Cash) < Customer.tbl_CustomerGroup.PriceToUpgrade)
                            {

                                if (buy.tbl_CustomerGroup.IsActive)
                                {
                                    Customer.CustomerGroup_FK = buy.CustomerGroupId;
                                    _context.SaveChanges();

                                }
                            }




                        }
                    }
                }
            }
            else
            {
                Customer.Price += buy.Cash - buy.ReceivedCash;
                _context.SaveChanges();
            }
            foreach (var Item in buy.tbl_ProductToBuy)
            {

                var SendSMSReminder = _context.tbl_SendSMSReminder.SingleOrDefault(s => s.IsActive == true && s.Product_FK == Item.ProductId && s.Customer_FK == Customer.CustomerID && s.Buy_FK == buy.CashID);
                if (SendSMSReminder != null)
                {

                    SendSMSReminder.IsActive = false;
                    _context.SaveChanges();
                }
            }
            return true;
        }
        public IQueryable<tbl_Customer> GetGiftCards()
        {
            return _context.tbl_Customer.Where(w => w.IsActive == true && w.GiftCart == true && w.Admin_FK == GetAdminId() && w.Accepted == true);
        }
        public void AddGiftCard(AddGiftCardViewModel GiftCart)
        {
            _context.Add(new tbl_Customer()
            {
                Name = GiftCart.Name,
                Family = GiftCart.Family,
                GiftCart = true,
                ExpiryDate = GiftCart.ExpiryDate,
                Date = DateTime.Now.TimeOfDay.ToString(),
                Price = GiftCart.Price,
                IsActive = true,
                Code = GiftCart.Code,
                Admin_FK = GetAdminId(),
                Accepted = true
            });
            _context.SaveChanges();
        }
        public tbl_Customer FindGiftCard(int ID)
        {
            return _context.tbl_Customer.SingleOrDefault(s => s.GiftCart == true && s.IsActive == true && s.CustomerID == ID && s.Accepted == true&&s.Admin_FK==GetAdminId());
        }
        public void UpdateGiftCard(AddGiftCardViewModel Model,tbl_Customer GiftCard)
        {
            GiftCard.Code = Model.Code;
            GiftCard.ExpiryDate = Model.ExpiryDate;
            GiftCard.Family = Model.Family;
            GiftCard.Name = Model.Name;
            GiftCard.Price = Convert.ToInt32(Model.Price);
            _context.SaveChanges();
        }
        public void DeleteGiftCard(int ID)
        {
            var GiftCard = FindGiftCard(ID);
            if (GiftCard != null)
            {
                GiftCard.IsActive = false;
                _context.SaveChanges();
            }
            
        }
        public IQueryable<tbl_ContactMethod> GetContactMethods()
        {
            return _context.tbl_ContactMethod.Where(w=> w.IsActive==true);
        }
        public bool CheckContactMethodExist(int ID)
        {
            return (_context.tbl_ContactMethod.FirstOrDefault(f => f.ID == ID) == null) ? false : true;
        }
        public bool AddTicket(ContactSupportViewModel Model)
        {
            if (!CheckContactMethodExist(Model.ContactMethod))
            {
                return false;
            }

            var SupportTicket = new tbl_SupportTicket()
            {
                Admin_FK = GetAdminId(),
                ContactMethod_FK= Model.ContactMethod,
                Date=DateTime.Now,
                Description=Model.Description,
                Title=Model.Title
            };
            _context.Add(SupportTicket);
            _context.SaveChanges();
            return true;
        }
        public string GetSMSItemsString()
        {
            string Items = "";
            var CustomFields = GetCustomFields();
            foreach (var CustomField in CustomFields)
            {
                Items+= "<span class='label label-info mb-1' code='[(" + CustomField.Id + ")]'>"+ CustomField.FieldName + "</span>\n";
            }
            return Items;
        }
        public string ReplaceCustomFieldsSMSText(string SMSText,int CustomerID)
        {
            var CustomFields = GetCustomFields().ToList();
            foreach (var CustomField in CustomFields)
            {
                string ID = "[(" + CustomField.Id + ")]";
                if (SMSText.IndexOf(ID) !=-1)
                {
                    var FieldToCustomer = _context.tbl_FieldToCustomer.SingleOrDefault(s=> s.CustomerFK==CustomerID&&s.CustomFieldFK== CustomField.Id);
                    SMSText = SMSText.Replace(ID,(FieldToCustomer!=null)? FieldToCustomer.FieldValue:"");
                }
            }
            return SMSText;
        }
        public tbl_CustomField FindCustomField(int ID)
        {
            return _context.tbl_CustomField.SingleOrDefault(s=> s.Id==ID&&s.Admin_Fk==GetAdminId());
        }
        public bool CheckBuyFactorNumber(string FactorNumber)
        {
            return _context.tbl_Buy.Any(s => s.FactorNumber == FactorNumber && s.IsActive == true);
        }
    }
}
