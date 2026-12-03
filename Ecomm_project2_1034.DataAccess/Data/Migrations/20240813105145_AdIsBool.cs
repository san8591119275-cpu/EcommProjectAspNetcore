using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecomm_project2_1034.DataAccess.Migrations
{
    public partial class AdIsBool : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "PurchaseCount",
            //    table: "Products");

            migrationBuilder.AddColumn<bool>(
                name: "IsDiscontinued",
                table: "Products",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDiscontinued",
                table: "Products");

            //migrationBuilder.AddColumn<int>(
            //    name: "PurchaseCount",
            //    table: "Products",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);
        }
    }
}
