using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobMarketApp.Migrations
{
    /// <inheritdoc />
    public partial class RebuildRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Technologies_JobOffers_JobOfferId",
                table: "Technologies");

            migrationBuilder.DropTable(
                name: "JobOfferTechnologies");

            migrationBuilder.DropIndex(
                name: "IX_Technologies_JobOfferId",
                table: "Technologies");

            migrationBuilder.DropColumn(
                name: "JobOfferId",
                table: "Technologies");

            migrationBuilder.CreateTable(
                name: "JobOfferTechnology",
                columns: table => new
                {
                    JobOffersId = table.Column<int>(type: "int", nullable: false),
                    TechnologiesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobOfferTechnology", x => new { x.JobOffersId, x.TechnologiesId });
                    table.ForeignKey(
                        name: "FK_JobOfferTechnology_JobOffers_JobOffersId",
                        column: x => x.JobOffersId,
                        principalTable: "JobOffers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobOfferTechnology_Technologies_TechnologiesId",
                        column: x => x.TechnologiesId,
                        principalTable: "Technologies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobOfferTechnology_TechnologiesId",
                table: "JobOfferTechnology",
                column: "TechnologiesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobOfferTechnology");

            migrationBuilder.AddColumn<int>(
                name: "JobOfferId",
                table: "Technologies",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "JobOfferTechnologies",
                columns: table => new
                {
                    JobOfferId = table.Column<int>(type: "int", nullable: false),
                    TechnologyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobOfferTechnologies", x => new { x.JobOfferId, x.TechnologyId });
                    table.ForeignKey(
                        name: "FK_JobOfferTechnologies_JobOffers_JobOfferId",
                        column: x => x.JobOfferId,
                        principalTable: "JobOffers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_JobOfferTechnologies_Technologies_TechnologyId",
                        column: x => x.TechnologyId,
                        principalTable: "Technologies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Technologies_JobOfferId",
                table: "Technologies",
                column: "JobOfferId");

            migrationBuilder.CreateIndex(
                name: "IX_JobOfferTechnologies_TechnologyId",
                table: "JobOfferTechnologies",
                column: "TechnologyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Technologies_JobOffers_JobOfferId",
                table: "Technologies",
                column: "JobOfferId",
                principalTable: "JobOffers",
                principalColumn: "Id");
        }
    }
}
