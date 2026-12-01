using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IPTV_DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class mig3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cities_Feeds_FeedsChannelId_FeedsId",
                table: "Cities");

            migrationBuilder.DropForeignKey(
                name: "FK_Countries_Feeds_FeedsChannelId_FeedsId",
                table: "Countries");

            migrationBuilder.DropForeignKey(
                name: "FK_FeedsLanguages_Feeds_FeedsChannelId_FeedsId",
                table: "FeedsLanguages");

            migrationBuilder.DropForeignKey(
                name: "FK_FeedsTimezones_Feeds_FeedsChannelId_FeedsId",
                table: "FeedsTimezones");

            migrationBuilder.DropForeignKey(
                name: "FK_Guides_Feeds_FeedChannelId_FeedId",
                table: "Guides");

            migrationBuilder.DropForeignKey(
                name: "FK_Logos_Feeds_FeedChannelId_FeedId",
                table: "Logos");

            migrationBuilder.DropForeignKey(
                name: "FK_Regions_Feeds_FeedsChannelId_FeedsId",
                table: "Regions");

            migrationBuilder.DropForeignKey(
                name: "FK_Streams_Feeds_FeedChannelId_FeedId",
                table: "Streams");

            migrationBuilder.DropForeignKey(
                name: "FK_Subdivisions_Feeds_FeedsChannelId_FeedsId",
                table: "Subdivisions");

            migrationBuilder.DropIndex(
                name: "IX_Subdivisions_FeedsChannelId_FeedsId",
                table: "Subdivisions");

            migrationBuilder.DropIndex(
                name: "IX_Streams_FeedChannelId_FeedId",
                table: "Streams");

            migrationBuilder.DropIndex(
                name: "IX_Regions_FeedsChannelId_FeedsId",
                table: "Regions");

            migrationBuilder.DropIndex(
                name: "IX_Logos_FeedChannelId_FeedId",
                table: "Logos");

            migrationBuilder.DropIndex(
                name: "IX_Guides_FeedChannelId_FeedId",
                table: "Guides");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FeedsTimezones",
                table: "FeedsTimezones");

            migrationBuilder.DropIndex(
                name: "IX_FeedsTimezones_FeedsChannelId_FeedsId",
                table: "FeedsTimezones");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FeedsLanguages",
                table: "FeedsLanguages");

            migrationBuilder.DropIndex(
                name: "IX_FeedsLanguages_FeedsChannelId_FeedsId",
                table: "FeedsLanguages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Feeds",
                table: "Feeds");

            migrationBuilder.DropIndex(
                name: "IX_Countries_FeedsChannelId_FeedsId",
                table: "Countries");

            migrationBuilder.DropIndex(
                name: "IX_Cities_FeedsChannelId_FeedsId",
                table: "Cities");

            migrationBuilder.DropColumn(
                name: "FeedsChannelId",
                table: "Subdivisions");

            migrationBuilder.DropColumn(
                name: "FeedChannelId",
                table: "Streams");

            migrationBuilder.DropColumn(
                name: "FeedsChannelId",
                table: "Regions");

            migrationBuilder.DropColumn(
                name: "FeedChannelId",
                table: "Logos");

            migrationBuilder.DropColumn(
                name: "FeedChannelId",
                table: "Guides");

            migrationBuilder.DropColumn(
                name: "FeedsChannelId",
                table: "FeedsTimezones");

            migrationBuilder.DropColumn(
                name: "FeedsChannelId",
                table: "FeedsLanguages");

            migrationBuilder.DropColumn(
                name: "FeedsChannelId",
                table: "Countries");

            migrationBuilder.DropColumn(
                name: "FeedsChannelId",
                table: "Cities");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FeedsTimezones",
                table: "FeedsTimezones",
                columns: new[] { "FeedsId", "TimezonesId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_FeedsLanguages",
                table: "FeedsLanguages",
                columns: new[] { "FeedsId", "LanguagesId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Feeds",
                table: "Feeds",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Subdivisions_FeedsId",
                table: "Subdivisions",
                column: "FeedsId");

            migrationBuilder.CreateIndex(
                name: "IX_Streams_FeedId",
                table: "Streams",
                column: "FeedId");

            migrationBuilder.CreateIndex(
                name: "IX_Regions_FeedsId",
                table: "Regions",
                column: "FeedsId");

            migrationBuilder.CreateIndex(
                name: "IX_Logos_FeedId",
                table: "Logos",
                column: "FeedId");

            migrationBuilder.CreateIndex(
                name: "IX_Guides_FeedId",
                table: "Guides",
                column: "FeedId");

            migrationBuilder.CreateIndex(
                name: "IX_FeedsTimezones_TimezonesId",
                table: "FeedsTimezones",
                column: "TimezonesId");

            migrationBuilder.CreateIndex(
                name: "IX_FeedsLanguages_LanguagesId",
                table: "FeedsLanguages",
                column: "LanguagesId");

            migrationBuilder.CreateIndex(
                name: "IX_Feeds_ChannelId",
                table: "Feeds",
                column: "ChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_Countries_FeedsId",
                table: "Countries",
                column: "FeedsId");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_FeedsId",
                table: "Cities",
                column: "FeedsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cities_Feeds_FeedsId",
                table: "Cities",
                column: "FeedsId",
                principalTable: "Feeds",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Countries_Feeds_FeedsId",
                table: "Countries",
                column: "FeedsId",
                principalTable: "Feeds",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FeedsLanguages_Feeds_FeedsId",
                table: "FeedsLanguages",
                column: "FeedsId",
                principalTable: "Feeds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FeedsTimezones_Feeds_FeedsId",
                table: "FeedsTimezones",
                column: "FeedsId",
                principalTable: "Feeds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Guides_Feeds_FeedId",
                table: "Guides",
                column: "FeedId",
                principalTable: "Feeds",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Logos_Feeds_FeedId",
                table: "Logos",
                column: "FeedId",
                principalTable: "Feeds",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Regions_Feeds_FeedsId",
                table: "Regions",
                column: "FeedsId",
                principalTable: "Feeds",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Streams_Feeds_FeedId",
                table: "Streams",
                column: "FeedId",
                principalTable: "Feeds",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Subdivisions_Feeds_FeedsId",
                table: "Subdivisions",
                column: "FeedsId",
                principalTable: "Feeds",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cities_Feeds_FeedsId",
                table: "Cities");

            migrationBuilder.DropForeignKey(
                name: "FK_Countries_Feeds_FeedsId",
                table: "Countries");

            migrationBuilder.DropForeignKey(
                name: "FK_FeedsLanguages_Feeds_FeedsId",
                table: "FeedsLanguages");

            migrationBuilder.DropForeignKey(
                name: "FK_FeedsTimezones_Feeds_FeedsId",
                table: "FeedsTimezones");

            migrationBuilder.DropForeignKey(
                name: "FK_Guides_Feeds_FeedId",
                table: "Guides");

            migrationBuilder.DropForeignKey(
                name: "FK_Logos_Feeds_FeedId",
                table: "Logos");

            migrationBuilder.DropForeignKey(
                name: "FK_Regions_Feeds_FeedsId",
                table: "Regions");

            migrationBuilder.DropForeignKey(
                name: "FK_Streams_Feeds_FeedId",
                table: "Streams");

            migrationBuilder.DropForeignKey(
                name: "FK_Subdivisions_Feeds_FeedsId",
                table: "Subdivisions");

            migrationBuilder.DropIndex(
                name: "IX_Subdivisions_FeedsId",
                table: "Subdivisions");

            migrationBuilder.DropIndex(
                name: "IX_Streams_FeedId",
                table: "Streams");

            migrationBuilder.DropIndex(
                name: "IX_Regions_FeedsId",
                table: "Regions");

            migrationBuilder.DropIndex(
                name: "IX_Logos_FeedId",
                table: "Logos");

            migrationBuilder.DropIndex(
                name: "IX_Guides_FeedId",
                table: "Guides");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FeedsTimezones",
                table: "FeedsTimezones");

            migrationBuilder.DropIndex(
                name: "IX_FeedsTimezones_TimezonesId",
                table: "FeedsTimezones");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FeedsLanguages",
                table: "FeedsLanguages");

            migrationBuilder.DropIndex(
                name: "IX_FeedsLanguages_LanguagesId",
                table: "FeedsLanguages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Feeds",
                table: "Feeds");

            migrationBuilder.DropIndex(
                name: "IX_Feeds_ChannelId",
                table: "Feeds");

            migrationBuilder.DropIndex(
                name: "IX_Countries_FeedsId",
                table: "Countries");

            migrationBuilder.DropIndex(
                name: "IX_Cities_FeedsId",
                table: "Cities");

            migrationBuilder.AddColumn<string>(
                name: "FeedsChannelId",
                table: "Subdivisions",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeedChannelId",
                table: "Streams",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeedsChannelId",
                table: "Regions",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeedChannelId",
                table: "Logos",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeedChannelId",
                table: "Guides",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeedsChannelId",
                table: "FeedsTimezones",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FeedsChannelId",
                table: "FeedsLanguages",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FeedsChannelId",
                table: "Countries",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FeedsChannelId",
                table: "Cities",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_FeedsTimezones",
                table: "FeedsTimezones",
                columns: new[] { "TimezonesId", "FeedsChannelId", "FeedsId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_FeedsLanguages",
                table: "FeedsLanguages",
                columns: new[] { "LanguagesId", "FeedsChannelId", "FeedsId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Feeds",
                table: "Feeds",
                columns: new[] { "ChannelId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Subdivisions_FeedsChannelId_FeedsId",
                table: "Subdivisions",
                columns: new[] { "FeedsChannelId", "FeedsId" });

            migrationBuilder.CreateIndex(
                name: "IX_Streams_FeedChannelId_FeedId",
                table: "Streams",
                columns: new[] { "FeedChannelId", "FeedId" });

            migrationBuilder.CreateIndex(
                name: "IX_Regions_FeedsChannelId_FeedsId",
                table: "Regions",
                columns: new[] { "FeedsChannelId", "FeedsId" });

            migrationBuilder.CreateIndex(
                name: "IX_Logos_FeedChannelId_FeedId",
                table: "Logos",
                columns: new[] { "FeedChannelId", "FeedId" });

            migrationBuilder.CreateIndex(
                name: "IX_Guides_FeedChannelId_FeedId",
                table: "Guides",
                columns: new[] { "FeedChannelId", "FeedId" });

            migrationBuilder.CreateIndex(
                name: "IX_FeedsTimezones_FeedsChannelId_FeedsId",
                table: "FeedsTimezones",
                columns: new[] { "FeedsChannelId", "FeedsId" });

            migrationBuilder.CreateIndex(
                name: "IX_FeedsLanguages_FeedsChannelId_FeedsId",
                table: "FeedsLanguages",
                columns: new[] { "FeedsChannelId", "FeedsId" });

            migrationBuilder.CreateIndex(
                name: "IX_Countries_FeedsChannelId_FeedsId",
                table: "Countries",
                columns: new[] { "FeedsChannelId", "FeedsId" });

            migrationBuilder.CreateIndex(
                name: "IX_Cities_FeedsChannelId_FeedsId",
                table: "Cities",
                columns: new[] { "FeedsChannelId", "FeedsId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Cities_Feeds_FeedsChannelId_FeedsId",
                table: "Cities",
                columns: new[] { "FeedsChannelId", "FeedsId" },
                principalTable: "Feeds",
                principalColumns: new[] { "ChannelId", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Countries_Feeds_FeedsChannelId_FeedsId",
                table: "Countries",
                columns: new[] { "FeedsChannelId", "FeedsId" },
                principalTable: "Feeds",
                principalColumns: new[] { "ChannelId", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_FeedsLanguages_Feeds_FeedsChannelId_FeedsId",
                table: "FeedsLanguages",
                columns: new[] { "FeedsChannelId", "FeedsId" },
                principalTable: "Feeds",
                principalColumns: new[] { "ChannelId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FeedsTimezones_Feeds_FeedsChannelId_FeedsId",
                table: "FeedsTimezones",
                columns: new[] { "FeedsChannelId", "FeedsId" },
                principalTable: "Feeds",
                principalColumns: new[] { "ChannelId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Guides_Feeds_FeedChannelId_FeedId",
                table: "Guides",
                columns: new[] { "FeedChannelId", "FeedId" },
                principalTable: "Feeds",
                principalColumns: new[] { "ChannelId", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Logos_Feeds_FeedChannelId_FeedId",
                table: "Logos",
                columns: new[] { "FeedChannelId", "FeedId" },
                principalTable: "Feeds",
                principalColumns: new[] { "ChannelId", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Regions_Feeds_FeedsChannelId_FeedsId",
                table: "Regions",
                columns: new[] { "FeedsChannelId", "FeedsId" },
                principalTable: "Feeds",
                principalColumns: new[] { "ChannelId", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Streams_Feeds_FeedChannelId_FeedId",
                table: "Streams",
                columns: new[] { "FeedChannelId", "FeedId" },
                principalTable: "Feeds",
                principalColumns: new[] { "ChannelId", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_Subdivisions_Feeds_FeedsChannelId_FeedsId",
                table: "Subdivisions",
                columns: new[] { "FeedsChannelId", "FeedsId" },
                principalTable: "Feeds",
                principalColumns: new[] { "ChannelId", "Id" });
        }
    }
}
