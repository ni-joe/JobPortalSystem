using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortalSystem.Domain.Migrations
{
    /// <inheritdoc />
    public partial class AddSystemUserIdToCompanyUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyUsers_SystemUsers_SystemUserId",
                table: "CompanyUsers");

            migrationBuilder.DropIndex(
                name: "IX_CompanyUsers_SystemUserId",
                table: "CompanyUsers");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyUsers_SystemUserId",
                table: "CompanyUsers",
                column: "SystemUserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyUsers_SystemUsers_SystemUserId",
                table: "CompanyUsers",
                column: "SystemUserId",
                principalTable: "SystemUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyUsers_SystemUsers_SystemUserId",
                table: "CompanyUsers");

            migrationBuilder.DropIndex(
                name: "IX_CompanyUsers_SystemUserId",
                table: "CompanyUsers");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyUsers_SystemUserId",
                table: "CompanyUsers",
                column: "SystemUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyUsers_SystemUsers_SystemUserId",
                table: "CompanyUsers",
                column: "SystemUserId",
                principalTable: "SystemUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
