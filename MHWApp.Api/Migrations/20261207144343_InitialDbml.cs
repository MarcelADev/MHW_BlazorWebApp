using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MHWApp.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialDbml : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ArmorBonuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArmorBonuses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IsApproved = table.Column<bool>(type: "INTEGER", nullable: false),
                    PreferredColorScheme = table.Column<int>(type: "INTEGER", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BaseMonsterMaterials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BaseMonsterMaterials", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    DisplayOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    Type = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GameExtensions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameExtensions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MaterialIcons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: true),
                    Image = table.Column<byte[]>(type: "BLOB", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialIcons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: true),
                    MaxDays = table.Column<int>(type: "INTEGER", nullable: true),
                    DayCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sessions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WeaponTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeaponTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<int>(type: "INTEGER", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    RoleId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArmorSets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false),
                    BonusId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArmorSets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArmorSets_ArmorBonuses_BonusId",
                        column: x => x.BonusId,
                        principalTable: "ArmorBonuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ArmorSets_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MiscCategories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MiscCategories", x => x.CategoryId);
                    table.ForeignKey(
                        name: "FK_MiscCategories_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Monsters",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false),
                    EvolutionOf = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Monsters", x => x.CategoryId);
                    table.ForeignKey(
                        name: "FK_Monsters_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Monsters_Monsters_EvolutionOf",
                        column: x => x.EvolutionOf,
                        principalTable: "Monsters",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GameExtensionCategories",
                columns: table => new
                {
                    GameExtensionId = table.Column<int>(type: "INTEGER", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameExtensionCategories", x => new { x.GameExtensionId, x.CategoryId });
                    table.ForeignKey(
                        name: "FK_GameExtensionCategories_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GameExtensionCategories_GameExtensions_GameExtensionId",
                        column: x => x.GameExtensionId,
                        principalTable: "GameExtensions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Materials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Type = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    IconId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Materials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Materials_MaterialIcons_IconId",
                        column: x => x.IconId,
                        principalTable: "MaterialIcons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GameExtensionWeaponTypes",
                columns: table => new
                {
                    GameExtensionId = table.Column<int>(type: "INTEGER", nullable: false),
                    WeaponTypeId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameExtensionWeaponTypes", x => new { x.GameExtensionId, x.WeaponTypeId });
                    table.ForeignKey(
                        name: "FK_GameExtensionWeaponTypes_GameExtensions_GameExtensionId",
                        column: x => x.GameExtensionId,
                        principalTable: "GameExtensions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GameExtensionWeaponTypes_WeaponTypes_WeaponTypeId",
                        column: x => x.WeaponTypeId,
                        principalTable: "WeaponTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Hunters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    SessionId = table.Column<int>(type: "INTEGER", nullable: false),
                    WeaponTypeId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hunters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hunters_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Hunters_Sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Hunters_WeaponTypes_WeaponTypeId",
                        column: x => x.WeaponTypeId,
                        principalTable: "WeaponTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Weapons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false),
                    WeaponTypeId = table.Column<int>(type: "INTEGER", nullable: false),
                    PredecessorId = table.Column<int>(type: "INTEGER", nullable: true),
                    WeaponTier = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Weapons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Weapons_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Weapons_WeaponTypes_WeaponTypeId",
                        column: x => x.WeaponTypeId,
                        principalTable: "WeaponTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Weapons_Weapons_PredecessorId",
                        column: x => x.PredecessorId,
                        principalTable: "Weapons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Armors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ArmorSetId = table.Column<int>(type: "INTEGER", nullable: false),
                    BonusId = table.Column<int>(type: "INTEGER", nullable: true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Armors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Armors_ArmorBonuses_BonusId",
                        column: x => x.BonusId,
                        principalTable: "ArmorBonuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Armors_ArmorSets_ArmorSetId",
                        column: x => x.ArmorSetId,
                        principalTable: "ArmorSets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LootTables",
                columns: table => new
                {
                    MonsterId = table.Column<int>(type: "INTEGER", nullable: false),
                    Difficulty = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 1),
                    One = table.Column<int>(type: "INTEGER", nullable: false),
                    Two = table.Column<int>(type: "INTEGER", nullable: false),
                    Three = table.Column<int>(type: "INTEGER", nullable: false),
                    Four = table.Column<int>(type: "INTEGER", nullable: false),
                    Five = table.Column<int>(type: "INTEGER", nullable: false),
                    Six = table.Column<int>(type: "INTEGER", nullable: false),
                    Seven = table.Column<int>(type: "INTEGER", nullable: false),
                    Eight = table.Column<int>(type: "INTEGER", nullable: false),
                    Nine = table.Column<int>(type: "INTEGER", nullable: false),
                    Ten = table.Column<int>(type: "INTEGER", nullable: false),
                    Eleven = table.Column<int>(type: "INTEGER", nullable: false),
                    Twelve = table.Column<int>(type: "INTEGER", nullable: false),
                    HeadBroken = table.Column<int>(type: "INTEGER", nullable: false),
                    LegBroken = table.Column<int>(type: "INTEGER", nullable: false),
                    TailBroken = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LootTables", x => new { x.MonsterId, x.Difficulty });
                    table.ForeignKey(
                        name: "FK_LootTables_Materials_Eight",
                        column: x => x.Eight,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LootTables_Materials_Eleven",
                        column: x => x.Eleven,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LootTables_Materials_Five",
                        column: x => x.Five,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LootTables_Materials_Four",
                        column: x => x.Four,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LootTables_Materials_HeadBroken",
                        column: x => x.HeadBroken,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LootTables_Materials_LegBroken",
                        column: x => x.LegBroken,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LootTables_Materials_Nine",
                        column: x => x.Nine,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LootTables_Materials_One",
                        column: x => x.One,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LootTables_Materials_Seven",
                        column: x => x.Seven,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LootTables_Materials_Six",
                        column: x => x.Six,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LootTables_Materials_TailBroken",
                        column: x => x.TailBroken,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LootTables_Materials_Ten",
                        column: x => x.Ten,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LootTables_Materials_Three",
                        column: x => x.Three,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LootTables_Materials_Twelve",
                        column: x => x.Twelve,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LootTables_Materials_Two",
                        column: x => x.Two,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LootTables_Monsters_MonsterId",
                        column: x => x.MonsterId,
                        principalTable: "Monsters",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MiscMaterials",
                columns: table => new
                {
                    MaterialId = table.Column<int>(type: "INTEGER", nullable: false),
                    MiscCategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MiscMaterials", x => x.MaterialId);
                    table.ForeignKey(
                        name: "FK_MiscMaterials_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MiscMaterials_MiscCategories_MiscCategoryId",
                        column: x => x.MiscCategoryId,
                        principalTable: "MiscCategories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MonsterMaterials",
                columns: table => new
                {
                    MaterialId = table.Column<int>(type: "INTEGER", nullable: false),
                    MonsterId = table.Column<int>(type: "INTEGER", nullable: false),
                    BaseMonsterMaterialId = table.Column<int>(type: "INTEGER", nullable: false),
                    IsInheritedMaterial = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonsterMaterials", x => x.MaterialId);
                    table.ForeignKey(
                        name: "FK_MonsterMaterials_BaseMonsterMaterials_BaseMonsterMaterialId",
                        column: x => x.BaseMonsterMaterialId,
                        principalTable: "BaseMonsterMaterials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MonsterMaterials_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MonsterMaterials_Monsters_MonsterId",
                        column: x => x.MonsterId,
                        principalTable: "Monsters",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SharedMonsterMaterials",
                columns: table => new
                {
                    MaterialId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SharedMonsterMaterials", x => x.MaterialId);
                    table.ForeignKey(
                        name: "FK_SharedMonsterMaterials_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HunterMaterials",
                columns: table => new
                {
                    HunterId = table.Column<int>(type: "INTEGER", nullable: false),
                    MaterialId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HunterMaterials", x => new { x.HunterId, x.MaterialId });
                    table.ForeignKey(
                        name: "FK_HunterMaterials_Hunters_HunterId",
                        column: x => x.HunterId,
                        principalTable: "Hunters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HunterMaterials_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HunterWeapons",
                columns: table => new
                {
                    HunterId = table.Column<int>(type: "INTEGER", nullable: false),
                    WeaponId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HunterWeapons", x => new { x.HunterId, x.WeaponId });
                    table.ForeignKey(
                        name: "FK_HunterWeapons_Hunters_HunterId",
                        column: x => x.HunterId,
                        principalTable: "Hunters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HunterWeapons_Weapons_WeaponId",
                        column: x => x.WeaponId,
                        principalTable: "Weapons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WeaponMaterials",
                columns: table => new
                {
                    WeaponId = table.Column<int>(type: "INTEGER", nullable: false),
                    MaterialId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeaponMaterials", x => new { x.WeaponId, x.MaterialId });
                    table.ForeignKey(
                        name: "FK_WeaponMaterials_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WeaponMaterials_Weapons_WeaponId",
                        column: x => x.WeaponId,
                        principalTable: "Weapons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArmorMaterials",
                columns: table => new
                {
                    ArmorId = table.Column<int>(type: "INTEGER", nullable: false),
                    MaterialId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArmorMaterials", x => new { x.ArmorId, x.MaterialId });
                    table.ForeignKey(
                        name: "FK_ArmorMaterials_Armors_ArmorId",
                        column: x => x.ArmorId,
                        principalTable: "Armors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ArmorMaterials_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HunterArmors",
                columns: table => new
                {
                    HunterId = table.Column<int>(type: "INTEGER", nullable: false),
                    ArmorId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HunterArmors", x => new { x.HunterId, x.ArmorId });
                    table.ForeignKey(
                        name: "FK_HunterArmors_Armors_ArmorId",
                        column: x => x.ArmorId,
                        principalTable: "Armors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HunterArmors_Hunters_HunterId",
                        column: x => x.HunterId,
                        principalTable: "Hunters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GameExtensionMiscMaterials",
                columns: table => new
                {
                    GameExtensionId = table.Column<int>(type: "INTEGER", nullable: false),
                    MiscellaneousMaterialId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameExtensionMiscMaterials", x => new { x.GameExtensionId, x.MiscellaneousMaterialId });
                    table.ForeignKey(
                        name: "FK_GameExtensionMiscMaterials_GameExtensions_GameExtensionId",
                        column: x => x.GameExtensionId,
                        principalTable: "GameExtensions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GameExtensionMiscMaterials_MiscMaterials_MiscellaneousMaterialId",
                        column: x => x.MiscellaneousMaterialId,
                        principalTable: "MiscMaterials",
                        principalColumn: "MaterialId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MonsterSharedMonsterMaterials",
                columns: table => new
                {
                    MonsterId = table.Column<int>(type: "INTEGER", nullable: false),
                    SharedMonsterMaterialId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonsterSharedMonsterMaterials", x => new { x.MonsterId, x.SharedMonsterMaterialId });
                    table.ForeignKey(
                        name: "FK_MonsterSharedMonsterMaterials_Monsters_MonsterId",
                        column: x => x.MonsterId,
                        principalTable: "Monsters",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MonsterSharedMonsterMaterials_SharedMonsterMaterials_SharedMonsterMaterialId",
                        column: x => x.SharedMonsterMaterialId,
                        principalTable: "SharedMonsterMaterials",
                        principalColumn: "MaterialId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "WeaponTypes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Great Sword" },
                    { 2, "Long Sword" },
                    { 3, "Sword and Shield" },
                    { 4, "Dual Blades" },
                    { 5, "Hammer" },
                    { 6, "Hunting Horn" },
                    { 7, "Lance" },
                    { 8, "Gunlance" },
                    { 9, "Switch Axe" },
                    { 10, "Charge Blade" },
                    { 11, "Insect Glaive" },
                    { 12, "Light Bowgun" },
                    { 13, "Heavy Bowgun" },
                    { 14, "Bow" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArmorMaterials_MaterialId",
                table: "ArmorMaterials",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_Armors_ArmorSetId",
                table: "Armors",
                column: "ArmorSetId");

            migrationBuilder.CreateIndex(
                name: "IX_Armors_BonusId",
                table: "Armors",
                column: "BonusId");

            migrationBuilder.CreateIndex(
                name: "IX_ArmorSets_BonusId",
                table: "ArmorSets",
                column: "BonusId");

            migrationBuilder.CreateIndex(
                name: "IX_ArmorSets_CategoryId",
                table: "ArmorSets",
                column: "CategoryId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GameExtensionCategories_CategoryId",
                table: "GameExtensionCategories",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_GameExtensionMiscMaterials_MiscellaneousMaterialId",
                table: "GameExtensionMiscMaterials",
                column: "MiscellaneousMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_GameExtensionWeaponTypes_WeaponTypeId",
                table: "GameExtensionWeaponTypes",
                column: "WeaponTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HunterArmors_ArmorId",
                table: "HunterArmors",
                column: "ArmorId");

            migrationBuilder.CreateIndex(
                name: "IX_HunterMaterials_MaterialId",
                table: "HunterMaterials",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_Hunters_SessionId",
                table: "Hunters",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_Hunters_UserId",
                table: "Hunters",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Hunters_WeaponTypeId",
                table: "Hunters",
                column: "WeaponTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_HunterWeapons_WeaponId",
                table: "HunterWeapons",
                column: "WeaponId");

            migrationBuilder.CreateIndex(
                name: "IX_LootTables_Eight",
                table: "LootTables",
                column: "Eight");

            migrationBuilder.CreateIndex(
                name: "IX_LootTables_Eleven",
                table: "LootTables",
                column: "Eleven");

            migrationBuilder.CreateIndex(
                name: "IX_LootTables_Five",
                table: "LootTables",
                column: "Five");

            migrationBuilder.CreateIndex(
                name: "IX_LootTables_Four",
                table: "LootTables",
                column: "Four");

            migrationBuilder.CreateIndex(
                name: "IX_LootTables_HeadBroken",
                table: "LootTables",
                column: "HeadBroken");

            migrationBuilder.CreateIndex(
                name: "IX_LootTables_LegBroken",
                table: "LootTables",
                column: "LegBroken");

            migrationBuilder.CreateIndex(
                name: "IX_LootTables_Nine",
                table: "LootTables",
                column: "Nine");

            migrationBuilder.CreateIndex(
                name: "IX_LootTables_One",
                table: "LootTables",
                column: "One");

            migrationBuilder.CreateIndex(
                name: "IX_LootTables_Seven",
                table: "LootTables",
                column: "Seven");

            migrationBuilder.CreateIndex(
                name: "IX_LootTables_Six",
                table: "LootTables",
                column: "Six");

            migrationBuilder.CreateIndex(
                name: "IX_LootTables_TailBroken",
                table: "LootTables",
                column: "TailBroken");

            migrationBuilder.CreateIndex(
                name: "IX_LootTables_Ten",
                table: "LootTables",
                column: "Ten");

            migrationBuilder.CreateIndex(
                name: "IX_LootTables_Three",
                table: "LootTables",
                column: "Three");

            migrationBuilder.CreateIndex(
                name: "IX_LootTables_Twelve",
                table: "LootTables",
                column: "Twelve");

            migrationBuilder.CreateIndex(
                name: "IX_LootTables_Two",
                table: "LootTables",
                column: "Two");

            migrationBuilder.CreateIndex(
                name: "IX_Materials_IconId",
                table: "Materials",
                column: "IconId");

            migrationBuilder.CreateIndex(
                name: "IX_MiscMaterials_MiscCategoryId",
                table: "MiscMaterials",
                column: "MiscCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MonsterMaterials_BaseMonsterMaterialId",
                table: "MonsterMaterials",
                column: "BaseMonsterMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_MonsterMaterials_MonsterId_BaseMonsterMaterialId",
                table: "MonsterMaterials",
                columns: new[] { "MonsterId", "BaseMonsterMaterialId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Monsters_EvolutionOf",
                table: "Monsters",
                column: "EvolutionOf");

            migrationBuilder.CreateIndex(
                name: "IX_MonsterSharedMonsterMaterials_SharedMonsterMaterialId",
                table: "MonsterSharedMonsterMaterials",
                column: "SharedMonsterMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_WeaponMaterials_MaterialId",
                table: "WeaponMaterials",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_Weapons_CategoryId",
                table: "Weapons",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Weapons_PredecessorId",
                table: "Weapons",
                column: "PredecessorId");

            migrationBuilder.CreateIndex(
                name: "IX_Weapons_WeaponTypeId",
                table: "Weapons",
                column: "WeaponTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArmorMaterials");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "GameExtensionCategories");

            migrationBuilder.DropTable(
                name: "GameExtensionMiscMaterials");

            migrationBuilder.DropTable(
                name: "GameExtensionWeaponTypes");

            migrationBuilder.DropTable(
                name: "HunterArmors");

            migrationBuilder.DropTable(
                name: "HunterMaterials");

            migrationBuilder.DropTable(
                name: "HunterWeapons");

            migrationBuilder.DropTable(
                name: "LootTables");

            migrationBuilder.DropTable(
                name: "MonsterMaterials");

            migrationBuilder.DropTable(
                name: "MonsterSharedMonsterMaterials");

            migrationBuilder.DropTable(
                name: "WeaponMaterials");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "MiscMaterials");

            migrationBuilder.DropTable(
                name: "GameExtensions");

            migrationBuilder.DropTable(
                name: "Armors");

            migrationBuilder.DropTable(
                name: "Hunters");

            migrationBuilder.DropTable(
                name: "BaseMonsterMaterials");

            migrationBuilder.DropTable(
                name: "Monsters");

            migrationBuilder.DropTable(
                name: "SharedMonsterMaterials");

            migrationBuilder.DropTable(
                name: "Weapons");

            migrationBuilder.DropTable(
                name: "MiscCategories");

            migrationBuilder.DropTable(
                name: "ArmorSets");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Sessions");

            migrationBuilder.DropTable(
                name: "Materials");

            migrationBuilder.DropTable(
                name: "WeaponTypes");

            migrationBuilder.DropTable(
                name: "ArmorBonuses");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "MaterialIcons");
        }
    }
}
