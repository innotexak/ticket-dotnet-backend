using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TeiTicket.TicketManagement.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class updateauthtable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TokenPurpose",
                table: "Authentications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerificationToken",
                table: "Authentications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerificationTokenExpiresAt",
                table: "Authentications",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TokenPurpose",
                table: "Authentications");

            migrationBuilder.DropColumn(
                name: "VerificationToken",
                table: "Authentications");

            migrationBuilder.DropColumn(
                name: "VerificationTokenExpiresAt",
                table: "Authentications");
        }
    }
}
