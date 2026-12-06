using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeautySalonBooking.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddServiceProviderProfileTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReviewDescription",
                schema: "REQ",
                table: "SERVICE_PROVIDER_REQUEST_SKILLS",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "ReviewStatus",
                schema: "REQ",
                table: "SERVICE_PROVIDER_REQUEST_SKILLS",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedAt",
                schema: "REQ",
                table: "SERVICE_PROVIDER_REQUEST_SKILLS",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ReviewedByUserId",
                schema: "REQ",
                table: "SERVICE_PROVIDER_REQUEST_SKILLS",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReviewDescription",
                schema: "REQ",
                table: "REQUEST_ATTACHMENTS",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "ReviewStatus",
                schema: "REQ",
                table: "REQUEST_ATTACHMENTS",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedAt",
                schema: "REQ",
                table: "REQUEST_ATTACHMENTS",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ReviewedByUserId",
                schema: "REQ",
                table: "REQUEST_ATTACHMENTS",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SERVICE_PROVIDER_PROFILES",
                schema: "GT",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    SourceRequestId = table.Column<long>(type: "bigint", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Biography = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ExperienceYears = table.Column<int>(type: "int", nullable: true),
                    Instagram = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Website = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AdditionalInfo = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SERVICE_PROVIDER_PROFILES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SERVICE_PROVIDER_PROFILES_USERS_UserId",
                        column: x => x.UserId,
                        principalSchema: "GT",
                        principalTable: "USERS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SERVICE_PROVIDER_CERTIFICATES",
                schema: "GT",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceProviderProfileId = table.Column<long>(type: "bigint", nullable: false),
                    SourceRequestAttachmentId = table.Column<long>(type: "bigint", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    Content = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SERVICE_PROVIDER_CERTIFICATES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SERVICE_PROVIDER_CERTIFICATES_SERVICE_PROVIDER_PROFILES_ServiceProviderProfileId",
                        column: x => x.ServiceProviderProfileId,
                        principalSchema: "GT",
                        principalTable: "SERVICE_PROVIDER_PROFILES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SERVICE_PROVIDER_SKILLS",
                schema: "GT",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceProviderProfileId = table.Column<long>(type: "bigint", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    SourceRequestSkillId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SERVICE_PROVIDER_SKILLS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SERVICE_PROVIDER_SKILLS_CATEGORIES_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "BT",
                        principalTable: "CATEGORIES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SERVICE_PROVIDER_SKILLS_SERVICE_PROVIDER_PROFILES_ServiceProviderProfileId",
                        column: x => x.ServiceProviderProfileId,
                        principalSchema: "GT",
                        principalTable: "SERVICE_PROVIDER_PROFILES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SERVICE_PROVIDER_CERTIFICATES_ServiceProviderProfileId",
                schema: "GT",
                table: "SERVICE_PROVIDER_CERTIFICATES",
                column: "ServiceProviderProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_SERVICE_PROVIDER_CERTIFICATES_SourceRequestAttachmentId",
                schema: "GT",
                table: "SERVICE_PROVIDER_CERTIFICATES",
                column: "SourceRequestAttachmentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SERVICE_PROVIDER_PROFILES_SourceRequestId",
                schema: "GT",
                table: "SERVICE_PROVIDER_PROFILES",
                column: "SourceRequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SERVICE_PROVIDER_PROFILES_UserId",
                schema: "GT",
                table: "SERVICE_PROVIDER_PROFILES",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SERVICE_PROVIDER_SKILLS_CategoryId",
                schema: "GT",
                table: "SERVICE_PROVIDER_SKILLS",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_SERVICE_PROVIDER_SKILLS_ServiceProviderProfileId_CategoryId",
                schema: "GT",
                table: "SERVICE_PROVIDER_SKILLS",
                columns: new[] { "ServiceProviderProfileId", "CategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SERVICE_PROVIDER_SKILLS_SourceRequestSkillId",
                schema: "GT",
                table: "SERVICE_PROVIDER_SKILLS",
                column: "SourceRequestSkillId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SERVICE_PROVIDER_CERTIFICATES",
                schema: "GT");

            migrationBuilder.DropTable(
                name: "SERVICE_PROVIDER_SKILLS",
                schema: "GT");

            migrationBuilder.DropTable(
                name: "SERVICE_PROVIDER_PROFILES",
                schema: "GT");

            migrationBuilder.DropColumn(
                name: "ReviewDescription",
                schema: "REQ",
                table: "SERVICE_PROVIDER_REQUEST_SKILLS");

            migrationBuilder.DropColumn(
                name: "ReviewStatus",
                schema: "REQ",
                table: "SERVICE_PROVIDER_REQUEST_SKILLS");

            migrationBuilder.DropColumn(
                name: "ReviewedAt",
                schema: "REQ",
                table: "SERVICE_PROVIDER_REQUEST_SKILLS");

            migrationBuilder.DropColumn(
                name: "ReviewedByUserId",
                schema: "REQ",
                table: "SERVICE_PROVIDER_REQUEST_SKILLS");

            migrationBuilder.DropColumn(
                name: "ReviewDescription",
                schema: "REQ",
                table: "REQUEST_ATTACHMENTS");

            migrationBuilder.DropColumn(
                name: "ReviewStatus",
                schema: "REQ",
                table: "REQUEST_ATTACHMENTS");

            migrationBuilder.DropColumn(
                name: "ReviewedAt",
                schema: "REQ",
                table: "REQUEST_ATTACHMENTS");

            migrationBuilder.DropColumn(
                name: "ReviewedByUserId",
                schema: "REQ",
                table: "REQUEST_ATTACHMENTS");
        }
    }
}
