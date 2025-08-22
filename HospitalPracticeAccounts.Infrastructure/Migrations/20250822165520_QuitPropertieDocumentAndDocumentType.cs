using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalPracticeAccounts.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class QuitPropertieDocumentAndDocumentType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Document",
                table: "AccountUsers");

            migrationBuilder.DropColumn(
                name: "DocumentType",
                table: "AccountUsers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Document",
                table: "AccountUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentType",
                table: "AccountUsers",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
