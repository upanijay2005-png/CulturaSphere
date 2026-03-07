using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CulturaSphere.Migrations
{
    /// <inheritdoc />
    public partial class FixInquiryRespondedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RepliedAt",
                table: "Inquiries",
                newName: "RespondedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RespondedAt",
                table: "Inquiries",
                newName: "RepliedAt");
        }
    }
}
