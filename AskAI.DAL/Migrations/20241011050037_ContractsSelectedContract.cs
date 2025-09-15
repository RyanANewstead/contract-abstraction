using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ContractsSelectedContract : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SelectedContractId",
                table: "Contracts",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SelectedContractId",
                table: "Contracts");
        }
    }
}
