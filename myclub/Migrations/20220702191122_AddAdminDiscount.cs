using Microsoft.EntityFrameworkCore.Migrations;

namespace myclub.Migrations
{
    public partial class AddAdminDiscount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreateTime",
                table: "tbl_AccountRenewal",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DiscountCodeID",
                table: "tbl_AccountRenewal",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayTime",
                table: "tbl_AccountRenewal",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "tbl_AdminDiscountCode",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DiscountPercent = table.Column<int>(type: "int", nullable: false),
                    Usable = table.Column<int>(type: "int", nullable: false),
                    ExpirationDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiscountCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Expire = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_AdminDiscountCode", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_AccountRenewal_DiscountCodeID",
                table: "tbl_AccountRenewal",
                column: "DiscountCodeID");

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_AccountRenewal_tbl_AdminDiscountCode_DiscountCodeID",
                table: "tbl_AccountRenewal",
                column: "DiscountCodeID",
                principalTable: "tbl_AdminDiscountCode",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbl_AccountRenewal_tbl_AdminDiscountCode_DiscountCodeID",
                table: "tbl_AccountRenewal");

            migrationBuilder.DropTable(
                name: "tbl_AdminDiscountCode");

            migrationBuilder.DropIndex(
                name: "IX_tbl_AccountRenewal_DiscountCodeID",
                table: "tbl_AccountRenewal");

            migrationBuilder.DropColumn(
                name: "CreateTime",
                table: "tbl_AccountRenewal");

            migrationBuilder.DropColumn(
                name: "DiscountCodeID",
                table: "tbl_AccountRenewal");

            migrationBuilder.DropColumn(
                name: "PayTime",
                table: "tbl_AccountRenewal");
        }
    }
}
