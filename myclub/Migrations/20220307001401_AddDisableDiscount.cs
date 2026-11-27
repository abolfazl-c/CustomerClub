using Microsoft.EntityFrameworkCore.Migrations;

namespace myclub.Migrations
{
    public partial class AddDisableDiscount : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DisableDiscount",
                table: "tbl_Buy",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SaveProductOffToCard",
                table: "tbl_Buy",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisableDiscount",
                table: "tbl_Buy");

            migrationBuilder.DropColumn(
                name: "SaveProductOffToCard",
                table: "tbl_Buy");
        }
    }
}
