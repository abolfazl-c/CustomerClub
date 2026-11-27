using Microsoft.EntityFrameworkCore.Migrations;

namespace myclub.Migrations
{
    public partial class AddDemoToAdmin : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Demo",
                table: "tbl_admin",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "tbl_admin",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ValidationCode",
                table: "tbl_admin",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "tbl_AccountRenewal",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cashier = table.Column<int>(type: "int", nullable: false),
                    SMS = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    Customer = table.Column<int>(type: "int", nullable: false),
                    TrackingCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsFinally = table.Column<bool>(type: "bit", nullable: false),
                    Admin_FK = table.Column<int>(type: "int", nullable: true),
                    Price = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_AccountRenewal", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_AccountRenewal_tbl_admin_Admin_FK",
                        column: x => x.Admin_FK,
                        principalTable: "tbl_admin",
                        principalColumn: "AdminID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_AccountRenewal_Admin_FK",
                table: "tbl_AccountRenewal",
                column: "Admin_FK");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_AccountRenewal");

            migrationBuilder.DropColumn(
                name: "Demo",
                table: "tbl_admin");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "tbl_admin");

            migrationBuilder.DropColumn(
                name: "ValidationCode",
                table: "tbl_admin");
        }
    }
}
