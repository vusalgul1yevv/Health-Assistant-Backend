using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InstaUp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSellerTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Sellers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false, defaultValueSql: "gen_random_uuid()"),
                    UserId = table.Column<string>(type: "text", nullable: false, maxLength: 450),
                    InstagramId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    InstagramUsername = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    InstagramConnected = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    InstagramAccountType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    FacebookPageId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PageAccessTokenEncrypted = table.Column<string>(type: "text", nullable: true),
                    TokenExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TokenStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true, defaultValue: "missing"),
                    InstagramPermissions = table.Column<string>(type: "text", nullable: true),
                    PlanTier = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "starter"),
                    SettingsJson = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sellers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sellers_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sellers_InstagramId",
                table: "Sellers",
                column: "InstagramId",
                unique: true,
                filter: "InstagramId IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Sellers_TokenStatus",
                table: "Sellers",
                column: "TokenStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Sellers_UserId",
                table: "Sellers",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Sellers");
        }
    }
}
