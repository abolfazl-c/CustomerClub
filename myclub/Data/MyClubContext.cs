using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using myClub.Models;
using myclub.Models;

namespace myclub.Data
{
    public class MyClubContext : DbContext
    {
        public MyClubContext(DbContextOptions<MyClubContext> options) : base(options)
        {

        }
        public DbSet<tbl_admin> tbl_admin { get; set; }
        public DbSet<tbl_Customer> tbl_Customer { get; set; }
        public DbSet<tbl_Images> tbl_Images { get; set; }
        public DbSet<tbl_Address> tbl_Address { get; set; }
        public DbSet<tbl_CustomerGroup> tbl_CustomerGroup { get; set; }
        public DbSet<tbl_Cashier> tbl_Cashier { get; set; }
        public DbSet<tbl_Buy> tbl_Buy { get; set; }
        public DbSet<tbl_Product> tbl_Product { get; set; }
        public DbSet<tbl_ProductGroup> tbl_ProductGroup { get; set; }
        public DbSet<tbl_ProductToBuy> tbl_ProductToBuy { get; set; }
        public DbSet<tbl_SendSmsCode> tbl_SendSmsCode { get; set; }
        public DbSet<tbl_SMSSetting> tbl_SMSSetting { get; set; }
        public DbSet<tbl_SentSMS> tbl_SentSMS { get; set; }
        public DbSet<tbl_SentSMSToCustomer> tbl_SentSMSToCustomer { get; set; }
        public DbSet<tbl_CustomField> tbl_CustomField { get; set; }
        public DbSet<tbl_FieldToCustomer> tbl_FieldToCustomer { get; set; }
        public DbSet<tbl_Notifications> tbl_Notifications { get; set; }
        public DbSet<tbl_NotificationsToCustomer> tbl_NotificationsToCustomer { get; set; }
        public DbSet<tbl_AccountRenewal> tbl_AccountRenewal { get; set; }
        public DbSet<tbl_AdminDiscountCode> tbl_AdminDiscountCode { get; set; }
        public DbSet<tbl_CustomerStorageSetting> tbl_CustomerStorageSetting { get; set; }
        public DbSet<tbl_InvitationSetting> tbl_InvitationSetting { get; set; }
        public DbSet<tbl_CustomerBuyOnline> tbl_CustomerBuyOnline { get; set; }
        public DbSet<tbl_SMSReminder> tbl_SMSReminder { get; set; }
        public DbSet<tbl_SendSMSReminder> tbl_SendSMSReminder { get; set; }
        public DbSet<tbl_RequestBuy> tbl_RequestBuy { get; set; }
        public DbSet<tbl_AutoSMS> tbl_AutoSMS { get; set; }
        public DbSet<tbl_price> tbl_price { get; set; }
        public DbSet<tbl_SupportTicket> tbl_SupportTicket { get; set; }
        public DbSet<tbl_ContactMethod> tbl_ContactMethod { get; set; }
        public DbSet<tbl_BigAdmin> tbl_BigAdmin { get; set; }
        public DbSet<tbl_AdminCode> tbl_AdminCode { get; set; }

    }
}
