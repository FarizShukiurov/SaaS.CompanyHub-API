using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaaS.CompanyHub_API.Migrations
{
    /// <inheritdoc />
    public partial class AddCreatedAtToProjectTasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "ProjectTasks",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "ProjectTasks");
        }
    }
}
