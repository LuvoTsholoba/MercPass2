using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MercPass2.Migrations
{
    /// <inheritdoc />
    public partial class Newestblock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "managersName",
                table: "passOuts",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "managersName",
                table: "passOuts");
        }
    }
}
