using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace cook_back.Migrations
{
    /// <inheritdoc />
    public partial class addedingridientsandmanytomanyrelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.CreateTable(
                name: "Ingridients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingridients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RecipieIngridients",
                columns: table => new
                {
                    IngridientsId = table.Column<int>(type: "int", nullable: false),
                    RecipiesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipieIngridients", x => new { x.IngridientsId, x.RecipiesId });
                    table.ForeignKey(
                        name: "FK_RecipieIngridients_Ingridients_IngridientsId",
                        column: x => x.IngridientsId,
                        principalTable: "Ingridients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecipieIngridients_Recipies_RecipiesId",
                        column: x => x.RecipiesId,
                        principalTable: "Recipies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Recipies_AuthorId",
                table: "Recipies",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipieIngridients_RecipiesId",
                table: "RecipieIngridients",
                column: "RecipiesId");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipies_Users_AuthorId",
                table: "Recipies",
                column: "AuthorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recipies_Users_AuthorId",
                table: "Recipies");

            migrationBuilder.DropTable(
                name: "RecipieIngridients");

            migrationBuilder.DropTable(
                name: "Ingridients");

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
    }
}
