using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobMarketApp.Migrations
{
    /// <inheritdoc />
    public partial class AddDatePosted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Size",
                table: "Companies");

            migrationBuilder.AddColumn<DateTime>(
                name: "DatePosted",
                table: "JobOffers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DatePosted",
                table: "JobOffers");

            migrationBuilder.AddColumn<int>(
                name: "Size",
                table: "Companies",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
