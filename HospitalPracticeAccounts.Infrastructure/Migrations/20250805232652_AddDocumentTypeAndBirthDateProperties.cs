using Microsoft.EntityFrameworkCore.Migrations;
using System.Diagnostics.CodeAnalysis;

#nullable disable

namespace HospitalPracticeAccounts.Infrastructure.Migrations
{
    /// <inheritdoc />

    [ExcludeFromCodeCoverage]
    public partial class AddDocumentTypeAndBirthDateProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "BirthDate",
                table: "AccountUsers",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "_DocumentType",
                table: "AccountUsers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BirthDate",
                table: "AccountUsers");

            migrationBuilder.DropColumn(
                name: "_DocumentType",
                table: "AccountUsers");
        }
    }
}
