using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobPortalSystem.Domain.Migrations
{
    /// <inheritdoc />
    public partial class one : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SystemUserId",
                table: "CompanyUsers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyUsers_SystemUsers_SystemUserId",
                table: "CompanyUsers");

            migrationBuilder.DropIndex(
                name: "IX_CompanyUsers_SystemUserId",
                table: "CompanyUsers");

            migrationBuilder.DropColumn(
                name: "SystemUserId",
                table: "CompanyUsers");
        }
    }
}
