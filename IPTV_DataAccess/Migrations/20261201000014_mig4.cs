using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IPTV_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class mig4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GuideSources_Guides_GuidesId",
                table: "GuideSources");

            migrationBuilder.DropIndex(
                name: "IX_GuideSources_GuidesId",
                table: "GuideSources");

            migrationBuilder.DropColumn(
                name: "GuidesId",
                table: "GuideSources");

            migrationBuilder.AddColumn<string>(
                name: "SourcesJson",
                table: "Guides",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SourcesJson",
                table: "Guides");

            migrationBuilder.AddColumn<string>(
                name: "GuidesId",
                table: "GuideSources",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GuideSources_GuidesId",
                table: "GuideSources",
                column: "GuidesId");

            migrationBuilder.AddForeignKey(
                name: "FK_GuideSources_Guides_GuidesId",
                table: "GuideSources",
                column: "GuidesId",
                principalTable: "Guides",
                principalColumn: "Id");
        }
    }
}
