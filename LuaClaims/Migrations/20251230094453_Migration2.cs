using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LuaClaims.Migrations
{
    /// <inheritdoc />
    public partial class Migration2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CollectionDate",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "CollectionTime",
                table: "Orders",
                newName: "AcemblyDateTime");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AcemblyDateTime",
                table: "Orders",
                newName: "CollectionTime");

            migrationBuilder.AddColumn<string>(
                name: "CollectionDate",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
