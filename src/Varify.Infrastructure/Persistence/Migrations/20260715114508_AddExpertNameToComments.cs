using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Varify.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddExpertNameToComments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExpertName",
                table: "Comments",
                type: "character varying(120)",
                maxLength: 120,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpertName",
                table: "Comments");
        }
    }
}
