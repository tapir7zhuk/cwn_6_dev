using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AthleticsHub.Migrations
{
    /// <inheritdoc />
    public partial class RemoveEmailFromMember : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "Members");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Members",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
