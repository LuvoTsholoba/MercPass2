using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MercPass2.Migrations
{
    /// <inheritdoc />
    public partial class Luvo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "managers",
                newName: "managersName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "managersName",
                table: "managers",
                newName: "Name");
        }
    }
}
