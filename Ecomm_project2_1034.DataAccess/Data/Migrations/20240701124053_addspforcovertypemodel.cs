using Ecomm_project2_1034.Models;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecomm_project2_1034.DataAccess.Migrations
{
    public partial class addspforcovertypemodel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE PROCEDURE SP_CreateCoverType
@name varchar(50)
AS insert CoverTypes values(@name)");//create
            migrationBuilder.Sql(@"CREATE PROCEDURE SP_UpdateCoverType
    @id int,
@name varchar(50)
AS Update CoverTypes set name=@name where id=@id"
);//Update 
            migrationBuilder.Sql(@"CREATE PROCEDURE SP_DeleteCoverType
    @id int
AS Delete from CoverTypes where id=@id"
);//Delete
            migrationBuilder.Sql(@"CREATE PROCEDURE SP_GetCoverTypes
            
         AS 
        Select * from CoverTypes
        ");//Get
            migrationBuilder.Sql(@"CREATE PROCEDURE SP_GetCoverType
         @id int
            AS 
        Select * from CoverTypes where id=@id
        ");//Acces Data using Id 





        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
