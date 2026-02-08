using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobMarketApp.Migrations
{
    /// <inheritdoc />
    public partial class FixTechnologies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "JobOfferId",
                table: "Technologies",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Technologies_JobOfferId",
                table: "Technologies",
                column: "JobOfferId");

            migrationBuilder.AddForeignKey(
                name: "FK_Technologies_JobOffers_JobOfferId",
                table: "Technologies",
                column: "JobOfferId",
                principalTable: "JobOffers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Technologies_JobOffers_JobOfferId",
                table: "Technologies");

            migrationBuilder.DropIndex(
                name: "IX_Technologies_JobOfferId",
                table: "Technologies");

            migrationBuilder.DropColumn(
                name: "JobOfferId",
                table: "Technologies");
        }
    }
}
