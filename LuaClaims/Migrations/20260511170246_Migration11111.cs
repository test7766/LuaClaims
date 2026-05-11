using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LuaClaims.Migrations
{
    /// <inheritdoc />
    public partial class Migration11111 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Сначала удаляем старую текстовую колонку (старые картинки в базе будут удалены)
            migrationBuilder.DropColumn(
                name: "Image",
                table: "Mailsigns");

            // 2. Создаем новую бинарную колонку с правильным типом
            migrationBuilder.AddColumn<byte[]>(
                name: "Image",
                table: "Mailsigns",
                type: "varbinary(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Image",
                table: "Mailsigns",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(byte[]),
                oldType: "varbinary(max)",
                oldNullable: true);
        }
    }
}
