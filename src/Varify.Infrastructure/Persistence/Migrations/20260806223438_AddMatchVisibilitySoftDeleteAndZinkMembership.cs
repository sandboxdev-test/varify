using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Varify.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMatchVisibilitySoftDeleteAndZinkMembership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Matches",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Matches",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Visibility",
                table: "Matches",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "ZinkOnly");

            migrationBuilder.AddColumn<bool>(
                name: "IsZinkMember",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "Visibility",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "IsZinkMember",
                table: "AspNetUsers");
        }
    }
}
