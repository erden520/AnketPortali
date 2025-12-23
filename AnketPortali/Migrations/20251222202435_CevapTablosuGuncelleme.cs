using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnketPortali.Migrations
{
    /// <inheritdoc />
    public partial class CevapTablosuGuncelleme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SurveyId",
                table: "Answers");

            migrationBuilder.RenameColumn(
                name: "TextAnswer",
                table: "Answers",
                newName: "Text");

            migrationBuilder.RenameColumn(
                name: "OptionId",
                table: "Answers",
                newName: "AnswerOptionId");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Answers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Answers_AnswerOptionId",
                table: "Answers",
                column: "AnswerOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_Answers_UserId",
                table: "Answers",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Answers_AnswerOptions_AnswerOptionId",
                table: "Answers",
                column: "AnswerOptionId",
                principalTable: "AnswerOptions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Answers_AspNetUsers_UserId",
                table: "Answers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Answers_AnswerOptions_AnswerOptionId",
                table: "Answers");

            migrationBuilder.DropForeignKey(
                name: "FK_Answers_AspNetUsers_UserId",
                table: "Answers");

            migrationBuilder.DropIndex(
                name: "IX_Answers_AnswerOptionId",
                table: "Answers");

            migrationBuilder.DropIndex(
                name: "IX_Answers_UserId",
                table: "Answers");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Answers");

            migrationBuilder.RenameColumn(
                name: "Text",
                table: "Answers",
                newName: "TextAnswer");

            migrationBuilder.RenameColumn(
                name: "AnswerOptionId",
                table: "Answers",
                newName: "OptionId");

            migrationBuilder.AddColumn<int>(
                name: "SurveyId",
                table: "Answers",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
