using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Elastics;
using HRBoxLibrary.Helper.QueryHelper;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Service;
using PersonelManagement.Domain;
using PersonelManagement.Infrastructure.DAL;
using Service.Core.DataSource;
using Service.Infrastructure.DAL.Repositories;
using System.Data.SqlClient;
namespace Service.Api.Configurations
{
    public static class IOC
    {
        public static IServiceCollection Configure(IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddMemoryCache(options => { options.SizeLimit = 100; });
            
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IRequestInfo, RequestInfo>();
            services.AddScoped<IRequestLanguage, RequestLanguage>();

            services.AddScoped<IUnitOfWork>(sp =>
            {
                var conn = new SqlConnection(DbConnectionHelper.ConnectionString);
                conn.Open();
                return new UnitOfWork(conn);
            });
            services.AddScoped(typeof(IGenericElasticService<>), typeof(GenericElasticService<>));
            services.AddScoped<IElasticSearchService, ElasticSearchService>();
            services.AddScoped<IElasticService, ElasticService>();
            services.AddScoped<ITokenRepository, TokenRepository>();
            services.AddScoped<ITaskReportService, TaskReportService>();
            services.AddScoped<IUserAccessLevelRepository, UserAccessLevelRepository>();
            services.AddScoped<IUserAccessLevelService, UserAccessLevelService>();
            services.AddScoped<IUserContractService, UserContractService>();
            services.AddScoped<IUserContractRepository, UserContractRepository>();
            services.AddScoped<IUserEducationService, UserEducationService>();
            services.AddScoped<IUserEducationRepository, UserEducationRepository>();
            services.AddScoped<IUserSkillService, UserSkillService>();
            services.AddScoped<IUserSkillRepository, UserSkillRepository>();
            services.AddScoped<ISkillService, SkillService>();
            services.AddScoped<ISkillRepository, SkillRepository>();
            services.AddScoped<IUserAchivementsRepository, UserAchivementsRepository>();
            services.AddScoped<IUserAchivementsService, UserAchivementsService>();
            services.AddScoped<IUserJobRepository, UserJobRepository>();
            services.AddScoped<IUserJobService, UserJobService>();
            services.AddScoped<IUsersCourseRepository, UserCourseRepository>();
            services.AddScoped<IUserCourseService, UserCourseService>();
            services.AddScoped<IHealthParametersRepository, HealthParametersRepository>();
            services.AddScoped<IHealthParametersService, HealthParametersService>();
            services.AddScoped<IUserHealthParametersRepository, UserHealthParametersRepository>();
            services.AddScoped<IUserHealthParametersService, UserHealthParametersService>();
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
            services.AddScoped<IUserDependentsRepository, UserDependentsRepository>();
            services.AddScoped<IUserDependentsService, UserDependentsService>();

            services.AddScoped<IUserPermissionRepository, UserPermissionRepository>();
            services.AddScoped<IUserPermissionService, UserPermissionService>();

            services.AddScoped<IAssetPermissionRepository, AssetPermissionRepository>();
            services.AddScoped<IAssetPermissionService, AssetPermissionService>();

            services.AddScoped<IAssetPermissionTypeRepository, AssetPermissionTypeRepository>();
            services.AddTransient<IAssetPermissionTypeService, AssetPermissionTypeService>();

            services.AddScoped<IPageRepository, PageRepository>();
            services.AddScoped<IPageService, PageService>();
            return services;
        }
        public static IServiceCollection AddIocConfig(this IServiceCollection services)
        {
            return Configure(services);
        }
    }
}
