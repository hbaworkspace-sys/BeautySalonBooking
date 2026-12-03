using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeautySalonBooking.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSomeFieldsToRequestsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Status",
                schema: "REQ",
                table: "REQUESTS",
                type: "int",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                schema: "REQ",
                table: "REQUEST_HISTORIES",
                type: "int",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AddColumn<int>(
                name: "RequiredDocumentId",
                schema: "REQ",
                table: "REQUEST_DOCUMENTS",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "RegionId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountyId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DistrictId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "OrganizationType",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<int>(
                name: "ProvinceId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<byte>(
                name: "RegionLevel",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<int>(
                name: "RuralDistrictId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VillageId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_REQUEST_DOCUMENTS_RequiredDocumentId",
                schema: "REQ",
                table: "REQUEST_DOCUMENTS",
                column: "RequiredDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_ORGANIZATION_REQUEST_DETAILS_CountryId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_ORGANIZATION_REQUEST_DETAILS_CountyId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                column: "CountyId");

            migrationBuilder.CreateIndex(
                name: "IX_ORGANIZATION_REQUEST_DETAILS_DistrictId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_ORGANIZATION_REQUEST_DETAILS_ProvinceId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_ORGANIZATION_REQUEST_DETAILS_RuralDistrictId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                column: "RuralDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_ORGANIZATION_REQUEST_DETAILS_VillageId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                column: "VillageId");

            migrationBuilder.AddForeignKey(
                name: "FK_ORGANIZATION_REQUEST_DETAILS_REGIONS_CountryId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                column: "CountryId",
                principalSchema: "BT",
                principalTable: "REGIONS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ORGANIZATION_REQUEST_DETAILS_REGIONS_CountyId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                column: "CountyId",
                principalSchema: "BT",
                principalTable: "REGIONS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ORGANIZATION_REQUEST_DETAILS_REGIONS_DistrictId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                column: "DistrictId",
                principalSchema: "BT",
                principalTable: "REGIONS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ORGANIZATION_REQUEST_DETAILS_REGIONS_ProvinceId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                column: "ProvinceId",
                principalSchema: "BT",
                principalTable: "REGIONS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ORGANIZATION_REQUEST_DETAILS_REGIONS_RuralDistrictId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                column: "RuralDistrictId",
                principalSchema: "BT",
                principalTable: "REGIONS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ORGANIZATION_REQUEST_DETAILS_REGIONS_VillageId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                column: "VillageId",
                principalSchema: "BT",
                principalTable: "REGIONS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_REQUEST_DOCUMENTS_REQUEST_REQUIRED_DOCUMENTS_RequiredDocumentId",
                schema: "REQ",
                table: "REQUEST_DOCUMENTS",
                column: "RequiredDocumentId",
                principalSchema: "REQ",
                principalTable: "REQUEST_REQUIRED_DOCUMENTS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ORGANIZATION_REQUEST_DETAILS_REGIONS_CountryId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropForeignKey(
                name: "FK_ORGANIZATION_REQUEST_DETAILS_REGIONS_CountyId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropForeignKey(
                name: "FK_ORGANIZATION_REQUEST_DETAILS_REGIONS_DistrictId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropForeignKey(
                name: "FK_ORGANIZATION_REQUEST_DETAILS_REGIONS_ProvinceId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropForeignKey(
                name: "FK_ORGANIZATION_REQUEST_DETAILS_REGIONS_RuralDistrictId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropForeignKey(
                name: "FK_ORGANIZATION_REQUEST_DETAILS_REGIONS_VillageId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropForeignKey(
                name: "FK_REQUEST_DOCUMENTS_REQUEST_REQUIRED_DOCUMENTS_RequiredDocumentId",
                schema: "REQ",
                table: "REQUEST_DOCUMENTS");

            migrationBuilder.DropIndex(
                name: "IX_REQUEST_DOCUMENTS_RequiredDocumentId",
                schema: "REQ",
                table: "REQUEST_DOCUMENTS");

            migrationBuilder.DropIndex(
                name: "IX_ORGANIZATION_REQUEST_DETAILS_CountryId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropIndex(
                name: "IX_ORGANIZATION_REQUEST_DETAILS_CountyId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropIndex(
                name: "IX_ORGANIZATION_REQUEST_DETAILS_DistrictId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropIndex(
                name: "IX_ORGANIZATION_REQUEST_DETAILS_ProvinceId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropIndex(
                name: "IX_ORGANIZATION_REQUEST_DETAILS_RuralDistrictId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropIndex(
                name: "IX_ORGANIZATION_REQUEST_DETAILS_VillageId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropColumn(
                name: "RequiredDocumentId",
                schema: "REQ",
                table: "REQUEST_DOCUMENTS");

            migrationBuilder.DropColumn(
                name: "CountryId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropColumn(
                name: "CountyId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropColumn(
                name: "DistrictId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropColumn(
                name: "OrganizationType",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropColumn(
                name: "ProvinceId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropColumn(
                name: "RegionLevel",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropColumn(
                name: "RuralDistrictId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.DropColumn(
                name: "VillageId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS");

            migrationBuilder.AlterColumn<byte>(
                name: "Status",
                schema: "REQ",
                table: "REQUESTS",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<byte>(
                name: "Status",
                schema: "REQ",
                table: "REQUEST_HISTORIES",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "RegionId",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                schema: "REQ",
                table: "ORGANIZATION_REQUEST_DETAILS",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000,
                oldNullable: true);
        }
    }
}
