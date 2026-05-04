using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PFPME.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class editToTypeProprit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PFPME_JUSTIFICATIF_PFPME_USERS_UserId",
                schema: "dbo",
                table: "PFPME_JUSTIFICATIF");

            migrationBuilder.AddColumn<bool>(
                name: "Institution",
                schema: "dbo",
                table: "PFPME_TYPE_PROPRIT",
                type: "bit",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PFPME_JUSTIFICATIF_PFPME_USERS_UserId",
                schema: "dbo",
                table: "PFPME_JUSTIFICATIF",
                column: "UserId",
                principalTable: "PFPME_USERS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PFPME_JUSTIFICATIF_PFPME_USERS_UserId",
                schema: "dbo",
                table: "PFPME_JUSTIFICATIF");

            migrationBuilder.DropColumn(
                name: "Institution",
                schema: "dbo",
                table: "PFPME_TYPE_PROPRIT");

            migrationBuilder.AddForeignKey(
                name: "FK_PFPME_JUSTIFICATIF_PFPME_USERS_UserId",
                schema: "dbo",
                table: "PFPME_JUSTIFICATIF",
                column: "UserId",
                principalTable: "PFPME_USERS",
                principalColumn: "Id");
        }
    }
}
