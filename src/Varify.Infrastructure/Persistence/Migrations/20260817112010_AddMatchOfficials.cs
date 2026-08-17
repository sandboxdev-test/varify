using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Varify.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMatchOfficials : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssistantReferee1Name",
                table: "Matches",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssistantReferee2Name",
                table: "Matches",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AvarRefereeName",
                table: "Matches",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Delegate1Name",
                table: "Matches",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Delegate2Name",
                table: "Matches",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Delegate3Name",
                table: "Matches",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Delegate4Name",
                table: "Matches",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FourthOfficialName",
                table: "Matches",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObserverName",
                table: "Matches",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssistantReferee1Name",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "AssistantReferee2Name",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "AvarRefereeName",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "Delegate1Name",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "Delegate2Name",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "Delegate3Name",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "Delegate4Name",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "FourthOfficialName",
                table: "Matches");

            migrationBuilder.DropColumn(
                name: "ObserverName",
                table: "Matches");
        }
    }
}
