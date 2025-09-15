using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class OrganisationLandingPageTag : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LandingPageUrlTag",
                table: "Organisations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE Organisations
                SET LandingPageUrlTag = 
                    REPLACE(
                        REPLACE(
                            REPLACE(OrganisationName, ' ', '-'), 
                        CHAR(39), ''), -- Remove single quotes
                    CHAR(34), '') -- Remove double quotes
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LandingPageUrlTag",
                table: "Organisations");
        }
    }
}
