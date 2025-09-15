using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class EnableLandingPage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EnableLandingPage",
                table: "Organisations",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EnableLandingPage",
                table: "Organisations");
        }
    }
}
