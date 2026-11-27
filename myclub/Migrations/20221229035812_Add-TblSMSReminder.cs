using Microsoft.EntityFrameworkCore.Migrations;

namespace myclub.Migrations
{
    public partial class AddTblSMSReminder : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SMSReminder_FK",
                table: "tbl_ProductGroup",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SMSReminder_FK",
                table: "tbl_Product",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "UseGroupSMSReminder",
                table: "tbl_Product",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SMSPassword",
                table: "tbl_admin",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SMSSenderNumber",
                table: "tbl_admin",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SMSUsername",
                table: "tbl_admin",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "tbl_RequestBuy",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Admin_FK = table.Column<int>(type: "int", nullable: false),
                    Customer_FK = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_RequestBuy", x => x.ID);
                    table.ForeignKey(
                        name: "FK_tbl_RequestBuy_tbl_admin_Admin_FK",
                        column: x => x.Admin_FK,
                        principalTable: "tbl_admin",
                        principalColumn: "AdminID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_RequestBuy_tbl_Customer_Customer_FK",
                        column: x => x.Customer_FK,
                        principalTable: "tbl_Customer",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_SMSReminder",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Admin_FK = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Days = table.Column<int>(type: "int", nullable: false),
                    Times = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_SMSReminder", x => x.ID);
                    table.ForeignKey(
                        name: "FK_tbl_SMSReminder_tbl_admin_Admin_FK",
                        column: x => x.Admin_FK,
                        principalTable: "tbl_admin",
                        principalColumn: "AdminID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_SendSMSReminder",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Customer_FK = table.Column<int>(type: "int", nullable: true),
                    Product_FK = table.Column<int>(type: "int", nullable: true),
                    SMSReminder_FK = table.Column<int>(type: "int", nullable: true),
                    Buy_FK = table.Column<int>(type: "int", nullable: true),
                    SentCount = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_SendSMSReminder", x => x.ID);
                    table.ForeignKey(
                        name: "FK_tbl_SendSMSReminder_tbl_Buy_Buy_FK",
                        column: x => x.Buy_FK,
                        principalTable: "tbl_Buy",
                        principalColumn: "CashID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_SendSMSReminder_tbl_Customer_Customer_FK",
                        column: x => x.Customer_FK,
                        principalTable: "tbl_Customer",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_SendSMSReminder_tbl_Product_Product_FK",
                        column: x => x.Product_FK,
                        principalTable: "tbl_Product",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_SendSMSReminder_tbl_SMSReminder_SMSReminder_FK",
                        column: x => x.SMSReminder_FK,
                        principalTable: "tbl_SMSReminder",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_ProductGroup_SMSReminder_FK",
                table: "tbl_ProductGroup",
                column: "SMSReminder_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_Product_SMSReminder_FK",
                table: "tbl_Product",
                column: "SMSReminder_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_RequestBuy_Admin_FK",
                table: "tbl_RequestBuy",
                column: "Admin_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_RequestBuy_Customer_FK",
                table: "tbl_RequestBuy",
                column: "Customer_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_SendSMSReminder_Buy_FK",
                table: "tbl_SendSMSReminder",
                column: "Buy_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_SendSMSReminder_Customer_FK",
                table: "tbl_SendSMSReminder",
                column: "Customer_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_SendSMSReminder_Product_FK",
                table: "tbl_SendSMSReminder",
                column: "Product_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_SendSMSReminder_SMSReminder_FK",
                table: "tbl_SendSMSReminder",
                column: "SMSReminder_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_SMSReminder_Admin_FK",
                table: "tbl_SMSReminder",
                column: "Admin_FK");

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_Product_tbl_SMSReminder_SMSReminder_FK",
                table: "tbl_Product",
                column: "SMSReminder_FK",
                principalTable: "tbl_SMSReminder",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_ProductGroup_tbl_SMSReminder_SMSReminder_FK",
                table: "tbl_ProductGroup",
                column: "SMSReminder_FK",
                principalTable: "tbl_SMSReminder",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbl_Product_tbl_SMSReminder_SMSReminder_FK",
                table: "tbl_Product");

            migrationBuilder.DropForeignKey(
                name: "FK_tbl_ProductGroup_tbl_SMSReminder_SMSReminder_FK",
                table: "tbl_ProductGroup");

            migrationBuilder.DropTable(
                name: "tbl_RequestBuy");

            migrationBuilder.DropTable(
                name: "tbl_SendSMSReminder");

            migrationBuilder.DropTable(
                name: "tbl_SMSReminder");

            migrationBuilder.DropIndex(
                name: "IX_tbl_ProductGroup_SMSReminder_FK",
                table: "tbl_ProductGroup");

            migrationBuilder.DropIndex(
                name: "IX_tbl_Product_SMSReminder_FK",
                table: "tbl_Product");

            migrationBuilder.DropColumn(
                name: "SMSReminder_FK",
                table: "tbl_ProductGroup");

            migrationBuilder.DropColumn(
                name: "SMSReminder_FK",
                table: "tbl_Product");

            migrationBuilder.DropColumn(
                name: "UseGroupSMSReminder",
                table: "tbl_Product");

            migrationBuilder.DropColumn(
                name: "SMSPassword",
                table: "tbl_admin");

            migrationBuilder.DropColumn(
                name: "SMSSenderNumber",
                table: "tbl_admin");

            migrationBuilder.DropColumn(
                name: "SMSUsername",
                table: "tbl_admin");
        }
    }
}
