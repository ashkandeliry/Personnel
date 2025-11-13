using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PersonelManagement.Core.Model.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AssetRole_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    RoleId = table.Column<long>(type: "bigint", nullable: false),
                    AssetTypeId = table.Column<long>(type: "bigint", nullable: false),
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetRole_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AssetType",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<long>(type: "bigint", nullable: true),
                    KeyName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Value = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DefaultUrlToOpen = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DefaultUrlToEdit = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Type = table.Column<int>(type: "int", nullable: true),
                    FormRelationType = table.Column<int>(type: "int", nullable: true),
                    IsInCartable = table.Column<bool>(type: "bit", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dnn_RadakaBase_AssetType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AssetType_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: true),
                    ParentId = table.Column<long>(type: "bigint", nullable: true),
                    KeyName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Value = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DefaultUrlToOpen = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DefaultUrlToEdit = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Type = table.Column<int>(type: "int", nullable: true),
                    FormRelationType = table.Column<int>(type: "int", nullable: true),
                    IsInCartable = table.Column<bool>(type: "bit", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dnn_RadakaBase_AssetType_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Document_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    DocumentTypeId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    FileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Document_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DocumentType",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<int>(type: "int", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DocumentType_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<int>(type: "int", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentType_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LocationType",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LocationType_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocationType_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Organization_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalCode = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    RegisterNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    RegisterDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tell = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogoUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Link = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IndustryId = table.Column<int>(type: "int", nullable: true),
                    EconomicCode = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: true),
                    Email = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    AttachmenFiletUrl = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    IsChartLinkActive = table.Column<bool>(type: "bit", nullable: true),
                    EmployeeNumber = table.Column<int>(type: "int", nullable: true),
                    Vision = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrgCategoryId = table.Column<int>(type: "int", nullable: true),
                    Mission = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PublicChartLink = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    PackageId = table.Column<int>(type: "int", nullable: true),
                    PackageExpirationDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DefaultOrgPlaceId = table.Column<int>(type: "int", nullable: true),
                    EmailImap = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EmailPort = table.Column<int>(type: "int", nullable: true),
                    EmailUserName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    EmailPassword = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    EmployeeRangeNumber = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    AssessmentCycleDays = table.Column<int>(type: "int", nullable: true),
                    IsHolding = table.Column<bool>(type: "bit", nullable: true),
                    HrResponsibleUserId = table.Column<int>(type: "int", nullable: true),
                    SmsLeft = table.Column<int>(type: "int", nullable: true),
                    Token = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CEOId = table.Column<int>(type: "int", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organization_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrganizationLocations_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    OrganizationId = table.Column<long>(type: "bigint", nullable: false),
                    AttachmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: true),
                    ManagerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Lat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Lang = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationLocations_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Package",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaxUserNumber = table.Column<int>(type: "int", nullable: false),
                    MaxAdminNumber = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<int>(type: "int", nullable: false),
                    MonthsDuration = table.Column<int>(type: "int", nullable: false),
                    MaxJobIdNumber = table.Column<int>(type: "int", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Package_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaxUserNumber = table.Column<int>(type: "int", nullable: false),
                    MaxAdminNumber = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<int>(type: "int", nullable: false),
                    MonthsDuration = table.Column<int>(type: "int", nullable: false),
                    MaxJobIdNumber = table.Column<int>(type: "int", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Package_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PackageRole_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    RoleId = table.Column<long>(type: "bigint", nullable: false),
                    PackageId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageRole_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PendingUser",
                columns: table => new
                {
                    Username = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    UserData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpireDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    OtpCode = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "PermissionRole",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<long>(type: "bigint", nullable: true),
                    KeyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionRole", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PermissionRole_PermissionRole_ParentId",
                        column: x => x.ParentId,
                        principalTable: "PermissionRole",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PermissionRole_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: true),
                    ParentId = table.Column<long>(type: "bigint", nullable: true),
                    KeyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersianName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionRole_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Position_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: true),
                    ParentId = table.Column<long>(type: "bigint", nullable: true),
                    OrganizationId = table.Column<long>(type: "bigint", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: true),
                    Color = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    JobId = table.Column<long>(type: "bigint", nullable: true),
                    isCollapse = table.Column<bool>(type: "bit", nullable: true),
                    PositionType = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Level = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true),
                    JobName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Position_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Skill",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentSkillId = table.Column<int>(type: "int", nullable: true),
                    SkillType = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skill", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Skill_Log",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentSkillId = table.Column<int>(type: "int", nullable: true),
                    SkillType = table.Column<byte>(type: "tinyint", nullable: false),
                    RecordId = table.Column<int>(type: "int", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skill_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SocialMedia",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SocialMedia", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SocialMedia_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SocialMedia_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Token",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    IssuDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ExpireDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    JWTToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Token", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserAccessLevels_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    LevelType = table.Column<byte>(type: "tinyint", nullable: true),
                    UserOrganizationId = table.Column<int>(type: "int", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAccessLevels_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserAchivement_Log",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    AttachmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAchivement_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserContract_Log",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    RecordId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserContract_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserCourse_Log",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Duration = table.Column<int>(type: "int", nullable: true),
                    CenterName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Year = table.Column<int>(type: "int", nullable: true),
                    FileId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    GradeValueType = table.Column<byte>(type: "tinyint", nullable: true),
                    FromNumber = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    ToNumber = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecordId = table.Column<int>(type: "int", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserCourse_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserDetail_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Biography = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StateNavigationId = table.Column<int>(type: "int", nullable: true),
                    NotificationByEmail = table.Column<bool>(type: "bit", nullable: true),
                    NotificationByPanel = table.Column<bool>(type: "bit", nullable: true),
                    NotificationBySms = table.Column<bool>(type: "bit", nullable: true),
                    SendUserAndPass = table.Column<bool>(type: "bit", nullable: true),
                    SignatureId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CoverLetterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ResumeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    VoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IndustryNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PlaceOfIssueCityId = table.Column<int>(type: "int", nullable: true),
                    YearExperience = table.Column<int>(type: "int", nullable: true),
                    AdaptationWithOldCompanies = table.Column<byte>(type: "tinyint", nullable: true),
                    AdaptationWithCurrentCompanies = table.Column<byte>(type: "tinyint", nullable: true),
                    AdaptationWithLowerSalary = table.Column<byte>(type: "tinyint", nullable: true),
                    AdaptationDistanceLimit = table.Column<int>(type: "int", nullable: true),
                    MaxDegree = table.Column<int>(type: "int", nullable: true),
                    AdaptationWithCompanyPersonalMin = table.Column<int>(type: "int", nullable: true),
                    AdaptationWithCompanyPersonalMax = table.Column<int>(type: "int", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDetail_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserEducation_Log",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    DegreeLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UniversityType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThesisTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FromYear = table.Column<DateTime>(type: "datetime", nullable: false),
                    ToYear = table.Column<DateTime>(type: "datetime", nullable: false),
                    Province = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EducationalInstitution = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FieldOfStudy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GPA = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserEducation_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserHealthRecord_Log",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DrugAddiction = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Smooking = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BloodType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GastrointestinalDisease = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AlcholConsumption = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MusculoskeletalDisease = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MentalHealthCondition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BloodSugarLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VitaminDLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BloodPressure = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LiverEnzemStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Audiomentry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BreathTest = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VisionTest = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ECG = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BloodLipidLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BloodIronLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecordId = table.Column<int>(type: "int", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "UserJobs_Log",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    Industry = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActiveYet = table.Column<bool>(type: "bit", nullable: false),
                    WorkSampleFileId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Province = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JobGroup = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsFullTime = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RecordId = table.Column<int>(type: "int", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserJobs_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserOrganization_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    OrganizationId = table.Column<long>(type: "bigint", nullable: true),
                    ExpirationDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ExtraGrade = table.Column<int>(type: "int", nullable: true),
                    ExtraGradeExpiration = table.Column<DateTime>(type: "datetime", nullable: true),
                    MaximumFloatingGrade = table.Column<int>(type: "int", nullable: true),
                    OrganizationScaleId = table.Column<int>(type: "int", nullable: true),
                    JobSimilarityScore = table.Column<int>(type: "int", nullable: true),
                    OrganizationSizeScore = table.Column<int>(type: "int", nullable: true),
                    RemainingLeave = table.Column<int>(type: "int", nullable: true),
                    InsuranceId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IsAdmin = table.Column<bool>(type: "bit", nullable: true),
                    DefaultOrganizationId = table.Column<int>(type: "int", nullable: true),
                    PersonnelCode = table.Column<int>(type: "int", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserOrganization_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserPosition_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    PositionId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPosition_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserRelations",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserIdFirstSide = table.Column<long>(type: "bigint", nullable: false),
                    UserIdSecondSide = table.Column<long>(type: "bigint", nullable: false),
                    RelationType = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRelations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserRelations_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    UserIdFirstSide = table.Column<long>(type: "bigint", nullable: false),
                    UserIdSecondSide = table.Column<long>(type: "bigint", nullable: false),
                    RelationType = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRelations_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsSuperUser = table.Column<bool>(type: "bit", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NationalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: true),
                    BirthDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    PanelStatus = table.Column<int>(type: "int", nullable: true),
                    FatherName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserType = table.Column<int>(type: "int", nullable: true),
                    IsForeign = table.Column<bool>(type: "bit", nullable: true),
                    Tell = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Mobile = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    MaritalStatusId = table.Column<int>(type: "int", nullable: true),
                    MilitaryStatusId = table.Column<int>(type: "int", nullable: true),
                    RequiredChangePassword = table.Column<bool>(type: "bit", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PasswordResetToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PasswordExpiration = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    DefaultOrganizationId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Users_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsSuperUser = table.Column<bool>(type: "bit", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    NationalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: true),
                    BirthDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    PanelStatus = table.Column<int>(type: "int", nullable: true),
                    FatherName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserType = table.Column<int>(type: "int", nullable: true),
                    IsForeign = table.Column<bool>(type: "bit", nullable: true),
                    Tell = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Mobile = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    MaritalStatusId = table.Column<int>(type: "int", nullable: true),
                    MilitaryStatusId = table.Column<int>(type: "int", nullable: true),
                    RequiredChangePassword = table.Column<bool>(type: "bit", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PasswordResetToken = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PasswordExpiration = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserSkill_Log",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    SkillId = table.Column<int>(type: "int", nullable: false),
                    Level = table.Column<byte[]>(type: "varbinary(1)", maxLength: 1, nullable: false),
                    Grade = table.Column<int>(type: "int", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSkill_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UsersLocations_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationTypeId = table.Column<int>(type: "int", nullable: true),
                    Lat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Lang = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsersLocations_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UsersSatisfactions_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    SatisfactionType = table.Column<byte>(type: "tinyint", nullable: false),
                    OrganizationId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsersSatisfactions_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UsersSocialMedia_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecordId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    SocialMediaId = table.Column<long>(type: "bigint", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsersSocialMedia_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AssetRole",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<long>(type: "bigint", nullable: false),
                    AssetTypeId = table.Column<long>(type: "bigint", nullable: false),
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssetRole", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssetRole_AssetType",
                        column: x => x.AssetTypeId,
                        principalTable: "AssetType",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Organization",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalCode = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    RegisterNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    RegisterDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tell = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LogoUrl = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Link = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IndustryId = table.Column<int>(type: "int", nullable: true),
                    EconomicCode = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: true),
                    Email = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: true),
                    AttachmenFiletUrl = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    IsChartLinkActive = table.Column<bool>(type: "bit", nullable: true),
                    EmployeeNumber = table.Column<int>(type: "int", nullable: true),
                    Vision = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrgCategoryId = table.Column<int>(type: "int", nullable: true),
                    Mission = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PublicChartLink = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    PackageId = table.Column<long>(type: "bigint", nullable: true),
                    PackageExpirationDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DefaultOrgPlaceId = table.Column<int>(type: "int", nullable: true),
                    EmailImap = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EmailPort = table.Column<int>(type: "int", nullable: true),
                    EmailUserName = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    EmailPassword = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    EmployeeRangeNumber = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    AssessmentCycleDays = table.Column<int>(type: "int", nullable: true),
                    IsHolding = table.Column<bool>(type: "bit", nullable: true),
                    HrResponsibleUserId = table.Column<int>(type: "int", nullable: true),
                    SmsLeft = table.Column<int>(type: "int", nullable: true),
                    Token = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CEOId = table.Column<int>(type: "int", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organization", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Organization_Package",
                        column: x => x.PackageId,
                        principalTable: "Package",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PackageRole",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<long>(type: "bigint", nullable: false),
                    PackageId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackageRole", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PackageRole_Package",
                        column: x => x.PackageId,
                        principalTable: "Package",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Document",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentTypeId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    FileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Document", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Document_DocumentType",
                        column: x => x.DocumentTypeId,
                        principalTable: "DocumentType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Document_Users",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "UserAchivement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    AttachmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAchivement", x => x.Id);
                    table.ForeignKey(
                        name: "FK__UserAchiv__UserI__6FB49575",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "UserContract",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserContract", x => x.Id);
                    table.ForeignKey(
                        name: "FK__UserContr__UserI__14E61A24",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "UserCourse",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Duration = table.Column<int>(type: "int", nullable: true),
                    CenterName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Year = table.Column<int>(type: "int", nullable: true),
                    FileId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    GradeValueType = table.Column<byte>(type: "tinyint", nullable: true),
                    FromNumber = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    ToNumber = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserCourse", x => x.Id);
                    table.ForeignKey(
                        name: "FK__UserCours__UserI__6E2152BE",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "UserDetail",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Biography = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StateNavigationId = table.Column<int>(type: "int", nullable: true),
                    NotificationByEmail = table.Column<bool>(type: "bit", nullable: true),
                    NotificationByPanel = table.Column<bool>(type: "bit", nullable: true),
                    NotificationBySms = table.Column<bool>(type: "bit", nullable: true),
                    SendUserAndPass = table.Column<bool>(type: "bit", nullable: true),
                    SignatureId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CoverLetterId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ResumeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    VoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IndustryNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PlaceOfIssueCityId = table.Column<int>(type: "int", nullable: true),
                    YearExperience = table.Column<int>(type: "int", nullable: true),
                    AdaptationWithOldCompanies = table.Column<byte>(type: "tinyint", nullable: true),
                    AdaptationWithCurrentCompanies = table.Column<byte>(type: "tinyint", nullable: true),
                    AdaptationWithLowerSalary = table.Column<byte>(type: "tinyint", nullable: true),
                    AdaptationDistanceLimit = table.Column<int>(type: "int", nullable: true),
                    MaxDegree = table.Column<int>(type: "int", nullable: true),
                    AdaptationWithCompanyPersonalMin = table.Column<int>(type: "int", nullable: true),
                    AdaptationWithCompanyPersonalMax = table.Column<int>(type: "int", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    OtpCode = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserDetail_Users1",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "UserEducation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    DegreeLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UniversityType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ThesisTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FromYear = table.Column<DateTime>(type: "datetime", nullable: false),
                    ToYear = table.Column<DateTime>(type: "datetime", nullable: false),
                    Province = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EducationalInstitution = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FieldOfStudy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GPA = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserEducation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserId_Education",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "UserHealthRecord",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DrugAddiction = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Smooking = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BloodType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GastrointestinalDisease = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AlcholConsumption = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MusculoskeletalDisease = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MentalHealthCondition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BloodSugarLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VitaminDLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BloodPressure = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LiverEnzemStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Audiomentry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BreathTest = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VisionTest = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ECG = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BloodLipidLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BloodIronLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserHealthRecord", x => x.Id);
                    table.ForeignKey(
                        name: "FK__UserHealt__UserI__70FDBF69",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "UserJobs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    Industry = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActiveYet = table.Column<bool>(type: "bit", nullable: false),
                    WorkSampleFileId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Province = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JobGroup = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsFullTime = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    JobId = table.Column<long>(type: "bigint", nullable: true),
                    IsApproved = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserJobs", x => x.Id);
                    table.ForeignKey(
                        name: "FK__UserJobs__UserId__74794A92",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "UserSkill",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    SkillId = table.Column<int>(type: "int", nullable: false),
                    Level = table.Column<byte>(type: "tinyint", nullable: false),
                    Grade = table.Column<int>(type: "int", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSkill", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserId_User",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_UserSkill_Skill",
                        column: x => x.SkillId,
                        principalTable: "Skill",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UsersLocations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationTypeId = table.Column<long>(type: "bigint", nullable: true),
                    Lat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Lang = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsersLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsersLocations_LocationType",
                        column: x => x.LocationTypeId,
                        principalTable: "LocationType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UsersLocations_Users",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "UsersSatisfactions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    SatisfactionType = table.Column<byte>(type: "tinyint", nullable: false),
                    OrganizationId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsersSatisfactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsersSatisfactions_Users",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "UsersSocialMedia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    SocialMediaId = table.Column<long>(type: "bigint", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsersSocialMedia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsersSocialMedia_SocialMedia",
                        column: x => x.SocialMediaId,
                        principalTable: "SocialMedia",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UsersSocialMedia_Users",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "OrganizationLocations",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationId = table.Column<long>(type: "bigint", nullable: false),
                    AttachmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CityId = table.Column<int>(type: "int", nullable: true),
                    ManagerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Lat = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Lang = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationLocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationLocations_Organization",
                        column: x => x.OrganizationId,
                        principalTable: "Organization",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Position",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<long>(type: "bigint", nullable: true),
                    OrganizationId = table.Column<long>(type: "bigint", nullable: true),
                    Type = table.Column<long>(type: "bigint", nullable: true),
                    Color = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    JobId = table.Column<long>(type: "bigint", nullable: true),
                    isCollapse = table.Column<bool>(type: "bit", nullable: true),
                    PositionType = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Level = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true),
                    JobName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Position__3214EC07C7517365", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Position_Organization",
                        column: x => x.OrganizationId,
                        principalTable: "Organization",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserOrganization",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    OrganizationId = table.Column<long>(type: "bigint", nullable: true),
                    ExpirationDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ExtraGrade = table.Column<int>(type: "int", nullable: true),
                    ExtraGradeExpiration = table.Column<DateTime>(type: "datetime", nullable: true),
                    MaximumFloatingGrade = table.Column<int>(type: "int", nullable: true),
                    OrganizationScaleId = table.Column<int>(type: "int", nullable: true),
                    JobSimilarityScore = table.Column<int>(type: "int", nullable: true),
                    OrganizationSizeScore = table.Column<int>(type: "int", nullable: true),
                    RemainingLeave = table.Column<int>(type: "int", nullable: true),
                    InsuranceId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IsAdmin = table.Column<bool>(type: "bit", nullable: true),
                    DefaultOrganizationId = table.Column<int>(type: "int", nullable: true),
                    PersonnelCode = table.Column<int>(type: "int", nullable: true),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserOrganization", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserOrganization_Organization",
                        column: x => x.OrganizationId,
                        principalTable: "Organization",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserOrganization_Users",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserPosition",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    PositionId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__UserPosi__3214EC07D451E995", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPosition_Position_PositionId",
                        column: x => x.PositionId,
                        principalTable: "Position",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserPosition_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserAccessLevels",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LevelType = table.Column<byte>(type: "tinyint", nullable: true),
                    UserOrganizationId = table.Column<long>(type: "bigint", nullable: false),
                    CreatedOnDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreatedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    LastModifiedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModifiedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeletedByUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletedOnDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    RecordStatus = table.Column<byte>(type: "tinyint", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAccessLevels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserAccessLevels_UserOrganization",
                        column: x => x.UserOrganizationId,
                        principalTable: "UserOrganization",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_AssetRole_AssetTypeId",
                table: "AssetRole",
                column: "AssetTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Document_DocumentTypeId",
                table: "Document",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Document_UserId",
                table: "Document",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Organization_PackageId",
                table: "Organization",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationLocations_OrganizationId",
                table: "OrganizationLocations",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_PackageRole_PackageId",
                table: "PackageRole",
                column: "PackageId");

            migrationBuilder.CreateIndex(
                name: "IX_PermissionRole_ParentId",
                table: "PermissionRole",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Position_OrganizationId",
                table: "Position",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccessLevels_UserOrganizationId",
                table: "UserAccessLevels",
                column: "UserOrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAchivement_UserId",
                table: "UserAchivement",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserContract_UserId",
                table: "UserContract",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCourse_UserId",
                table: "UserCourse",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserDetail_StateNavigationId",
                table: "UserDetail",
                column: "StateNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_UserDetail_UserId",
                table: "UserDetail",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserEducation_UserId",
                table: "UserEducation",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserHealthRecord_UserId",
                table: "UserHealthRecord",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserJobs_UserId",
                table: "UserJobs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserOrganization_OrganizationId",
                table: "UserOrganization",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_UserOrganization_UserId",
                table: "UserOrganization",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPosition_PositionId",
                table: "UserPosition",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPosition_UserId",
                table: "UserPosition",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSkill_SkillId",
                table: "UserSkill",
                column: "SkillId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSkill_UserId",
                table: "UserSkill",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UsersLocations_LocationTypeId",
                table: "UsersLocations",
                column: "LocationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_UsersLocations_UserId",
                table: "UsersLocations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UsersSatisfactions_UserId",
                table: "UsersSatisfactions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UsersSocialMedia_SocialMediaId",
                table: "UsersSocialMedia",
                column: "SocialMediaId");

            migrationBuilder.CreateIndex(
                name: "IX_UsersSocialMedia_UserId",
                table: "UsersSocialMedia",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AssetRole");

            migrationBuilder.DropTable(
                name: "AssetRole_Log");

            migrationBuilder.DropTable(
                name: "AssetType_Log");

            migrationBuilder.DropTable(
                name: "Document");

            migrationBuilder.DropTable(
                name: "Document_Log");

            migrationBuilder.DropTable(
                name: "DocumentType_Log");

            migrationBuilder.DropTable(
                name: "LocationType_Log");

            migrationBuilder.DropTable(
                name: "Organization_Log");

            migrationBuilder.DropTable(
                name: "OrganizationLocations");

            migrationBuilder.DropTable(
                name: "OrganizationLocations_Log");

            migrationBuilder.DropTable(
                name: "Package_Log");

            migrationBuilder.DropTable(
                name: "PackageRole");

            migrationBuilder.DropTable(
                name: "PackageRole_Log");

            migrationBuilder.DropTable(
                name: "PendingUser");

            migrationBuilder.DropTable(
                name: "PermissionRole");

            migrationBuilder.DropTable(
                name: "PermissionRole_Log");

            migrationBuilder.DropTable(
                name: "Position_Log");

            migrationBuilder.DropTable(
                name: "Skill_Log");

            migrationBuilder.DropTable(
                name: "SocialMedia_Log");

            migrationBuilder.DropTable(
                name: "Token");

            migrationBuilder.DropTable(
                name: "UserAccessLevels");

            migrationBuilder.DropTable(
                name: "UserAccessLevels_Log");

            migrationBuilder.DropTable(
                name: "UserAchivement");

            migrationBuilder.DropTable(
                name: "UserAchivement_Log");

            migrationBuilder.DropTable(
                name: "UserContract");

            migrationBuilder.DropTable(
                name: "UserContract_Log");

            migrationBuilder.DropTable(
                name: "UserCourse");

            migrationBuilder.DropTable(
                name: "UserCourse_Log");

            migrationBuilder.DropTable(
                name: "UserDetail");

            migrationBuilder.DropTable(
                name: "UserDetail_Log");

            migrationBuilder.DropTable(
                name: "UserEducation");

            migrationBuilder.DropTable(
                name: "UserEducation_Log");

            migrationBuilder.DropTable(
                name: "UserHealthRecord");

            migrationBuilder.DropTable(
                name: "UserHealthRecord_Log");

            migrationBuilder.DropTable(
                name: "UserJobs");

            migrationBuilder.DropTable(
                name: "UserJobs_Log");

            migrationBuilder.DropTable(
                name: "UserOrganization_Log");

            migrationBuilder.DropTable(
                name: "UserPosition");

            migrationBuilder.DropTable(
                name: "UserPosition_Log");

            migrationBuilder.DropTable(
                name: "UserRelations");

            migrationBuilder.DropTable(
                name: "UserRelations_Log");

            migrationBuilder.DropTable(
                name: "Users_Log");

            migrationBuilder.DropTable(
                name: "UserSkill");

            migrationBuilder.DropTable(
                name: "UserSkill_Log");

            migrationBuilder.DropTable(
                name: "UsersLocations");

            migrationBuilder.DropTable(
                name: "UsersLocations_Log");

            migrationBuilder.DropTable(
                name: "UsersSatisfactions");

            migrationBuilder.DropTable(
                name: "UsersSatisfactions_Log");

            migrationBuilder.DropTable(
                name: "UsersSocialMedia");

            migrationBuilder.DropTable(
                name: "UsersSocialMedia_Log");

            migrationBuilder.DropTable(
                name: "AssetType");

            migrationBuilder.DropTable(
                name: "DocumentType");

            migrationBuilder.DropTable(
                name: "UserOrganization");

            migrationBuilder.DropTable(
                name: "Position");

            migrationBuilder.DropTable(
                name: "Skill");

            migrationBuilder.DropTable(
                name: "LocationType");

            migrationBuilder.DropTable(
                name: "SocialMedia");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Organization");

            migrationBuilder.DropTable(
                name: "Package");
        }
    }
}
