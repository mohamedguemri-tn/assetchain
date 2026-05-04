using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PFPME.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class _3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PFPME_JUSTIFICATIF_PFPME_PROPRIT_ProprietaireId",
                schema: "dbo",
                table: "PFPME_JUSTIFICATIF");

            migrationBuilder.AddForeignKey(
                name: "FK_PFPME_JUSTIFICATIF_PFPME_PROPRIT_ProprietaireId",
                schema: "dbo",
                table: "PFPME_JUSTIFICATIF",
                column: "ProprietaireId",
                principalSchema: "dbo",
                principalTable: "PFPME_PROPRIT",
                principalColumn: "IDE_PROPRIT",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PFPME_JUSTIFICATIF_PFPME_PROPRIT_ProprietaireId",
                schema: "dbo",
                table: "PFPME_JUSTIFICATIF");

            migrationBuilder.AddForeignKey(
                name: "FK_PFPME_JUSTIFICATIF_PFPME_PROPRIT_ProprietaireId",
                schema: "dbo",
                table: "PFPME_JUSTIFICATIF",
                column: "ProprietaireId",
                principalSchema: "dbo",
                principalTable: "PFPME_PROPRIT",
                principalColumn: "IDE_PROPRIT");
        }
    }
}
