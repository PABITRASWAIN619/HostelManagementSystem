using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HostelManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateResidentModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BloodGroup",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EmailNotification",
                table: "Residents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyContactName",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmergencyContactNumber",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FatherName",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InstituteName",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastLogin",
                table: "Residents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherName",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Occupation",
                table: "Residents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SmsNotification",
                table: "Residents",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BloodGroup",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "EmailNotification",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "EmergencyContactName",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "EmergencyContactNumber",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "FatherName",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "InstituteName",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "LastLogin",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "MotherName",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "Occupation",
                table: "Residents");

            migrationBuilder.DropColumn(
                name: "SmsNotification",
                table: "Residents");
        }
    }
}
