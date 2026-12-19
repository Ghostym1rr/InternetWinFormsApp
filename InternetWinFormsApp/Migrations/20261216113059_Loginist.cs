using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InternetWinFormsApp.Migrations
{
    /// <inheritdoc />
    public partial class Loginist : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "login",
                table: "customers",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "login",
                table: "customers");
        }
    }
}
