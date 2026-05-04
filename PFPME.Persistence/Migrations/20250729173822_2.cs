using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PFPME.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class _2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "PFPME_PARMT_BLKCHN",
                schema: "dbo",
                columns: table => new
                {
                    IDE_PARAM_BLKCHN = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OBJ_GROUP = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    PARAM_KEY = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PARAM_VALUE = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    DES_PARAM = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_PARMT_BLKCHN", x => x.IDE_PARAM_BLKCHN);
                });

            migrationBuilder.CreateTable(
                name: "PFPME_PARMT_STAT",
                schema: "dbo",
                columns: table => new
                {
                    COD_STAT = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    OBJ_STAT = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    LIB_STAT = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DES_STAT = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ORDRE_AFFCH = table.Column<int>(type: "int", nullable: false),
                    DAH_CRETN = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UTILS_CRETN = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DAH_MODFC = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UTILS_MODFC = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_PARMT_STAT", x => x.COD_STAT);
                });

            migrationBuilder.CreateTable(
                name: "PFPME_ROLES",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_ROLES", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PFPME_SMART_CONTRACT",
                schema: "dbo",
                columns: table => new
                {
                    IDE_SMART_CONTRACT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IDE_CONTRACT_ORIGIN = table.Column<int>(type: "int", nullable: true),
                    CONTRACT_ADRES = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    BLKCHN_NETWORK = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ENDPOINT = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DES_CONTRACT = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DAH_CRETN = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UTILS_CRETN = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DAH_MODFC = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UTILS_MODFC = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_SMART_CONTRACT", x => x.IDE_SMART_CONTRACT);
                    table.ForeignKey(
                        name: "FK_PFPME_SMART_CONTRACT_ORIGIN",
                        column: x => x.IDE_CONTRACT_ORIGIN,
                        principalSchema: "dbo",
                        principalTable: "PFPME_SMART_CONTRACT",
                        principalColumn: "IDE_SMART_CONTRACT");
                });

            migrationBuilder.CreateTable(
                name: "PFPME_TYPE_PROPRIT",
                schema: "dbo",
                columns: table => new
                {
                    IDE_TYPE_PROPRIT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    COD_PROPRIT = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    LIB_PROPRIT = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    PEUT_GERER_ACTIF = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    DES_PROPRIT = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DAH_CRETN = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UTILS_CRETN = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DAH_MODFC = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UTILS_MODFC = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_TYPE_PROPRIT", x => x.IDE_TYPE_PROPRIT);
                });

            migrationBuilder.CreateTable(
                name: "PFPME_SECTEUR_ACTIVT",
                schema: "dbo",
                columns: table => new
                {
                    IDE_SECTEUR_ACTIVT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    COD_SECTEUR = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    LIB_SECTEUR = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    DES_SECTEUR = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    COD_STAT = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    DAH_CRETN = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UTILS_CRETN = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DAH_MODFC = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UTILS_MODFC = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_SECTEUR_ACTIVT", x => x.IDE_SECTEUR_ACTIVT);
                    table.ForeignKey(
                        name: "FK_PFPME_SECTEUR_ACTIVT_PARMT_STAT",
                        column: x => x.COD_STAT,
                        principalSchema: "dbo",
                        principalTable: "PFPME_PARMT_STAT",
                        principalColumn: "COD_STAT");
                });

            migrationBuilder.CreateTable(
                name: "PFPME_TYPE_ACTIF",
                schema: "dbo",
                columns: table => new
                {
                    IDE_TYPE_ACTIF = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    COD_TYPE = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    LIB_TYPE = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    DES_TYPE = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OBJ_TYPE = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    DAH_CRETN = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UTILS_CRETN = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DAH_MODFC = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UTILS_MODFC = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_TYPE_ACTIF", x => x.IDE_TYPE_ACTIF);
                    table.ForeignKey(
                        name: "FK_PFPME_TYPE_ACTIF_PARMT_STAT",
                        column: x => x.OBJ_TYPE,
                        principalSchema: "dbo",
                        principalTable: "PFPME_PARMT_STAT",
                        principalColumn: "COD_STAT");
                });

            migrationBuilder.CreateTable(
                name: "PFPME_ROLE_CLAIMS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_ROLE_CLAIMS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PFPME_ROLE_CLAIMS_PFPME_ROLES_RoleId",
                        column: x => x.RoleId,
                        principalTable: "PFPME_ROLES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PFPME_CONTRACT_STAND",
                schema: "dbo",
                columns: table => new
                {
                    IDE_CONTRACT_STAND = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IDE_SMART_CONTRACT = table.Column<int>(type: "int", nullable: false),
                    TOKEN_STANDARD = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DES_STANDARD = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DAH_CRETN = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UTILS_CRETN = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DAH_MODFC = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UTILS_MODFC = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_CONTRACT_STAND", x => x.IDE_CONTRACT_STAND);
                    table.ForeignKey(
                        name: "FK_PFPME_CONTRACT_SD_SMART_CONTRACT",
                        column: x => x.IDE_SMART_CONTRACT,
                        principalSchema: "dbo",
                        principalTable: "PFPME_SMART_CONTRACT",
                        principalColumn: "IDE_SMART_CONTRACT");
                });

            migrationBuilder.CreateTable(
                name: "PFPME_TOKEN",
                schema: "dbo",
                columns: table => new
                {
                    IDE_TOKEN = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IDE_SMART_CONTRACT = table.Column<int>(type: "int", nullable: false),
                    VAL_POURCT_ACTIF = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    VAL_TOKEN = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TOKEN_URI = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    BLKCHN_ADRES = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    COD_STAT = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    DAH_CRETN = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UTILS_CRETN = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DAH_MODFC = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UTILS_MODFC = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_TOKEN", x => x.IDE_TOKEN);
                    table.ForeignKey(
                        name: "FK_PFPME_TOKEN_PARMT_STAT",
                        column: x => x.COD_STAT,
                        principalSchema: "dbo",
                        principalTable: "PFPME_PARMT_STAT",
                        principalColumn: "COD_STAT");
                    table.ForeignKey(
                        name: "FK_PFPME_TOKEN_SMART_CONTRACT",
                        column: x => x.IDE_SMART_CONTRACT,
                        principalSchema: "dbo",
                        principalTable: "PFPME_SMART_CONTRACT",
                        principalColumn: "IDE_SMART_CONTRACT");
                });

            migrationBuilder.CreateTable(
                name: "PFPME_PROPRIT",
                schema: "dbo",
                columns: table => new
                {
                    IDE_PROPRIT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOM_ABREG = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NOM_COMPL = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NUM_FISCAL = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PEUT_GERER_TOKEN = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                    IDE_TYPE_PROPRIT = table.Column<int>(type: "int", nullable: false),
                    IDE_SECTEUR_ACTIVT = table.Column<int>(type: "int", nullable: false),
                    ADRES = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    VILLE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PAYS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NOM_CONTACT = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    EMAIL = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SITE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TEL = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DAT_FONDN = table.Column<DateTime>(type: "datetime2", nullable: true),
                    COD_STAT = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    DAH_CRETN = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UTILS_CRETN = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DAH_MODFC = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UTILS_MODFC = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    isApproved = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_PROPRIT", x => x.IDE_PROPRIT);
                    table.ForeignKey(
                        name: "FK_PFPME_PROPRIT_PARMT_STAT",
                        column: x => x.COD_STAT,
                        principalSchema: "dbo",
                        principalTable: "PFPME_PARMT_STAT",
                        principalColumn: "COD_STAT");
                    table.ForeignKey(
                        name: "FK_PFPME_PROPRIT_SECTEUR_ACTIVT",
                        column: x => x.IDE_SECTEUR_ACTIVT,
                        principalSchema: "dbo",
                        principalTable: "PFPME_SECTEUR_ACTIVT",
                        principalColumn: "IDE_SECTEUR_ACTIVT");
                    table.ForeignKey(
                        name: "FK_PFPME_PROPRIT_TYPE_PROPRIT",
                        column: x => x.IDE_TYPE_PROPRIT,
                        principalSchema: "dbo",
                        principalTable: "PFPME_TYPE_PROPRIT",
                        principalColumn: "IDE_TYPE_PROPRIT");
                });

            migrationBuilder.CreateTable(
                name: "PFPME_FRACTN_TOKEN",
                schema: "dbo",
                columns: table => new
                {
                    IDE_FRACTN_TOKEN = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IDE_TOKEN = table.Column<int>(type: "int", nullable: false),
                    NUM_UNITE = table.Column<int>(type: "int", nullable: false),
                    VAL_UNITR = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BLKCHN_ADRES = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    TRANS_HASH = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    DES_FRACTN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    COD_STAT = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    DAH_CRETN = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UTILS_CRETN = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DAH_MODFC = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UTILS_MODFC = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_FRACTN_TOKEN", x => x.IDE_FRACTN_TOKEN);
                    table.ForeignKey(
                        name: "FK_PFPME_FRACTN_TOKEN_PARMT_STAT",
                        column: x => x.COD_STAT,
                        principalSchema: "dbo",
                        principalTable: "PFPME_PARMT_STAT",
                        principalColumn: "COD_STAT");
                    table.ForeignKey(
                        name: "FK_PFPME_FRACTN_TOKEN_PFPME_TOKEN",
                        column: x => x.IDE_TOKEN,
                        principalSchema: "dbo",
                        principalTable: "PFPME_TOKEN",
                        principalColumn: "IDE_TOKEN");
                });

            migrationBuilder.CreateTable(
                name: "PFPME_FRACTNMNT_TOKEN",
                schema: "dbo",
                columns: table => new
                {
                    IDE_FRACTNMNT_TOKEN = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IDE_TOKEN = table.Column<int>(type: "int", nullable: false),
                    NBR_UNITE = table.Column<int>(type: "int", nullable: false),
                    VAL_UNITR = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DAH_CRETN = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UTILS_CRETN = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DAH_MODFC = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UTILS_MODFC = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_FRACTNMNT_TOKEN", x => x.IDE_FRACTNMNT_TOKEN);
                    table.ForeignKey(
                        name: "FK_PFPME_FRACTNMNT_TOKEN_PFPME_TOKEN",
                        column: x => x.IDE_TOKEN,
                        principalSchema: "dbo",
                        principalTable: "PFPME_TOKEN",
                        principalColumn: "IDE_TOKEN");
                });

            migrationBuilder.CreateTable(
                name: "PFPME_PME_ACTIF",
                schema: "dbo",
                columns: table => new
                {
                    IDE_PME_ACTIF = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IDE_PME = table.Column<int>(type: "int", nullable: false),
                    IDE_GARNT = table.Column<int>(type: "int", nullable: false),
                    IDE_TYPE_ACTIF = table.Column<int>(type: "int", nullable: false),
                    IDE_SMART_CONTRACT = table.Column<int>(type: "int", nullable: true),
                    NOM_ACTIF = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    DES_ACTIF = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DAT_ACQIS = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NBR_UNITE = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    VAL_UNITR = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LOCLS = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    COD_STAT = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    DAH_CRETN = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UTILS_CRETN = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DAH_MODFC = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UTILS_MODFC = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_PME_ACTIF", x => x.IDE_PME_ACTIF);
                    table.ForeignKey(
                        name: "FK_PFPME_PME_ACTIF_GARNT",
                        column: x => x.IDE_GARNT,
                        principalSchema: "dbo",
                        principalTable: "PFPME_PROPRIT",
                        principalColumn: "IDE_PROPRIT");
                    table.ForeignKey(
                        name: "FK_PFPME_PME_ACTIF_PARMT_STAT",
                        column: x => x.COD_STAT,
                        principalSchema: "dbo",
                        principalTable: "PFPME_PARMT_STAT",
                        principalColumn: "COD_STAT");
                    table.ForeignKey(
                        name: "FK_PFPME_PME_ACTIF_PME",
                        column: x => x.IDE_PME,
                        principalSchema: "dbo",
                        principalTable: "PFPME_PROPRIT",
                        principalColumn: "IDE_PROPRIT");
                    table.ForeignKey(
                        name: "FK_PFPME_PME_ACTIF_SMART_CONTRACT",
                        column: x => x.IDE_SMART_CONTRACT,
                        principalSchema: "dbo",
                        principalTable: "PFPME_SMART_CONTRACT",
                        principalColumn: "IDE_SMART_CONTRACT");
                    table.ForeignKey(
                        name: "FK_PFPME_PME_ACTIF_TYPE_ACTIF",
                        column: x => x.IDE_TYPE_ACTIF,
                        principalSchema: "dbo",
                        principalTable: "PFPME_TYPE_ACTIF",
                        principalColumn: "IDE_TYPE_ACTIF");
                });

            migrationBuilder.CreateTable(
                name: "PFPME_USERS",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Birthday = table.Column<DateOnly>(type: "date", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    createdAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    approvedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PFPmePropritId = table.Column<int>(type: "int", nullable: true),
                    IsProprietaire = table.Column<bool>(type: "bit", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_USERS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PFPME_USERS_PFPME_PROPRIT_PFPmePropritId",
                        column: x => x.PFPmePropritId,
                        principalSchema: "dbo",
                        principalTable: "PFPME_PROPRIT",
                        principalColumn: "IDE_PROPRIT",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PFPME_PROPRIT_TOKEN",
                schema: "dbo",
                columns: table => new
                {
                    IDE_PROPRIT_TOKEN = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IDE_PROPRIT = table.Column<int>(type: "int", nullable: false),
                    IDE_TOKEN = table.Column<int>(type: "int", nullable: false),
                    IDE_FRACTN_TOKEN = table.Column<int>(type: "int", nullable: false),
                    POURCT_DETENU = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DAH_ATTRIB = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    MONTT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    COD_STAT = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    DAH_CRETN = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UTILS_CRETN = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DAH_MODFC = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UTILS_MODFC = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_PROPRIT_TOKEN", x => x.IDE_PROPRIT_TOKEN);
                    table.ForeignKey(
                        name: "FK_PFPME_PROPRIT_FRACTN_PFPME_TOKEN",
                        column: x => x.IDE_TOKEN,
                        principalSchema: "dbo",
                        principalTable: "PFPME_TOKEN",
                        principalColumn: "IDE_TOKEN");
                    table.ForeignKey(
                        name: "FK_PFPME_PROPRIT_TOKEN_FRACTN_TOKEN",
                        column: x => x.IDE_FRACTN_TOKEN,
                        principalSchema: "dbo",
                        principalTable: "PFPME_FRACTN_TOKEN",
                        principalColumn: "IDE_FRACTN_TOKEN");
                    table.ForeignKey(
                        name: "FK_PFPME_PROPRIT_TOKEN_PARMT_STAT",
                        column: x => x.COD_STAT,
                        principalSchema: "dbo",
                        principalTable: "PFPME_PARMT_STAT",
                        principalColumn: "COD_STAT");
                    table.ForeignKey(
                        name: "FK_PFPME_PROPRIT_TOKEN_PFPME_PROPRIT",
                        column: x => x.IDE_PROPRIT,
                        principalSchema: "dbo",
                        principalTable: "PFPME_PROPRIT",
                        principalColumn: "IDE_PROPRIT");
                });

            migrationBuilder.CreateTable(
                name: "PFPME_TRANS_ACTIF",
                schema: "dbo",
                columns: table => new
                {
                    IDE_TRANS_ACTIF = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IDE_PME_ACTIF = table.Column<int>(type: "int", nullable: false),
                    DAH_TRANS = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NOM_PART_CONCR = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    MONTT = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DES_TRANS = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TYPE_TRANS = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    DAH_CRETN = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UTILS_CRETN = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DAH_MODFC = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UTILS_MODFC = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_TRANS_ACTIF", x => x.IDE_TRANS_ACTIF);
                    table.ForeignKey(
                        name: "FK_PFPME_TRANS_ACTIF_PARMT_STAT",
                        column: x => x.TYPE_TRANS,
                        principalSchema: "dbo",
                        principalTable: "PFPME_PARMT_STAT",
                        principalColumn: "COD_STAT");
                    table.ForeignKey(
                        name: "FK_PFPME_TRANS_ACTIF_PME_ACTIF",
                        column: x => x.IDE_PME_ACTIF,
                        principalSchema: "dbo",
                        principalTable: "PFPME_PME_ACTIF",
                        principalColumn: "IDE_PME_ACTIF");
                });

            migrationBuilder.CreateTable(
                name: "PFPME_JUSTIFICATIF",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProprietaireId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StoredFilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocumentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DahCretn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UtilsCretn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DahModfc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UtilsModfc = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_JUSTIFICATIF", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PFPME_JUSTIFICATIF_PFPME_PROPRIT_ProprietaireId",
                        column: x => x.ProprietaireId,
                        principalSchema: "dbo",
                        principalTable: "PFPME_PROPRIT",
                        principalColumn: "IDE_PROPRIT");
                    table.ForeignKey(
                        name: "FK_PFPME_JUSTIFICATIF_PFPME_USERS_UserId",
                        column: x => x.UserId,
                        principalTable: "PFPME_USERS",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PFPME_USER_CLAIMS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_USER_CLAIMS", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PFPME_USER_CLAIMS_PFPME_USERS_UserId",
                        column: x => x.UserId,
                        principalTable: "PFPME_USERS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PFPME_USER_LOGINS",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_USER_LOGINS", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_PFPME_USER_LOGINS_PFPME_USERS_UserId",
                        column: x => x.UserId,
                        principalTable: "PFPME_USERS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PFPME_USER_ROLES",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_USER_ROLES", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_PFPME_USER_ROLES_PFPME_ROLES_RoleId",
                        column: x => x.RoleId,
                        principalTable: "PFPME_ROLES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PFPME_USER_ROLES_PFPME_USERS_UserId",
                        column: x => x.UserId,
                        principalTable: "PFPME_USERS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PFPME_USER_TOKENS",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFPME_USER_TOKENS", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_PFPME_USER_TOKENS_PFPME_USERS_UserId",
                        column: x => x.UserId,
                        principalTable: "PFPME_USERS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_CONTRACT_STAND_IDE_SMART_CONTRACT",
                schema: "dbo",
                table: "PFPME_CONTRACT_STAND",
                column: "IDE_SMART_CONTRACT");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_FRACTN_TOKEN_COD_STAT",
                schema: "dbo",
                table: "PFPME_FRACTN_TOKEN",
                column: "COD_STAT");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_FRACTN_TOKEN_IDE_TOKEN",
                schema: "dbo",
                table: "PFPME_FRACTN_TOKEN",
                column: "IDE_TOKEN");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_FRACTNMNT_TOKEN_IDE_TOKEN",
                schema: "dbo",
                table: "PFPME_FRACTNMNT_TOKEN",
                column: "IDE_TOKEN");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_JUSTIFICATIF_ProprietaireId",
                schema: "dbo",
                table: "PFPME_JUSTIFICATIF",
                column: "ProprietaireId");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_JUSTIFICATIF_UserId",
                schema: "dbo",
                table: "PFPME_JUSTIFICATIF",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_PME_ACTIF_COD_STAT",
                schema: "dbo",
                table: "PFPME_PME_ACTIF",
                column: "COD_STAT");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_PME_ACTIF_IDE_GARNT",
                schema: "dbo",
                table: "PFPME_PME_ACTIF",
                column: "IDE_GARNT");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_PME_ACTIF_IDE_PME",
                schema: "dbo",
                table: "PFPME_PME_ACTIF",
                column: "IDE_PME");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_PME_ACTIF_IDE_SMART_CONTRACT",
                schema: "dbo",
                table: "PFPME_PME_ACTIF",
                column: "IDE_SMART_CONTRACT");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_PME_ACTIF_IDE_TYPE_ACTIF",
                schema: "dbo",
                table: "PFPME_PME_ACTIF",
                column: "IDE_TYPE_ACTIF");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_PROPRIT_COD_STAT",
                schema: "dbo",
                table: "PFPME_PROPRIT",
                column: "COD_STAT");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_PROPRIT_IDE_SECTEUR_ACTIVT",
                schema: "dbo",
                table: "PFPME_PROPRIT",
                column: "IDE_SECTEUR_ACTIVT");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_PROPRIT_IDE_TYPE_PROPRIT",
                schema: "dbo",
                table: "PFPME_PROPRIT",
                column: "IDE_TYPE_PROPRIT");

            migrationBuilder.CreateIndex(
                name: "UN_NUM_FISCAL",
                schema: "dbo",
                table: "PFPME_PROPRIT",
                column: "NUM_FISCAL",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_PROPRIT_TOKEN_COD_STAT",
                schema: "dbo",
                table: "PFPME_PROPRIT_TOKEN",
                column: "COD_STAT");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_PROPRIT_TOKEN_IDE_FRACTN_TOKEN",
                schema: "dbo",
                table: "PFPME_PROPRIT_TOKEN",
                column: "IDE_FRACTN_TOKEN");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_PROPRIT_TOKEN_IDE_PROPRIT",
                schema: "dbo",
                table: "PFPME_PROPRIT_TOKEN",
                column: "IDE_PROPRIT");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_PROPRIT_TOKEN_IDE_TOKEN",
                schema: "dbo",
                table: "PFPME_PROPRIT_TOKEN",
                column: "IDE_TOKEN");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_ROLE_CLAIMS_RoleId",
                table: "PFPME_ROLE_CLAIMS",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "PFPME_ROLES",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_SECTEUR_ACTIVT_COD_STAT",
                schema: "dbo",
                table: "PFPME_SECTEUR_ACTIVT",
                column: "COD_STAT");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_SMART_CONTRACT_IDE_CONTRACT_ORIGIN",
                schema: "dbo",
                table: "PFPME_SMART_CONTRACT",
                column: "IDE_CONTRACT_ORIGIN",
                unique: true,
                filter: "[IDE_CONTRACT_ORIGIN] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UN_CONTRACT_ADRES",
                schema: "dbo",
                table: "PFPME_SMART_CONTRACT",
                column: "CONTRACT_ADRES",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_TOKEN_COD_STAT",
                schema: "dbo",
                table: "PFPME_TOKEN",
                column: "COD_STAT");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_TOKEN_IDE_SMART_CONTRACT",
                schema: "dbo",
                table: "PFPME_TOKEN",
                column: "IDE_SMART_CONTRACT");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_TRANS_ACTIF_IDE_PME_ACTIF",
                schema: "dbo",
                table: "PFPME_TRANS_ACTIF",
                column: "IDE_PME_ACTIF");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_TRANS_ACTIF_TYPE_TRANS",
                schema: "dbo",
                table: "PFPME_TRANS_ACTIF",
                column: "TYPE_TRANS");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_TYPE_ACTIF_OBJ_TYPE",
                schema: "dbo",
                table: "PFPME_TYPE_ACTIF",
                column: "OBJ_TYPE");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_USER_CLAIMS_UserId",
                table: "PFPME_USER_CLAIMS",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_USER_LOGINS_UserId",
                table: "PFPME_USER_LOGINS",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_USER_ROLES_RoleId",
                table: "PFPME_USER_ROLES",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "PFPME_USERS",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_PFPME_USERS_PFPmePropritId",
                table: "PFPME_USERS",
                column: "PFPmePropritId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "PFPME_USERS",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PFPME_CONTRACT_STAND",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PFPME_FRACTNMNT_TOKEN",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PFPME_JUSTIFICATIF",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PFPME_PARMT_BLKCHN",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PFPME_PROPRIT_TOKEN",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PFPME_ROLE_CLAIMS");

            migrationBuilder.DropTable(
                name: "PFPME_TRANS_ACTIF",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PFPME_USER_CLAIMS");

            migrationBuilder.DropTable(
                name: "PFPME_USER_LOGINS");

            migrationBuilder.DropTable(
                name: "PFPME_USER_ROLES");

            migrationBuilder.DropTable(
                name: "PFPME_USER_TOKENS");

            migrationBuilder.DropTable(
                name: "PFPME_FRACTN_TOKEN",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PFPME_PME_ACTIF",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PFPME_ROLES");

            migrationBuilder.DropTable(
                name: "PFPME_USERS");

            migrationBuilder.DropTable(
                name: "PFPME_TOKEN",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PFPME_TYPE_ACTIF",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PFPME_PROPRIT",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PFPME_SMART_CONTRACT",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PFPME_SECTEUR_ACTIVT",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PFPME_TYPE_PROPRIT",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "PFPME_PARMT_STAT",
                schema: "dbo");
        }
    }
}
