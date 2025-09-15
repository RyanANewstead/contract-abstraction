using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ContractTableForegnKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContractMilestone_Contracts_ContractId",
                table: "ContractMilestone");

            migrationBuilder.DropForeignKey(
                name: "FK_ScheduleOfRate_Contracts_ContractId",
                table: "ScheduleOfRate");

            migrationBuilder.AlterColumn<Guid>(
                name: "ContractId",
                table: "ScheduleOfRate",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ContractId",
                table: "ContractMilestone",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ContractMilestone_Contracts_ContractId",
                table: "ContractMilestone",
                column: "ContractId",
                principalTable: "Contracts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduleOfRate_Contracts_ContractId",
                table: "ScheduleOfRate",
                column: "ContractId",
                principalTable: "Contracts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContractMilestone_Contracts_ContractId",
                table: "ContractMilestone");

            migrationBuilder.DropForeignKey(
                name: "FK_ScheduleOfRate_Contracts_ContractId",
                table: "ScheduleOfRate");

            migrationBuilder.AlterColumn<Guid>(
                name: "ContractId",
                table: "ScheduleOfRate",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "ContractId",
                table: "ContractMilestone",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_ContractMilestone_Contracts_ContractId",
                table: "ContractMilestone",
                column: "ContractId",
                principalTable: "Contracts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduleOfRate_Contracts_ContractId",
                table: "ScheduleOfRate",
                column: "ContractId",
                principalTable: "Contracts",
                principalColumn: "Id");
        }
    }
}
