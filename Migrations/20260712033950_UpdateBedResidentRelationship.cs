using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HostelManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBedResidentRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Residents_Beds_BedId1",
                table: "Residents");

            migrationBuilder.DropIndex(
                name: "IX_Residents_BedId",
                table: "Residents");

            migrationBuilder.DropIndex(
                name: "IX_Residents_BedId1",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "BedId1",
                table: "Residents");

            migrationBuilder.CreateIndex(
                name: "IX_Residents_BedId",
                table: "Residents",
                column: "BedId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Residents_BedId",
                table: "Residents");

            migrationBuilder.AddColumn<int>(
                name: "BedId1",
                table: "Residents",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Residents_BedId",
                table: "Residents",
                column: "BedId");

            migrationBuilder.CreateIndex(
                name: "IX_Residents_BedId1",
                table: "Residents",
                column: "BedId1",
                unique: true,
                filter: "[BedId1] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Residents_Beds_BedId1",
                table: "Residents",
                column: "BedId1",
                principalTable: "Beds",
                principalColumn: "Id");
        }
    }
}
