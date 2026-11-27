using Microsoft.EntityFrameworkCore.Migrations;

namespace myclub.Migrations
{
    public partial class AddCustomerBuyOnline : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "BuyOnline",
                table: "tbl_Product",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "BuyOnlineCount",
                table: "tbl_Product",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "tbl_Product",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageName",
                table: "tbl_Product",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Reserve",
                table: "tbl_Product",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ReserveCount",
                table: "tbl_Product",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "BuybyCustomer",
                table: "tbl_Buy",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "tbl_CustomerBuyOnline",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Customer_FK = table.Column<int>(type: "int", nullable: true),
                    Admin_FK = table.Column<int>(type: "int", nullable: true),
                    Product_FK = table.Column<int>(type: "int", nullable: true),
                    StatusCode = table.Column<int>(type: "int", nullable: false),
                    Buy = table.Column<bool>(type: "bit", nullable: false),
                    Time = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Cashier_FK = table.Column<int>(type: "int", nullable: true),
                    DateSubmit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateChange = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_CustomerBuyOnline", x => x.ID);
                    table.ForeignKey(
                        name: "FK_tbl_CustomerBuyOnline_tbl_admin_Admin_FK",
                        column: x => x.Admin_FK,
                        principalTable: "tbl_admin",
                        principalColumn: "AdminID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_CustomerBuyOnline_tbl_Cashier_Cashier_FK",
                        column: x => x.Cashier_FK,
                        principalTable: "tbl_Cashier",
                        principalColumn: "CashierID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_CustomerBuyOnline_tbl_Customer_Customer_FK",
                        column: x => x.Customer_FK,
                        principalTable: "tbl_Customer",
                        principalColumn: "CustomerID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_CustomerBuyOnline_tbl_Product_Product_FK",
                        column: x => x.Product_FK,
                        principalTable: "tbl_Product",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_CustomerBuyOnline_Admin_FK",
                table: "tbl_CustomerBuyOnline",
                column: "Admin_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_CustomerBuyOnline_Cashier_FK",
                table: "tbl_CustomerBuyOnline",
                column: "Cashier_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_CustomerBuyOnline_Customer_FK",
                table: "tbl_CustomerBuyOnline",
                column: "Customer_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_CustomerBuyOnline_Product_FK",
                table: "tbl_CustomerBuyOnline",
                column: "Product_FK");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_CustomerBuyOnline");

            migrationBuilder.DropColumn(
                name: "BuyOnline",
                table: "tbl_Product");

            migrationBuilder.DropColumn(
                name: "BuyOnlineCount",
                table: "tbl_Product");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "tbl_Product");

            migrationBuilder.DropColumn(
                name: "ImageName",
                table: "tbl_Product");

            migrationBuilder.DropColumn(
                name: "Reserve",
                table: "tbl_Product");

            migrationBuilder.DropColumn(
                name: "ReserveCount",
                table: "tbl_Product");

            migrationBuilder.DropColumn(
                name: "BuybyCustomer",
                table: "tbl_Buy");
        }
    }
}
