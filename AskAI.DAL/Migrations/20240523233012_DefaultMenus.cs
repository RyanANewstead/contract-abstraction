using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AskAI.DAL.Migrations
{
    /// <inheritdoc />
    public partial class DefaultMenus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM Menus)
                BEGIN
                    INSERT INTO Menus (Id,[Name], Url, [Order], Icon) 
                    VALUES (NewID(),'Dashboard', '/Dashboard', 10, 'fas fa-tachometer-alt')

                    INSERT INTO Menus (Id,[Name], Url, [Order], Icon) 
                    VALUES (NewID(),'Conversations', '/Conversations', 20, 'fas fa-comments')
                END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
