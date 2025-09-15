using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AssistantTemperature : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AssistantTemperature",
                table: "Organisations",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.Sql("UPDATE Organisations SET AssistantTemperature = 1");

            // Alter the column to be non-nullable after updating existing records
            migrationBuilder.AlterColumn<DateTime>(
                name: "AssistantTemperature",
                table: "Organisations",
                type: "decimal(18,2)",
                nullable: false,
                defaultValueSql: "1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssistantTemperature",
                table: "Organisations");
        }
    }
}
