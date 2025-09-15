using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class OrganisationDisclaimer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DisclaimerText",
                table: "Organisations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "AI Assistants can make mistakes. Check important information against other sources.");
                

            migrationBuilder.Sql("UPDATE Organisations SET DisclaimerText = 'AI Assistants can make mistakes. Check important information against other sources.'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisclaimerText",
                table: "Organisations");
        }
    }
}
