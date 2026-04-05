using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cinema_website.DataAccess.migrations
{
    /// <inheritdoc />
    public partial class DeleteCategoriesData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql(@"
        SELECT * INTO Categories_Backup
        FROM Categories;");

            // Delete داخل Transaction
            migrationBuilder.Sql(@"
        BEGIN TRANSACTION;

        DELETE FROM Categories;

        COMMIT;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.Sql(@"
        INSERT INTO Categories (Id, Name, Status)
        SELECT Id, Name, Status
        FROM Categories_Backup; ");
        }
    }
}
