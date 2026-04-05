using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cinema_website.DataAccess.migrations
{
    /// <inheritdoc />
    public partial class InsertDataToCategryModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("insert into Categories (Name, status) values ('Drama', 1);" +
                "  insert into Categories (Name, status) values ('Romance', 0); " +
                " insert into Categories (Name, status) values ('Drama', 1);" +
                "  insert into Categories (Name, status) values ('Romance', 1); " +
                " insert into Categories (Name, status) values ('Comedy', 1);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Categories");
        }
    }
}
