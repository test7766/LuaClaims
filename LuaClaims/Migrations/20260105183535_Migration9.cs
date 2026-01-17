using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LuaClaims.Migrations
{
    /// <inheritdoc />
    public partial class Migration9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Columns",
                table: "ColumnTemplates",
                newName: "ColumnsData");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ColumnsData",
                table: "ColumnTemplates",
                newName: "Columns");
        }
    }
}
