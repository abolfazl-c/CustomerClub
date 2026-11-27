using Microsoft.EntityFrameworkCore.Migrations;

namespace myclub.Migrations
{
    public partial class AddTblAutoSMS : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "BuyCashTxt",
                table: "tbl_SMSSetting",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BuyCardTxt",
                table: "tbl_SMSSetting",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BirthDayTxt",
                table: "tbl_SMSSetting",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AddCustomerTxt",
                table: "tbl_SMSSetting",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AutoSMS_FK",
                table: "tbl_CustomerGroup",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "tbl_AutoSMS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AddCustomerTxt = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    BuyCardTxt = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    BuyCashTxt = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    BirthDayTxt = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Admin_Fk = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_AutoSMS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_tbl_AutoSMS_tbl_admin_Admin_Fk",
                        column: x => x.Admin_Fk,
                        principalTable: "tbl_admin",
                        principalColumn: "AdminID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_CustomerGroup_AutoSMS_FK",
                table: "tbl_CustomerGroup",
                column: "AutoSMS_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_AutoSMS_Admin_Fk",
                table: "tbl_AutoSMS",
                column: "Admin_Fk");

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_CustomerGroup_tbl_AutoSMS_AutoSMS_FK",
                table: "tbl_CustomerGroup",
                column: "AutoSMS_FK",
                principalTable: "tbl_AutoSMS",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbl_CustomerGroup_tbl_AutoSMS_AutoSMS_FK",
                table: "tbl_CustomerGroup");

            migrationBuilder.DropTable(
                name: "tbl_AutoSMS");

            migrationBuilder.DropIndex(
                name: "IX_tbl_CustomerGroup_AutoSMS_FK",
                table: "tbl_CustomerGroup");

            migrationBuilder.DropColumn(
                name: "AutoSMS_FK",
                table: "tbl_CustomerGroup");

            migrationBuilder.AlterColumn<string>(
                name: "BuyCashTxt",
                table: "tbl_SMSSetting",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BuyCardTxt",
                table: "tbl_SMSSetting",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BirthDayTxt",
                table: "tbl_SMSSetting",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AddCustomerTxt",
                table: "tbl_SMSSetting",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300,
                oldNullable: true);
        }
    }
}
