using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class OrganisationIFrameViewSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IFrameInitialPrompt",
                table: "Organisations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IFrameShowAssistantOnLoad",
                table: "Organisations",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IFrameInitialPrompt",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "IFrameShowAssistantOnLoad",
                table: "Organisations");
        }
    }
}
