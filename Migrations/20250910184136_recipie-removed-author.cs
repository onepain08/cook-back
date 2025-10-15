using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cook_back.Migrations
{
    /// <inheritdoc />
    public partial class recipieremovedauthor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recipies_Users_AuthorId",
                table: "Recipies");

            migrationBuilder.DropIndex(
                name: "IX_Recipies_AuthorId",
                table: "Recipies");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Recipies",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recipies_UserId",
                table: "Recipies",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipies_Users_UserId",
                table: "Recipies",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recipies_Users_UserId",
                table: "Recipies");

            migrationBuilder.DropIndex(
                name: "IX_Recipies_UserId",
                table: "Recipies");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Recipies");

            migrationBuilder.CreateIndex(
                name: "IX_Recipies_AuthorId",
                table: "Recipies",
                column: "AuthorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipies_Users_AuthorId",
                table: "Recipies",
                column: "AuthorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
