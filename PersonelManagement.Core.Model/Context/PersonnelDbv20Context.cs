using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PersonelManagement.Core.Model.Context;

public partial class PersonnelDbv20Context : DbContext
{
    public PersonnelDbv20Context(DbContextOptions<PersonnelDbv20Context> options)
        : base(options)
    {
    }

    public virtual DbSet<AssetRole> AssetRoles { get; set; }

    public virtual DbSet<AssetRoleLog> AssetRoleLogs { get; set; }

    public virtual DbSet<AssetType> AssetTypes { get; set; }

    public virtual DbSet<AssetTypeLog> AssetTypeLogs { get; set; }

    public virtual DbSet<Document> Documents { get; set; }

    public virtual DbSet<DocumentLog> DocumentLogs { get; set; }

    public virtual DbSet<DocumentType> DocumentTypes { get; set; }

    public virtual DbSet<DocumentTypeLog> DocumentTypeLogs { get; set; }

    public virtual DbSet<LocationType> LocationTypes { get; set; }

    public virtual DbSet<LocationTypeLog> LocationTypeLogs { get; set; }

    public virtual DbSet<Organization> Organizations { get; set; }

    public virtual DbSet<OrganizationLocation> OrganizationLocations { get; set; }

    public virtual DbSet<OrganizationLocationsLog> OrganizationLocationsLogs { get; set; }

    public virtual DbSet<OrganizationLog> OrganizationLogs { get; set; }

    public virtual DbSet<Package> Packages { get; set; }

    public virtual DbSet<PackageLog> PackageLogs { get; set; }

    public virtual DbSet<PackageRole> PackageRoles { get; set; }

    public virtual DbSet<PackageRoleLog> PackageRoleLogs { get; set; }

    public virtual DbSet<PendingUser> PendingUsers { get; set; }

    public virtual DbSet<PermissionRole> PermissionRoles { get; set; }

    public virtual DbSet<PermissionRoleLog> PermissionRoleLogs { get; set; }

    public virtual DbSet<Position> Positions { get; set; }

    public virtual DbSet<PositionLog> PositionLogs { get; set; }

    public virtual DbSet<Skill> Skills { get; set; }

    public virtual DbSet<SkillLog> SkillLogs { get; set; }

    public virtual DbSet<SocialMediaLog> SocialMediaLogs { get; set; }

    public virtual DbSet<SocialMedium> SocialMedia { get; set; }

