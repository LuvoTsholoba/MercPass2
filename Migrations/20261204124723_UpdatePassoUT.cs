using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MercPass2.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePassoUT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "status",
                table: "passOuts",
                newName: "Status");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "passOuts",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "passOuts");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "passOuts",
                newName: "status");
        }
    }
}
