using Microsoft.EntityFrameworkCore.Migrations;

namespace myclub.Migrations
{
    public partial class CustomerStorageSetting : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "InvitationSetting_FK",
                table: "tbl_admin",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "tbl_CustomerStorageSetting",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdminFK = table.Column<int>(type: "int", nullable: false),
                    CustomFieldFK = table.Column<int>(type: "int", nullable: true),
                    NameKey = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_CustomerStorageSetting", x => x.ID);
                    table.ForeignKey(
                        name: "FK_tbl_CustomerStorageSetting_tbl_admin_AdminFK",
                        column: x => x.AdminFK,
                        principalTable: "tbl_admin",
                        principalColumn: "AdminID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_CustomerStorageSetting_tbl_CustomField_CustomFieldFK",
                        column: x => x.CustomFieldFK,
                        principalTable: "tbl_CustomField",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_InvitationSetting",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NoValidation = table.Column<bool>(type: "bit", nullable: false),
                    SMSText = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Admin_FK = table.Column<int>(type: "int", nullable: true),
                    CustomerGroup_Fk = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_InvitationSetting", x => x.ID);
                    table.ForeignKey(
                        name: "FK_tbl_InvitationSetting_tbl_admin_Admin_FK",
                        column: x => x.Admin_FK,
                        principalTable: "tbl_admin",
                        principalColumn: "AdminID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_InvitationSetting_tbl_CustomerGroup_CustomerGroup_Fk",
                        column: x => x.CustomerGroup_Fk,
                        principalTable: "tbl_CustomerGroup",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_admin_InvitationSetting_FK",
                table: "tbl_admin",
                column: "InvitationSetting_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_CustomerStorageSetting_AdminFK",
                table: "tbl_CustomerStorageSetting",
                column: "AdminFK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_CustomerStorageSetting_CustomFieldFK",
                table: "tbl_CustomerStorageSetting",
                column: "CustomFieldFK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_InvitationSetting_Admin_FK",
                table: "tbl_InvitationSetting",
                column: "Admin_FK");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_InvitationSetting_CustomerGroup_Fk",
                table: "tbl_InvitationSetting",
                column: "CustomerGroup_Fk");

            migrationBuilder.AddForeignKey(
                name: "FK_tbl_admin_tbl_InvitationSetting_InvitationSetting_FK",
                table: "tbl_admin",
                column: "InvitationSetting_FK",
                principalTable: "tbl_InvitationSetting",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tbl_admin_tbl_InvitationSetting_InvitationSetting_FK",
                table: "tbl_admin");

            migrationBuilder.DropTable(
                name: "tbl_CustomerStorageSetting");

            migrationBuilder.DropTable(
                name: "tbl_InvitationSetting");

            migrationBuilder.DropIndex(
                name: "IX_tbl_admin_InvitationSetting_FK",
                table: "tbl_admin");

            migrationBuilder.DropColumn(
                name: "InvitationSetting_FK",
                table: "tbl_admin");
        }
    }
}
