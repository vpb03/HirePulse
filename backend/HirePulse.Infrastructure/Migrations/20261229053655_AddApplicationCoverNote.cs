using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HirePulse.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddApplicationCoverNote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CoverNote",
                table: "Applications",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoverNote",
                table: "Applications");
        }
    }
}
