using Microsoft.EntityFrameworkCore.Migrations;

namespace myclub.Migrations
{
    public partial class AddTblPrice : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbl_price",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerPrice = table.Column<long>(type: "bigint", nullable: false),
                    CashierPrice = table.Column<long>(type: "bigint", nullable: false),
                    SMSPrice = table.Column<long>(type: "bigint", nullable: false),
                    MonthPrice = table.Column<long>(type: "bigint", nullable: false),
                    PeriodicPayment = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_price", x => x.ID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_price");
        }
    }
}
