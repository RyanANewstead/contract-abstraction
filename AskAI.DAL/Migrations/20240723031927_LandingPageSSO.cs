using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class LandingPageSSO : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EnableLandingPageSSO",
                table: "Organisations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LandingPageSSOEntityID",
                table: "Organisations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LandingPageSSOLoginURL",
                table: "Organisations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LandingPageSSOSigningCertificate",
                table: "Organisations",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EnableLandingPageSSO",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "LandingPageSSOEntityID",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "LandingPageSSOLoginURL",
                table: "Organisations");

            migrationBuilder.DropColumn(
                name: "LandingPageSSOSigningCertificate",
                table: "Organisations");
        }
    }
}
