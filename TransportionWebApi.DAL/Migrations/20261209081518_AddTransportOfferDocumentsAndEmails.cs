using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TransportionWebApi.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddTransportOfferDocumentsAndEmails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TransportOfferDocuments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransportOfferHistoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PdfContent = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    SnapshotJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SnapshotVersion = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    LanguageCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, defaultValue: "de-DE"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportOfferDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransportOfferDocuments_TransportOfferHistories_TransportOfferHistoryId",
                        column: x => x.TransportOfferHistoryId,
                        principalTable: "TransportOfferHistories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TransportOfferEmails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TransportOfferHistoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecipientEmail = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportOfferEmails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransportOfferEmails_TransportOfferHistories_TransportOfferHistoryId",
                        column: x => x.TransportOfferHistoryId,
                        principalTable: "TransportOfferHistories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TransportOfferDocuments_TransportOfferHistoryId",
                table: "TransportOfferDocuments",
                column: "TransportOfferHistoryId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransportOfferEmails_Status",
                table: "TransportOfferEmails",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_TransportOfferEmails_Status_CreatedDate",
                table: "TransportOfferEmails",
                columns: new[] { "Status", "CreatedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_TransportOfferEmails_TransportOfferHistoryId",
                table: "TransportOfferEmails",
                column: "TransportOfferHistoryId");

            migrationBuilder.CreateIndex(
                name: "IX_TransportOfferEmails_TransportOfferHistoryId_CreatedDate",
                table: "TransportOfferEmails",
                columns: new[] { "TransportOfferHistoryId", "CreatedDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransportOfferDocuments");

            migrationBuilder.DropTable(
                name: "TransportOfferEmails");
        }
    }
}
