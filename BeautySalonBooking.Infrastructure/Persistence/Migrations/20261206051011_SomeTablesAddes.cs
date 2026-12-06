using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeautySalonBooking.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SomeTablesAddes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PERSON_REQUEST_DETAILS",
                schema: "REQ");

            migrationBuilder.DropIndex(
                name: "IX_REQUEST_ATTACHMENTS_RequestId_Type",
                schema: "REQ",
                table: "REQUEST_ATTACHMENTS");

            migrationBuilder.CreateTable(
                name: "SERVICE_PROVIDER_BRANCH_REQUESTS",
                schema: "REQ",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestId = table.Column<long>(type: "bigint", nullable: false),
                    BranchId = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReviewedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewDescription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SERVICE_PROVIDER_BRANCH_REQUESTS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SERVICE_PROVIDER_BRANCH_REQUESTS_BRANCHES_BranchId",
                        column: x => x.BranchId,
                        principalSchema: "GT",
                        principalTable: "BRANCHES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SERVICE_PROVIDER_BRANCH_REQUESTS_REQUESTS_RequestId",
                        column: x => x.RequestId,
                        principalSchema: "REQ",
                        principalTable: "REQUESTS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SERVICE_PROVIDER_BRANCH_REQUESTS_USERS_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalSchema: "GT",
                        principalTable: "USERS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SERVICE_PROVIDER_REQUEST_DETAILS",
                schema: "REQ",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestId = table.Column<long>(type: "bigint", nullable: false),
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
                    table.PrimaryKey("PK_SERVICE_PROVIDER_REQUEST_DETAILS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SERVICE_PROVIDER_REQUEST_DETAILS_REQUESTS_RequestId",
                        column: x => x.RequestId,
                        principalSchema: "REQ",
                        principalTable: "REQUESTS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SERVICE_PROVIDER_BRANCH_REQUEST_SERVICES",
                schema: "REQ",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BranchRequestId = table.Column<long>(type: "bigint", nullable: false),
                    BranchServiceId = table.Column<long>(type: "bigint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SERVICE_PROVIDER_BRANCH_REQUEST_SERVICES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SERVICE_PROVIDER_BRANCH_REQUEST_SERVICES_BRANCH_SERVICES_BranchServiceId",
                        column: x => x.BranchServiceId,
                        principalSchema: "GT",
                        principalTable: "BRANCH_SERVICES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SERVICE_PROVIDER_BRANCH_REQUEST_SERVICES_SERVICE_PROVIDER_BRANCH_REQUESTS_BranchRequestId",
                        column: x => x.BranchRequestId,
                        principalSchema: "REQ",
                        principalTable: "SERVICE_PROVIDER_BRANCH_REQUESTS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SERVICE_PROVIDER_REQUEST_SKILLS",
                schema: "REQ",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceProviderRequestDetailId = table.Column<long>(type: "bigint", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SERVICE_PROVIDER_REQUEST_SKILLS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SERVICE_PROVIDER_REQUEST_SKILLS_CATEGORIES_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "BT",
                        principalTable: "CATEGORIES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SERVICE_PROVIDER_REQUEST_SKILLS_SERVICE_PROVIDER_REQUEST_DETAILS_ServiceProviderRequestDetailId",
                        column: x => x.ServiceProviderRequestDetailId,
                        principalSchema: "REQ",
                        principalTable: "SERVICE_PROVIDER_REQUEST_DETAILS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_REQUEST_ATTACHMENTS_RequestId_Type",
                schema: "REQ",
                table: "REQUEST_ATTACHMENTS",
                columns: new[] { "RequestId", "Type" });

            migrationBuilder.CreateIndex(
                name: "IX_SERVICE_PROVIDER_BRANCH_REQUEST_SERVICES_BranchRequestId_BranchServiceId",
                schema: "REQ",
                table: "SERVICE_PROVIDER_BRANCH_REQUEST_SERVICES",
                columns: new[] { "BranchRequestId", "BranchServiceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SERVICE_PROVIDER_BRANCH_REQUEST_SERVICES_BranchServiceId",
                schema: "REQ",
                table: "SERVICE_PROVIDER_BRANCH_REQUEST_SERVICES",
                column: "BranchServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_SERVICE_PROVIDER_BRANCH_REQUESTS_BranchId",
                schema: "REQ",
                table: "SERVICE_PROVIDER_BRANCH_REQUESTS",
                column: "BranchId");

            migrationBuilder.CreateIndex(
                name: "IX_SERVICE_PROVIDER_BRANCH_REQUESTS_RequestId_BranchId",
                schema: "REQ",
                table: "SERVICE_PROVIDER_BRANCH_REQUESTS",
                columns: new[] { "RequestId", "BranchId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SERVICE_PROVIDER_BRANCH_REQUESTS_ReviewedByUserId",
                schema: "REQ",
                table: "SERVICE_PROVIDER_BRANCH_REQUESTS",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SERVICE_PROVIDER_REQUEST_DETAILS_RequestId",
                schema: "REQ",
                table: "SERVICE_PROVIDER_REQUEST_DETAILS",
                column: "RequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SERVICE_PROVIDER_REQUEST_SKILLS_CategoryId",
                schema: "REQ",
                table: "SERVICE_PROVIDER_REQUEST_SKILLS",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_SERVICE_PROVIDER_REQUEST_SKILLS_ServiceProviderRequestDetailId_CategoryId",
                schema: "REQ",
                table: "SERVICE_PROVIDER_REQUEST_SKILLS",
                columns: new[] { "ServiceProviderRequestDetailId", "CategoryId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SERVICE_PROVIDER_BRANCH_REQUEST_SERVICES",
                schema: "REQ");

            migrationBuilder.DropTable(
                name: "SERVICE_PROVIDER_REQUEST_SKILLS",
                schema: "REQ");

            migrationBuilder.DropTable(
                name: "SERVICE_PROVIDER_BRANCH_REQUESTS",
                schema: "REQ");

            migrationBuilder.DropTable(
                name: "SERVICE_PROVIDER_REQUEST_DETAILS",
                schema: "REQ");

            migrationBuilder.DropIndex(
                name: "IX_REQUEST_ATTACHMENTS_RequestId_Type",
                schema: "REQ",
                table: "REQUEST_ATTACHMENTS");

            migrationBuilder.CreateTable(
                name: "PERSON_REQUEST_DETAILS",
                schema: "REQ",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestId = table.Column<long>(type: "bigint", nullable: false),
                    AdditionalInfo = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Biography = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Certifications = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CodePosti = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    ExperienceYears = table.Column<int>(type: "int", nullable: true),
                    Instagram = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    LicenseNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Skills = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    Website = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PERSON_REQUEST_DETAILS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PERSON_REQUEST_DETAILS_REQUESTS_RequestId",
                        column: x => x.RequestId,
                        principalSchema: "REQ",
                        principalTable: "REQUESTS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_REQUEST_ATTACHMENTS_RequestId_Type",
                schema: "REQ",
                table: "REQUEST_ATTACHMENTS",
                columns: new[] { "RequestId", "Type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PERSON_REQUEST_DETAILS_RequestId",
                schema: "REQ",
                table: "PERSON_REQUEST_DETAILS",
                column: "RequestId",
                unique: true);
        }
    }
}
