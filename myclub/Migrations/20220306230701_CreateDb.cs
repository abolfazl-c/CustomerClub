using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace myclub.Migrations
{
    public partial class CreateDb : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbl_Customer",
                columns: table => new
                {
                    CustomerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Family = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    Mobile = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    SubMobile = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Birth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tell = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    GiftCart = table.Column<bool>(type: "bit", nullable: false),
                    ExpiryDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    info = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Date = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    time = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Accepted = table.Column<bool>(type: "bit", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Admin_FK = table.Column<int>(type: "int", nullable: true),
                    CustomerGroup_FK = table.Column<int>(type: "int", nullable: true),
                    addressFk = table.Column<int>(type: "int", nullable: true),
                    LastNotification = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Customer", x => x.CustomerID);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Address",
                columns: table => new
                {
                    AddressID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerID_FK = table.Column<int>(type: "int", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Extra = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Address", x => x.AddressID);
                    table.ForeignKey(
                        name: "FK_tbl_Address_tbl_Customer_CustomerID_FK",
                        column: x => x.CustomerID_FK,
                        principalTable: "tbl_Customer",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Images",
                columns: table => new
                {
                    ImagesID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerID_FK = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    path = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Images", x => x.ImagesID);
                    table.ForeignKey(
                        name: "FK_tbl_Images_tbl_Customer_CustomerID_FK",
                        column: x => x.CustomerID_FK,
                        principalTable: "tbl_Customer",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_SendSmsCode",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustomerID = table.Column<int>(type: "int", nullable: false),
                    SendLastCode = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_SendSmsCode", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_SendSmsCode_tbl_Customer_CustomerID",
                        column: x => x.CustomerID,
                        principalTable: "tbl_Customer",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Buy",
                columns: table => new
                {
                    CashID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerID_FK = table.Column<int>(type: "int", nullable: false),
                    CashierId = table.Column<int>(type: "int", nullable: true),
                    CashierEdit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cash = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ReceivedCash = table.Column<int>(type: "int", nullable: false),
                    SubPrice = table.Column<int>(type: "int", nullable: false),
                    SubId = table.Column<int>(type: "int", nullable: true),
                    CustomerGroupId = table.Column<int>(type: "int", nullable: true),
                    CustomerGroupName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    time = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FactorNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UseCredit = table.Column<bool>(type: "bit", nullable: false),
                    Admin_FK = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Buy", x => x.CashID);
                    table.ForeignKey(
                        name: "FK_tbl_Buy_tbl_Customer_CustomerID_FK",
                        column: x => x.CustomerID_FK,
                        principalTable: "tbl_Customer",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Cashier",
                columns: table => new
                {
                    CashierID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Family = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Pass = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Position = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Admin_FK = table.Column<int>(type: "int", nullable: false),
                    ToCustomer = table.Column<bool>(type: "bit", nullable: false),
                    ToCustomerGroup = table.Column<bool>(type: "bit", nullable: false),
                    ToCashier = table.Column<bool>(type: "bit", nullable: false),
                    ToBuy = table.Column<bool>(type: "bit", nullable: false),
                    ToReportBuy = table.Column<bool>(type: "bit", nullable: false),
                    ToReportCustomer = table.Column<bool>(type: "bit", nullable: false),
                    ToProduct = table.Column<bool>(type: "bit", nullable: false),
                    ToProductGroup = table.Column<bool>(type: "bit", nullable: false),
                    ToSMS = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Cashier", x => x.CashierID);
                });

            migrationBuilder.CreateTable(
                name: "tbl_CustomerGroup",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdminId_FK = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpgradeGroup = table.Column<int>(type: "int", nullable: true),
                    BuyPercent = table.Column<int>(type: "int", nullable: false),
                    SubPercent = table.Column<int>(type: "int", nullable: false),
                    MaxBuyDey = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Cycle = table.Column<int>(type: "int", nullable: false),
                    PriceToUpgrade = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_CustomerGroup", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_CustomField",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FieldName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Admin_Fk = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_CustomField", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_FieldToCustomer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomFieldFK = table.Column<int>(type: "int", nullable: false),
                    CustomerFK = table.Column<int>(type: "int", nullable: false),
                    FieldValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_FieldToCustomer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_FieldToCustomer_tbl_Customer_CustomerFK",
                        column: x => x.CustomerFK,
                        principalTable: "tbl_Customer",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_FieldToCustomer_tbl_CustomField_CustomFieldFK",
                        column: x => x.CustomFieldFK,
                        principalTable: "tbl_CustomField",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Admin_FK = table.Column<int>(type: "int", nullable: true),
                    IsBigAdminSend = table.Column<bool>(type: "bit", nullable: false),
                    IsGroup = table.Column<bool>(type: "bit", nullable: false),
                    SendToAll = table.Column<bool>(type: "bit", nullable: false),
                    DateSend = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HTML = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Notifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_NotificationsToCustomer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerGroup_FK = table.Column<int>(type: "int", nullable: true),
                    Customer_FK = table.Column<int>(type: "int", nullable: true),
                    SendToAdmin_FK = table.Column<int>(type: "int", nullable: true),
                    Notifications_FK = table.Column<int>(type: "int", nullable: true),
                    SendToAll = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_NotificationsToCustomer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_NotificationsToCustomer_tbl_Customer_Customer_FK",
                        column: x => x.Customer_FK,
                        principalTable: "tbl_Customer",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_NotificationsToCustomer_tbl_CustomerGroup_CustomerGroup_FK",
                        column: x => x.CustomerGroup_FK,
                        principalTable: "tbl_CustomerGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_NotificationsToCustomer_tbl_Notifications_Notifications_FK",
                        column: x => x.Notifications_FK,
                        principalTable: "tbl_Notifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_Product",
                columns: table => new
                {
                    ProductID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PercentOff = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Admin_Fk = table.Column<int>(type: "int", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Product", x => x.ProductID);
                });

            migrationBuilder.CreateTable(
                name: "tbl_ProductToBuy",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CashId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductPrice = table.Column<int>(type: "int", nullable: false),
                    PrcentOff = table.Column<int>(type: "int", nullable: false),
                    ProductGroupName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_ProductToBuy", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_ProductToBuy_tbl_Buy_CashId",
                        column: x => x.CashId,
                        principalTable: "tbl_Buy",
                        principalColumn: "CashID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_ProductToBuy_tbl_Product_ProductId",
                        column: x => x.ProductId,
                        principalTable: "tbl_Product",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_ProductGroup",
                columns: table => new
                {
                    ProductGroupID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PercentOff = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Admin_FK = table.Column<int>(type: "int", nullable: false),
                    DateActive = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_ProductGroup", x => x.ProductGroupID);
                });

            migrationBuilder.CreateTable(
                name: "tbl_SentSMS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SMSText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateSend = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsGroup = table.Column<bool>(type: "bit", nullable: false),
                    IsAutomatic = table.Column<bool>(type: "bit", nullable: false),
                    AdminId = table.Column<int>(type: "int", nullable: true),
                    SendToAll = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_SentSMS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_SentSMSToCustomer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerGroup_FK = table.Column<int>(type: "int", nullable: true),
                    Customer_FK = table.Column<int>(type: "int", nullable: true),
                    SentSMS_FK = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_SentSMSToCustomer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_SentSMSToCustomer_tbl_Customer_Customer_FK",
                        column: x => x.Customer_FK,
                        principalTable: "tbl_Customer",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_SentSMSToCustomer_tbl_CustomerGroup_CustomerGroup_FK",
                        column: x => x.CustomerGroup_FK,
                        principalTable: "tbl_CustomerGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_SentSMSToCustomer_tbl_SentSMS_SentSMS_FK",
                        column: x => x.SentSMS_FK,
                        principalTable: "tbl_SentSMS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_SMSSetting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Admin_Fk = table.Column<int>(type: "int", nullable: false),
                    AddCustomer = table.Column<bool>(type: "bit", nullable: false),
                    AddCustomerTxt = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    BuyCard = table.Column<bool>(type: "bit", nullable: false),
                    BuyCardTxt = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    BuyCash = table.Column<bool>(type: "bit", nullable: false),
                    BuyCashTxt = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    BirthDay = table.Column<bool>(type: "bit", nullable: false),
                    BirthDayTxt = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_SMSSetting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_admin",
                columns: table => new
                {
                    AdminID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Family = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastSentbirthday = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ShopName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustomerLimit = table.Column<int>(type: "int", nullable: false),
                    CashierLimit = table.Column<int>(type: "int", nullable: false),
                    SMSLimit = table.Column<int>(type: "int", nullable: false),
                    SMSSetting_FK = table.Column<int>(type: "int", nullable: true),
                    LastNotification = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_admin", x => x.AdminID);
                    table.ForeignKey(
                        name: "FK_tbl_admin_tbl_SMSSetting_SMSSetting_FK",
                        column: x => x.SMSSetting_FK,
                        principalTable: "tbl_SMSSetting",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Address_CustomerID_FK",
                table: "tbl_Address",
                column: "CustomerID_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_admin_SMSSetting_FK",
                table: "tbl_admin",
                column: "SMSSetting_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Buy_Admin_FK",
                table: "tbl_Buy",
                column: "Admin_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Buy_CashierId",
                table: "tbl_Buy",
                column: "CashierId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Buy_CustomerGroupId",
                table: "tbl_Buy",
                column: "CustomerGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Buy_CustomerID_FK",
                table: "tbl_Buy",
                column: "CustomerID_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Cashier_Admin_FK",
                table: "tbl_Cashier",
                column: "Admin_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Customer_addressFk",
                table: "tbl_Customer",
                column: "addressFk");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Customer_Admin_FK",
                table: "tbl_Customer",
                column: "Admin_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Customer_CustomerGroup_FK",
                table: "tbl_Customer",
                column: "CustomerGroup_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_CustomerGroup_AdminId_FK",
                table: "tbl_CustomerGroup",
                column: "AdminId_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_CustomField_Admin_Fk",
                table: "tbl_CustomField",
                column: "Admin_Fk");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_FieldToCustomer_CustomerFK",
                table: "tbl_FieldToCustomer",
                column: "CustomerFK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_FieldToCustomer_CustomFieldFK",
                table: "tbl_FieldToCustomer",
                column: "CustomFieldFK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Images_CustomerID_FK",
                table: "tbl_Images",
                column: "CustomerID_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Notifications_Admin_FK",
                table: "tbl_Notifications",
                column: "Admin_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_NotificationsToCustomer_Customer_FK",
                table: "tbl_NotificationsToCustomer",
                column: "Customer_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_NotificationsToCustomer_CustomerGroup_FK",
                table: "tbl_NotificationsToCustomer",
                column: "CustomerGroup_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_NotificationsToCustomer_Notifications_FK",
                table: "tbl_NotificationsToCustomer",
                column: "Notifications_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_NotificationsToCustomer_SendToAdmin_FK",
                table: "tbl_NotificationsToCustomer",
                column: "SendToAdmin_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Product_Admin_Fk",
                table: "tbl_Product",
                column: "Admin_Fk");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Product_GroupId",
                table: "tbl_Product",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_ProductGroup_Admin_FK",
                table: "tbl_ProductGroup",
                column: "Admin_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_ProductToBuy_CashId",
                table: "tbl_ProductToBuy",
                column: "CashId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_ProductToBuy_ProductId",
                table: "tbl_ProductToBuy",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_SendSmsCode_CustomerID",
                table: "tbl_SendSmsCode",
                column: "CustomerID");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_SentSMS_AdminId",
                table: "tbl_SentSMS",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_SentSMSToCustomer_Customer_FK",
                table: "tbl_SentSMSToCustomer",
                column: "Customer_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_SentSMSToCustomer_CustomerGroup_FK",
                table: "tbl_SentSMSToCustomer",
                column: "CustomerGroup_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_SentSMSToCustomer_SentSMS_FK",
                table: "tbl_SentSMSToCustomer",
                column: "SentSMS_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_SMSSetting_Admin_Fk",
                table: "tbl_SMSSetting",
                column: "Admin_Fk");

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_Customer_tbl_Address_addressFk",
                table: "tbl_Customer",
                column: "addressFk",
                principalTable: "tbl_Address",
                principalColumn: "AddressID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_Customer_tbl_admin_Admin_FK",
                table: "tbl_Customer",
                column: "Admin_FK",
                principalTable: "tbl_admin",
                principalColumn: "AdminID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_Customer_tbl_CustomerGroup_CustomerGroup_FK",
                table: "tbl_Customer",
                column: "CustomerGroup_FK",
                principalTable: "tbl_CustomerGroup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_Buy_tbl_admin_Admin_FK",
                table: "tbl_Buy",
                column: "Admin_FK",
                principalTable: "tbl_admin",
                principalColumn: "AdminID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_Buy_tbl_Cashier_CashierId",
                table: "tbl_Buy",
                column: "CashierId",
                principalTable: "tbl_Cashier",
                principalColumn: "CashierID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_Buy_tbl_CustomerGroup_CustomerGroupId",
                table: "tbl_Buy",
                column: "CustomerGroupId",
                principalTable: "tbl_CustomerGroup",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_Cashier_tbl_admin_Admin_FK",
                table: "tbl_Cashier",
                column: "Admin_FK",
                principalTable: "tbl_admin",
                principalColumn: "AdminID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_CustomerGroup_tbl_admin_AdminId_FK",
                table: "tbl_CustomerGroup",
                column: "AdminId_FK",
                principalTable: "tbl_admin",
                principalColumn: "AdminID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_CustomField_tbl_admin_Admin_Fk",
                table: "tbl_CustomField",
                column: "Admin_Fk",
                principalTable: "tbl_admin",
                principalColumn: "AdminID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_Notifications_tbl_admin_Admin_FK",
                table: "tbl_Notifications",
                column: "Admin_FK",
                principalTable: "tbl_admin",
                principalColumn: "AdminID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_NotificationsToCustomer_tbl_admin_SendToAdmin_FK",
                table: "tbl_NotificationsToCustomer",
                column: "SendToAdmin_FK",
                principalTable: "tbl_admin",
                principalColumn: "AdminID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_Product_tbl_admin_Admin_Fk",
                table: "tbl_Product",
                column: "Admin_Fk",
                principalTable: "tbl_admin",
                principalColumn: "AdminID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_Product_tbl_ProductGroup_GroupId",
                table: "tbl_Product",
                column: "GroupId",
                principalTable: "tbl_ProductGroup",
                principalColumn: "ProductGroupID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_ProductGroup_tbl_admin_Admin_FK",
                table: "tbl_ProductGroup",
                column: "Admin_FK",
                principalTable: "tbl_admin",
                principalColumn: "AdminID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_SentSMS_tbl_admin_AdminId",
                table: "tbl_SentSMS",
                column: "AdminId",
                principalTable: "tbl_admin",
                principalColumn: "AdminID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_SMSSetting_tbl_admin_Admin_Fk",
                table: "tbl_SMSSetting",
                column: "Admin_Fk",
                principalTable: "tbl_admin",
                principalColumn: "AdminID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbl_Address_tbl_Customer_CustomerID_FK",
                table: "tbl_Address");

            migrationBuilder.DropForeignKey(
                name: "FK_tbl_admin_tbl_SMSSetting_SMSSetting_FK",
                table: "tbl_admin");

            migrationBuilder.DropTable(
                name: "tbl_FieldToCustomer");

            migrationBuilder.DropTable(
                name: "tbl_Images");

            migrationBuilder.DropTable(
                name: "tbl_NotificationsToCustomer");

            migrationBuilder.DropTable(
                name: "tbl_ProductToBuy");

            migrationBuilder.DropTable(
                name: "tbl_SendSmsCode");

            migrationBuilder.DropTable(
                name: "tbl_SentSMSToCustomer");

            migrationBuilder.DropTable(
                name: "tbl_CustomField");

            migrationBuilder.DropTable(
                name: "tbl_Notifications");

            migrationBuilder.DropTable(
                name: "tbl_Buy");

            migrationBuilder.DropTable(
                name: "tbl_Product");

            migrationBuilder.DropTable(
                name: "tbl_SentSMS");

            migrationBuilder.DropTable(
                name: "tbl_Cashier");

            migrationBuilder.DropTable(
                name: "tbl_ProductGroup");

            migrationBuilder.DropTable(
                name: "tbl_Customer");

            migrationBuilder.DropTable(
                name: "tbl_Address");

            migrationBuilder.DropTable(
                name: "tbl_CustomerGroup");

            migrationBuilder.DropTable(
                name: "tbl_SMSSetting");

            migrationBuilder.DropTable(
                name: "tbl_admin");
        }
    }
}