    public virtual DbSet<Token> Tokens { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserAccessLevel> UserAccessLevels { get; set; }

    public virtual DbSet<UserAccessLevelsLog> UserAccessLevelsLogs { get; set; }

    public virtual DbSet<UserAchivement> UserAchivements { get; set; }

    public virtual DbSet<UserAchivementLog> UserAchivementLogs { get; set; }

    public virtual DbSet<UserContract> UserContracts { get; set; }

    public virtual DbSet<UserContractLog> UserContractLogs { get; set; }

    public virtual DbSet<UserCourse> UserCourses { get; set; }

    public virtual DbSet<UserCourseLog> UserCourseLogs { get; set; }

    public virtual DbSet<UserDetail> UserDetails { get; set; }

    public virtual DbSet<UserDetailLog> UserDetailLogs { get; set; }

    public virtual DbSet<UserEducation> UserEducations { get; set; }

    public virtual DbSet<UserEducationLog> UserEducationLogs { get; set; }

    public virtual DbSet<UserHealthRecord> UserHealthRecords { get; set; }

    public virtual DbSet<UserHealthRecordLog> UserHealthRecordLogs { get; set; }

    public virtual DbSet<UserJob> UserJobs { get; set; }

    public virtual DbSet<UserJobsLog> UserJobsLogs { get; set; }

    public virtual DbSet<UserOrganization> UserOrganizations { get; set; }

    public virtual DbSet<UserOrganizationLog> UserOrganizationLogs { get; set; }

    public virtual DbSet<UserPosition> UserPositions { get; set; }

    public virtual DbSet<UserPositionLog> UserPositionLogs { get; set; }

    public virtual DbSet<UserRelation> UserRelations { get; set; }

    public virtual DbSet<UserRelationsLog> UserRelationsLogs { get; set; }

    public virtual DbSet<UserSkill> UserSkills { get; set; }

    public virtual DbSet<UserSkillLog> UserSkillLogs { get; set; }

    public virtual DbSet<UsersLocation> UsersLocations { get; set; }

    public virtual DbSet<UsersLocationsLog> UsersLocationsLogs { get; set; }

    public virtual DbSet<UsersLog> UsersLogs { get; set; }

    public virtual DbSet<UsersSatisfaction> UsersSatisfactions { get; set; }

    public virtual DbSet<UsersSatisfactionsLog> UsersSatisfactionsLogs { get; set; }

    public virtual DbSet<UsersSocialMediaLog> UsersSocialMediaLogs { get; set; }

    public virtual DbSet<UsersSocialMedium> UsersSocialMedia { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(System.Environment.GetEnvironmentVariable("Conn"));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AssetRole>(entity =>
        {
            entity.ToTable("AssetRole");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");

            entity.HasOne(d => d.AssetType).WithMany(p => p.AssetRoles)
                .HasForeignKey(d => d.AssetTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AssetRole_AssetType");
        });

        modelBuilder.Entity<AssetRoleLog>(entity =>
        {
            entity.ToTable("AssetRole_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<AssetType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_dnn_RadakaBase_AssetType");

            entity.ToTable("AssetType");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DefaultUrlToEdit).HasMaxLength(250);
            entity.Property(e => e.DefaultUrlToOpen).HasMaxLength(250);
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.KeyName).HasMaxLength(250);
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(250);
        });

        modelBuilder.Entity<AssetTypeLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_dnn_RadakaBase_AssetType_Log");

            entity.ToTable("AssetType_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DefaultUrlToEdit).HasMaxLength(250);
            entity.Property(e => e.DefaultUrlToOpen).HasMaxLength(250);
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.KeyName).HasMaxLength(250);
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(250);
        });

        modelBuilder.Entity<Document>(entity =>
        {
            entity.ToTable("Document");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");

            entity.HasOne(d => d.DocumentType).WithMany(p => p.Documents)
                .HasForeignKey(d => d.DocumentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Document_DocumentType");

            entity.HasOne(d => d.User).WithMany(p => p.Documents)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Document_Users");
        });

        modelBuilder.Entity<DocumentLog>(entity =>
        {
            entity.ToTable("Document_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<DocumentType>(entity =>
        {
            entity.ToTable("DocumentType");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<DocumentTypeLog>(entity =>
        {
            entity.ToTable("DocumentType_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<LocationType>(entity =>
        {
            entity.ToTable("LocationType");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<LocationTypeLog>(entity =>
        {
            entity.ToTable("LocationType_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Organization>(entity =>
        {
            entity.ToTable("Organization");

            entity.Property(e => e.AttachmenFiletUrl)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Ceoid).HasColumnName("CEOId");
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.EconomicCode)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EmailImap).HasMaxLength(50);
            entity.Property(e => e.EmailPassword).HasMaxLength(250);
            entity.Property(e => e.EmailUserName).HasMaxLength(250);
            entity.Property(e => e.EmployeeRangeNumber).HasMaxLength(40);
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Link).HasMaxLength(250);
            entity.Property(e => e.LogoUrl).HasMaxLength(250);
            entity.Property(e => e.NationalCode).HasMaxLength(25);
            entity.Property(e => e.PackageExpirationDate).HasColumnType("datetime");
            entity.Property(e => e.PublicChartLink)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.RegisterDate).HasColumnType("datetime");
            entity.Property(e => e.RegisterNumber).HasMaxLength(15);
            entity.Property(e => e.Tell)
                .HasMaxLength(15)
                .IsUnicode(false);

            entity.HasOne(d => d.Package).WithMany(p => p.Organizations)
                .HasForeignKey(d => d.PackageId)
                .HasConstraintName("FK_Organization_Package");
        });

        modelBuilder.Entity<OrganizationLocation>(entity =>
        {
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Lang).HasMaxLength(256);
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Lat).HasMaxLength(256);

            entity.HasOne(d => d.Organization).WithMany(p => p.OrganizationLocations)
                .HasForeignKey(d => d.OrganizationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrganizationLocations_Organization");
        });

        modelBuilder.Entity<OrganizationLocationsLog>(entity =>
        {
            entity.ToTable("OrganizationLocations_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Lang).HasMaxLength(256);
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Lat).HasMaxLength(256);
        });

        modelBuilder.Entity<OrganizationLog>(entity =>
        {
            entity.ToTable("Organization_Log");

            entity.Property(e => e.AttachmenFiletUrl)
                .HasMaxLength(250)
                .IsUnicode(false);
            entity.Property(e => e.Ceoid).HasColumnName("CEOId");
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.EconomicCode)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EmailImap).HasMaxLength(50);
            entity.Property(e => e.EmailPassword).HasMaxLength(250);
            entity.Property(e => e.EmailUserName).HasMaxLength(250);
            entity.Property(e => e.EmployeeRangeNumber).HasMaxLength(40);
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Link).HasMaxLength(250);
            entity.Property(e => e.LogoUrl).HasMaxLength(250);
            entity.Property(e => e.NationalCode).HasMaxLength(25);
            entity.Property(e => e.PackageExpirationDate).HasColumnType("datetime");
            entity.Property(e => e.PublicChartLink)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.RegisterDate).HasColumnType("datetime");
            entity.Property(e => e.RegisterNumber).HasMaxLength(15);
            entity.Property(e => e.Tell)
                .HasMaxLength(15)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Package>(entity =>
        {
            entity.ToTable("Package");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<PackageLog>(entity =>
        {
            entity.ToTable("Package_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<PackageRole>(entity =>
        {
            entity.ToTable("PackageRole");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");

            entity.HasOne(d => d.Package).WithMany(p => p.PackageRoles)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PackageRole_Package");
        });

        modelBuilder.Entity<PackageRoleLog>(entity =>
        {
            entity.ToTable("PackageRole_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<PendingUser>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("PendingUser");

            entity.Property(e => e.ExpireDate).HasColumnType("datetime");
            entity.Property(e => e.OtpCode)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<PermissionRole>(entity =>
        {
            entity.ToTable("PermissionRole");

            entity.HasIndex(e => e.ParentId, "IX_PermissionRole_ParentId");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasForeignKey(d => d.ParentId);
        });

        modelBuilder.Entity<PermissionRoleLog>(entity =>
        {
            entity.ToTable("PermissionRole_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Position__3214EC07C7517365");

            entity.ToTable("Position");

            entity.Property(e => e.Color).HasMaxLength(25);
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.IsCollapse).HasColumnName("isCollapse");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(250);

            entity.HasOne(d => d.Organization).WithMany(p => p.Positions)
                .HasForeignKey(d => d.OrganizationId)
                .HasConstraintName("FK_Position_Organization");
        });

        modelBuilder.Entity<PositionLog>(entity =>
        {
            entity.ToTable("Position_Log");

            entity.Property(e => e.Color).HasMaxLength(25);
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.IsCollapse).HasColumnName("isCollapse");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(250);
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.ToTable("Skill");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<SkillLog>(entity =>
        {
            entity.ToTable("Skill_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<SocialMediaLog>(entity =>
        {
            entity.ToTable("SocialMedia_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<SocialMedium>(entity =>
        {
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Token>(entity =>
        {
            entity.ToTable("Token");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.ExpireDate).HasColumnType("datetime");
            entity.Property(e => e.IssuDate).HasColumnType("datetime");
            entity.Property(e => e.Jwttoken).HasColumnName("JWTToken");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.BirthDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Mobile).HasMaxLength(15);
            entity.Property(e => e.NationalCode).HasMaxLength(10);
            entity.Property(e => e.PasswordExpiration).HasColumnType("datetime");
            entity.Property(e => e.Tell).HasMaxLength(15);
        });

        modelBuilder.Entity<UserAccessLevel>(entity =>
        {
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");

            entity.HasOne(d => d.UserOrganization).WithMany(p => p.UserAccessLevels)
                .HasForeignKey(d => d.UserOrganizationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserAccessLevels_UserOrganization");
        });

        modelBuilder.Entity<UserAccessLevelsLog>(entity =>
        {
            entity.ToTable("UserAccessLevels_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserAchivement>(entity =>
        {
            entity.ToTable("UserAchivement");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");

            entity.HasOne(d => d.User).WithMany(p => p.UserAchivements)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserAchiv__UserI__6FB49575");
        });

        modelBuilder.Entity<UserAchivementLog>(entity =>
        {
            entity.ToTable("UserAchivement_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserContract>(entity =>
        {
            entity.ToTable("UserContract");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.FromDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.ToDate).HasColumnType("datetime");

            entity.HasOne(d => d.User).WithMany(p => p.UserContracts)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserContr__UserI__14E61A24");
        });

        modelBuilder.Entity<UserContractLog>(entity =>
        {
            entity.ToTable("UserContract_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.FromDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.ToDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserCourse>(entity =>
        {
            entity.ToTable("UserCourse");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.FromNumber).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.ToNumber).HasColumnType("decimal(18, 0)");

            entity.HasOne(d => d.User).WithMany(p => p.UserCourses)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserCours__UserI__6E2152BE");
        });

        modelBuilder.Entity<UserCourseLog>(entity =>
        {
            entity.ToTable("UserCourse_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.FromNumber).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.ToNumber).HasColumnType("decimal(18, 0)");
        });

        modelBuilder.Entity<UserDetail>(entity =>
        {
            entity.ToTable("UserDetail");

            entity.HasIndex(e => e.StateNavigationId, "IX_UserDetail_StateNavigationId");

            entity.HasIndex(e => e.UserId, "IX_UserDetail_UserId");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.IndustryNo).HasMaxLength(100);
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");

            entity.HasOne(d => d.User).WithMany(p => p.UserDetails)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserDetail_Users1");
        });

        modelBuilder.Entity<UserDetailLog>(entity =>
        {
            entity.ToTable("UserDetail_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.IndustryNo).HasMaxLength(100);
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserEducation>(entity =>
        {
            entity.ToTable("UserEducation");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.FromYear).HasColumnType("datetime");
            entity.Property(e => e.Gpa).HasColumnName("GPA");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.ToYear).HasColumnType("datetime");

            entity.HasOne(d => d.User).WithMany(p => p.UserEducations)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserId_Education");
        });

        modelBuilder.Entity<UserEducationLog>(entity =>
        {
            entity.ToTable("UserEducation_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.FromYear).HasColumnType("datetime");
            entity.Property(e => e.Gpa).HasColumnName("GPA");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.ToYear).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserHealthRecord>(entity =>
        {
            entity.ToTable("UserHealthRecord");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Ecg).HasColumnName("ECG");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.VitaminDlevel).HasColumnName("VitaminDLevel");

            entity.HasOne(d => d.User).WithMany(p => p.UserHealthRecords)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserHealt__UserI__70FDBF69");
        });

        modelBuilder.Entity<UserHealthRecordLog>(entity =>
        {
            entity
                .ToTable("UserHealthRecord_Log");
          //  entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Ecg).HasColumnName("ECG");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.VitaminDlevel).HasColumnName("VitaminDLevel");
        });

        modelBuilder.Entity<UserJob>(entity =>
        {
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Salary).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.StartDate).HasColumnType("datetime");

            entity.HasOne(d => d.User).WithMany(p => p.UserJobs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserJobs__UserId__74794A92");
        });

        modelBuilder.Entity<UserJobsLog>(entity =>
        {
            entity.ToTable("UserJobs_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Salary).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserOrganization>(entity =>
        {
            entity.ToTable("UserOrganization");

            entity.HasIndex(e => e.OrganizationId, "IX_UserOrganization_OrganizationId");

            entity.HasIndex(e => e.UserId, "IX_UserOrganization_UserId");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.ExpirationDate).HasColumnType("datetime");
            entity.Property(e => e.ExtraGradeExpiration).HasColumnType("datetime");
            entity.Property(e => e.InsuranceId).HasMaxLength(20);
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");

            entity.HasOne(d => d.Organization).WithMany(p => p.UserOrganizations)
                .HasForeignKey(d => d.OrganizationId)
                .HasConstraintName("FK_UserOrganization_Organization");

            entity.HasOne(d => d.User).WithMany(p => p.UserOrganizations)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UserOrganization_Users");
        });

        modelBuilder.Entity<UserOrganizationLog>(entity =>
        {
            entity.ToTable("UserOrganization_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.ExpirationDate).HasColumnType("datetime");
            entity.Property(e => e.ExtraGradeExpiration).HasColumnType("datetime");
            entity.Property(e => e.InsuranceId).HasMaxLength(20);
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserPosition>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserPosi__3214EC07D451E995");

            entity.ToTable("UserPosition");

            entity.HasIndex(e => e.PositionId, "IX_UserPosition_PositionId");

            entity.HasIndex(e => e.UserId, "IX_UserPosition_UserId");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");

            entity.HasOne(d => d.Position).WithMany(p => p.UserPositions).HasForeignKey(d => d.PositionId);

            entity.HasOne(d => d.User).WithMany(p => p.UserPositions).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<UserPositionLog>(entity =>
        {
            entity.ToTable("UserPosition_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserRelation>(entity =>
        {
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserRelationsLog>(entity =>
        {
            entity.ToTable("UserRelations_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserSkill>(entity =>
        {
            entity.ToTable("UserSkill");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");

            entity.HasOne(d => d.Skill).WithMany(p => p.UserSkills)
                .HasForeignKey(d => d.SkillId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserSkill_Skill");

            entity.HasOne(d => d.User).WithMany(p => p.UserSkills)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserId_User");
        });

        modelBuilder.Entity<UserSkillLog>(entity =>
        {
            entity.ToTable("UserSkill_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Level).HasMaxLength(1);
        });

        modelBuilder.Entity<UsersLocation>(entity =>
        {
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.PostalCode).HasMaxLength(50);

            entity.HasOne(d => d.LocationType).WithMany(p => p.UsersLocations)
                .HasForeignKey(d => d.LocationTypeId)
                .HasConstraintName("FK_UsersLocations_LocationType");

            entity.HasOne(d => d.User).WithMany(p => p.UsersLocations)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsersLocations_Users");
        });

        modelBuilder.Entity<UsersLocationsLog>(entity =>
        {
            entity.ToTable("UsersLocations_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.PostalCode).HasMaxLength(50);
        });

        modelBuilder.Entity<UsersLog>(entity =>
        {
            entity.ToTable("Users_Log");

            entity.Property(e => e.BirthDate).HasColumnType("datetime");
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
            entity.Property(e => e.Mobile).HasMaxLength(15);
            entity.Property(e => e.NationalCode).HasMaxLength(10);
            entity.Property(e => e.PasswordExpiration).HasColumnType("datetime");
            entity.Property(e => e.Tell).HasMaxLength(15);
        });

        modelBuilder.Entity<UsersSatisfaction>(entity =>
        {
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");

            entity.HasOne(d => d.User).WithMany(p => p.UsersSatisfactions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsersSatisfactions_Users");
        });

        modelBuilder.Entity<UsersSatisfactionsLog>(entity =>
        {
            entity.ToTable("UsersSatisfactions_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UsersSocialMediaLog>(entity =>
        {
            entity.ToTable("UsersSocialMedia_Log");

            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<UsersSocialMedium>(entity =>
        {
            entity.Property(e => e.CreatedOnDate).HasColumnType("datetime");
            entity.Property(e => e.DeletedOnDate).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOnDate).HasColumnType("datetime");

            entity.HasOne(d => d.SocialMedia).WithMany(p => p.UsersSocialMedia)
                .HasForeignKey(d => d.SocialMediaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsersSocialMedia_SocialMedia");

            entity.HasOne(d => d.User).WithMany(p => p.UsersSocialMedia)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsersSocialMedia_Users");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
