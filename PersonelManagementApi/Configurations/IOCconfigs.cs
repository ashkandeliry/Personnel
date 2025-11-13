using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Service;
using PersonelManagement.Domain;
using PersonelManagement.Infrastructure.DAL;
using Service.Infrastructure.DAL.Repositories;
using Service.Core.DataSource;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.QueryHelper;
using System.Data.SqlClient;
using Service.Domain;
namespace Service.Api.Configurations
{
	public static class IOC
	{
		public static IServiceCollection Configure(IServiceCollection services)
		{
			services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
			services.AddScoped<IRequestInfo, RequestInfo>();
			services.AddScoped<IRequestLanguage, RequestLanguage>();

            services.AddScoped<IUnitOfWork>(sp =>
            {
                var conn = new SqlConnection(DbConnectionHelper.ConnectionString);
                conn.Open();
                return new UnitOfWork(conn);
            });


            services.AddScoped<ITokenRepository, TokenRepository>();
            services.AddScoped<ITokenService, TokenService>();
			services.AddScoped<ITaskReportService, TaskReportService>();
            services.AddScoped<IUserAccessLevelRepository, UserAccessLevelRepository>();
            services.AddScoped<IUserAccessLevelService, UserAccessLevelService>();
			services.AddScoped<IUserContractService, UserContractService>();
			services.AddScoped<IUserContractRepository, UserContractRepository>();

            services.AddScoped<IUserEducationService, UserEducationService>();
            services.AddScoped<IUserEducationLogService, UserEducationLogService>();
            services.AddScoped<IUserEducationLogRepository, UserEducationLogRepository>();
            services.AddScoped<IUserEducationRepository, UserEducationRepository>();

            services.AddScoped<IUserSkillService, UserSkillService>();
            services.AddScoped<IUserSkillLogService, UserSkillLogService>();
            services.AddScoped<IUserSkillRepository, UserSkillRepository>();
            services.AddScoped<IUserSkillLogRepository, UserSkillLogRepository>();


            services.AddScoped<ISkillService, SkillService>();
            services.AddScoped<ISkillLogService, SkillLogService>();
            services.AddScoped<ISkillRepository, SkillRepository>();
            services.AddScoped<ISkillLogRepository, SkillLogRepository>();

            services.AddScoped<IUserAchivementsRepository, UserAchivementsRepository>();
            services.AddScoped<IUserAchivementsService, UserAchivementsService>();
            services.AddScoped<IUserAchivementsLogRepository, UserAchivementsLogRepository>();
            services.AddScoped<IUserAchivementsLogService, UserAchivementsLogService>();


            services.AddScoped<IUsersJobLogRepository, UserJobLogRepository>();
            services.AddScoped<IUserJobRepository, UserJobRepository>();
            services.AddScoped<IUserJobService, UserJobService>();
            services.AddScoped<IUserJobLogService, UserJobLogService>();

            services.AddScoped<IUsersCourseRepository, UserCourseRepository>();
            services.AddScoped<IUserCourseService, UserCourseService>();
            services.AddScoped<IUsersCourseLogRepository, UserCourseLogRepository>();
            services.AddScoped<IUserCourseLogService, UserCourseLogService>();

            services.AddScoped<IUsersHealthRepository, UserHealthRepository>();
            services.AddScoped<IUserHealthService, UserHealthService>();
            services.AddScoped<IUsersHealthLogRepository, UsersHealthLogRepository>();
            services.AddScoped<IUserHealthLogService, UserHealthLogService>();


            services.AddScoped<IUserDetailRepository, UserDetailRepository>();
            services.AddScoped<IUserDetailService, UserDetailService>();
            services.AddScoped<IUserOrganizationRepository, UserOrganizationRepository>();
            services.AddScoped<IUserOrganizationService, UserOrganizationService>();
            services.AddScoped<IUserPositionRepository, UserPositionRepository>();
            services.AddScoped<IUserPositionService, UserPositionService>();
            services.AddScoped<IPendingUserSevice, PendingUserService>();
            services.AddScoped<IPendingUserRepository, PendingUserRepository>();
            services.AddScoped<IUserRelationRepository, UserRelationRepository>();
            services.AddScoped<IUserRelationService, UserRelationService>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IUsersLocationRepository, UsersLocationRepository>();
            services.AddScoped<IUsersLocationService, UsersLocationService>();
            services.AddScoped<IUsersSatisfactionRepository, UsersSatisfactionRepository>();
            services.AddScoped<IUsersSatisfactionService, UsersSatisfactionService>();
            services.AddScoped<IUsersSocialMediaRepository, UsersSocialMediaRepository>();
            services.AddScoped<IUsersSocialMediaService, UsersSocialMediaService>();
            services.AddScoped<IAssetRoleLogRepository, AssetRoleLogRepository>();
            services.AddScoped<IAssetRoleLogService, AssetRoleLogService>();
            services.AddScoped<IAssetTypeLogRepository, AssetTypeLogRepository>();
            services.AddScoped<IAssetTypeLogService, AssetTypeLogService>();
            services.AddScoped<IDocumentLogRepository, DocumentLogRepository>();
            services.AddScoped<IDocumentLogService, DocumentLogService>();
            services.AddScoped<IDocumentTypeLogRepository, DocumentTypeLogRepository>();
            services.AddScoped<IDocumentTypeLogService, DocumentTypeLogService>();
            services.AddScoped<ILocationTypeLogRepository, LocationTypeLogRepository>();
            services.AddScoped<ILocationTypeLogService, LocationTypeLogService>();
            services.AddScoped<IOrganizationLogRepository, OrganizationLogRepository>();
            services.AddScoped<IOrganizationLogService, OrganizationLogService>();
            services.AddScoped<IOrganizationLocationsLogRepository, OrganizationLocationsLogRepository>();
            services.AddScoped<IOrganizationLocationsLogService, OrganizationLocationsLogService>();
            services.AddScoped<IPackageLogRepository, PackageLogRepository>();
            services.AddScoped<IPackageLogService, PackageLogService>();
            services.AddScoped<IPackageRoleLogRepository, PackageRoleLogRepository>();
            services.AddScoped<IPackageRoleLogService, PackageRoleLogService>();
            services.AddScoped<IPermissionRoleLogRepository, PermissionRoleLogRepository>();
            services.AddScoped<IPermissionRoleLogService, PermissionRoleLogService>();
            services.AddScoped<IPositionLogRepository, PositionLogRepository>();
            services.AddScoped<IPositionLogService, PositionLogService>();
            services.AddScoped<ISocialMediaLogRepository, SocialMediaLogRepository>();
            services.AddScoped<ISocialMediaLogService, SocialMediaLogService>();
            services.AddScoped<IUserAccessLevelsLogRepository, UserAccessLevelsLogRepository>();
            services.AddScoped<IUserAccessLevelsLogService, UserAccessLevelsLogService>();
            services.AddScoped<IUserDetailLogRepository, UserDetailLogRepository>();
            services.AddScoped<IUserDetailLogService, UserDetailLogService>();
            services.AddScoped<IUserOrganizationLogRepository, UserOrganizationLogRepository>();
            services.AddScoped<IUserOrganizationLogService, UserOrganizationLogService>();
            services.AddScoped<IUserPositionLogRepository, UserPositionLogRepository>();
            services.AddScoped<IUserPositionLogService, UserPositionLogService>();
            services.AddScoped<IUserRelationsLogRepository, UserRelationsLogRepository>();
            services.AddScoped<IUserRelationsLogService, UserRelationsLogService>();
            services.AddScoped<IUsersLogRepository, UsersLogRepository>();
            services.AddScoped<IUsersLogService, UsersLogService>();
            services.AddScoped<IUsersLocationsLogRepository, UsersLocationsLogRepository>();
            services.AddScoped<IUsersLocationsLogService, UsersLocationsLogService>();
            services.AddScoped<IUsersSatisfactionsLogRepository, UsersSatisfactionsLogRepository>();
            services.AddScoped<IUsersSatisfactionsLogService, UsersSatisfactionsLogService>();
            services.AddScoped<IUsersSocialMediaLogRepository, UsersSocialMediaLogRepository>();
            services.AddScoped<IUsersSocialMediaLogService, UsersSocialMediaLogService>();
            services.AddScoped<IAssetRoleRepository, AssetRoleRepository>();
            services.AddScoped<IAssetRoleService, AssetRoleService>();
            services.AddScoped<IAssetTypeRepository, AssetTypeRepository>();
            services.AddScoped<IAssetTypeService, AssetTypeService>();
            services.AddScoped<IDocumentRepository, DocumentRepository>();
            services.AddScoped<IDocumentService, DocumentService>();
            services.AddScoped<IDocumentTypeRepository, DocumentTypeRepository>();
            services.AddScoped<IDocumentTypeService, DocumentTypeService>();
            services.AddScoped<ILocationTypeRepository, LocationTypeRepository>();
            services.AddScoped<ILocationTypeService, LocationTypeService>();
            services.AddScoped<IOrganizationRepository, OrganizationRepository>();
            services.AddScoped<IOrganizationService, OrganizationService>();
            services.AddScoped<IOrganizationLocationRepository, OrganizationLocationRepository>();
            services.AddScoped<IOrganizationLocationService, OrganizationLocationService>();
            services.AddScoped<IPackageRepository, PackageRepository>();
            services.AddScoped<IPackageService, PackageService>();
            services.AddScoped<IPackageRoleRepository, PackageRoleRepository>();
            services.AddScoped<IPackageRoleService, PackageRoleService>();
            services.AddScoped<IRoleRepository, RoleRepository>();

            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IPositionRepository, PositionRepository>();
            services.AddScoped<IPositionService, PositionService>();
            services.AddScoped<ISocialMediaRepository, SocialMediaRepository>();
            services.AddScoped<ISocialMediaService, SocialMediaService>();
            services.AddScoped<ISsoService, SsoService>();
            services.AddScoped(typeof(IElasticSearchService<>), typeof(ElasticSearchService<>));

            return services;
        }
        public static IServiceCollection AddIocConfig(this IServiceCollection services)
        {
            return Configure(services);
        }
    }
}
