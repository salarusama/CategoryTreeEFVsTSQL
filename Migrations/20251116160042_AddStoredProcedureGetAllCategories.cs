using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _4LvlCatTSQLvsEF.Migrations
{
    /// <inheritdoc />
    public partial class AddStoredProcedureGetAllCategories : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var sp = @"
                CREATE OR ALTER PROCEDURE sp_GetAllCategoriesWithParents
                AS
                BEGIN
                    SELECT 
                        C.ID,
                        C.Title,
                        C.ParentID,
                        P.Title AS ParentTitle
                    FROM 
                        Category AS C
                    LEFT JOIN 
                        Category AS P ON C.ParentID = P.ID
                    ORDER BY
                        C.ID;
                END;
            ";

            migrationBuilder.Sql(sp);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            var dropSp = @"DROP PROCEDURE sp_GetAllCategoriesWithParents";
            migrationBuilder.Sql(dropSp);
        }
    }
}
