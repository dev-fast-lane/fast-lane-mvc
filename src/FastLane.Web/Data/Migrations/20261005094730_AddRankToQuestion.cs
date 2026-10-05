using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FastLane.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRankToQuestion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Level",
                table: "Questions",
                newName: "Rank");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Rank",
                table: "Questions",
                newName: "Level");
        }
    }
}
