using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace myclub.Migrations
{
    public partial class AddTblSupportTicket : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbl_ContactMethod",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_ContactMethod", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "tbl_SupportTicket",
                columns: table => new
                {
                    TicketID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ContactMethod_FK = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Admin_FK = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_SupportTicket", x => x.TicketID);
                    table.ForeignKey(
                        name: "FK_tbl_SupportTicket_tbl_admin_Admin_FK",
                        column: x => x.Admin_FK,
                        principalTable: "tbl_admin",
                        principalColumn: "AdminID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_SupportTicket_tbl_ContactMethod_ContactMethod_FK",
                        column: x => x.ContactMethod_FK,
                        principalTable: "tbl_ContactMethod",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_SupportTicket_Admin_FK",
                table: "tbl_SupportTicket",
                column: "Admin_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_SupportTicket_ContactMethod_FK",
                table: "tbl_SupportTicket",
                column: "ContactMethod_FK");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_SupportTicket");

            migrationBuilder.DropTable(
                name: "tbl_ContactMethod");
        }
    }
}
