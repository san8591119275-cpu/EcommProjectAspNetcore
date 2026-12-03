using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecomm_project2_1034.DataAccess.Migrations
{
    public partial class Isselected : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSelected",
                table: "ShoppingCarts",
                type: "bit",
                nullable: true,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSelected",
                table: "ShoppingCarts");
        }
    }
}
