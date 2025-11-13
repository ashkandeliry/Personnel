using BaseInfo.Core.Model;
using Mapster;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;

namespace PersonelManagementApi.Configurations
{
    public class MappingProfile : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<OrganizationUpdateInputVM, Organization>()
                  .Ignore(dest => dest.Name)
                  .Ignore(dest => dest.Description)
                  .Ignore(dest => dest.CreatedOnDate)
                  .Ignore(dest => dest.DeletedOnDate)
                  .Ignore(dest => dest.LastModifiedOnDate)
                  .Ignore(dest => dest.Id)
                  ;
            config.NewConfig<UserJob, UserJobUpdateInputVM>()
       .Ignore(dest => dest.Title)
       .Ignore(dest => dest.Description)
       .Ignore(dest => dest.CompanyName)
       ;
            config.NewConfig<UserJobUpdateInputVM, UserJob>()
.Ignore(dest => dest.Title)
.Ignore(dest => dest.Description)
.Ignore(dest => dest.CompanyName)
;
            config.NewConfig<UsersHealthUpdateInputVM, UserHealthRecord>()
                  .Ignore(dest => dest.CreatedOnDate)
                  .Ignore(dest => dest.DeletedOnDate)
                  .Ignore(dest => dest.LastModifiedOnDate)
                  .Ignore(dest => dest.BloodIronLevel)
                  .Ignore(dest => dest.BloodLipidLevel)
                  .Ignore(dest => dest.Ecg)
                  .Ignore(dest => dest.BreathTest)
                  .Ignore(dest => dest.Audiomentry)
                  .Ignore(dest => dest.LiverEnzemStatus)
                  .Ignore(dest => dest.BloodPressure)
                  .Ignore(dest => dest.VitaminDlevel)
                  .Ignore(dest => dest.VisionTest)
                  .Ignore(dest => dest.Description)
                  .Ignore(dest => dest.BloodSugarLevel)
                  .Ignore(dest => dest.MentalHealthCondition)
                  .Ignore(dest => dest.MusculoskeletalDisease)
                  .Ignore(dest => dest.AlcholConsumption)
                  .Ignore(dest => dest.GastrointestinalDisease)
                  .Ignore(dest => dest.BloodType)
                  .Ignore(dest => dest.Smooking)
                  .Ignore(dest => dest.DrugAddiction)
                  .Ignore(dest => dest.Type)
                  ;

            config.NewConfig<UserHealthRecord, UserHealthRecordLog>()
                  .Ignore(dest => dest.Id)
                  ;

            config.NewConfig<AssetType, AssetTypeOuputDTO>()
                  .Ignore(dest => dest.Name)
                  ;
            config.NewConfig<DocumentType, DocumentTypeOuputDTO>()
                 .Ignore(dest => dest.Title)
                 ;
            config.NewConfig<LocationType, LocationTypeOuputDTO>()
                .Ignore(dest => dest.Title)
                ;
            config.NewConfig<OrganizationLocationInsertInputVM, OrganizationLocation>()
                .Ignore(dest => dest.Title)
                .Ignore(dest => dest.Description)
                .Ignore(dest => dest.ManagerName)
                ;
            config.NewConfig<OrganizationInsertInputVM, Organization>()
                .Ignore(dest => dest.Name)
                .Ignore(dest => dest.Description)
                ;

            config.NewConfig<PackageRole, PackageRoleOuputDT_On_PackageOuputDTO>()
                .Ignore(dest => dest.Name)
                .Ignore(dest => dest.Description)
                ;


            config.NewConfig<Package, PackageOuputDTO>()
                .Ignore(dest => dest.Name)
                ;

            config.NewConfig<SocialMediaInsertInputVM, SocialMedium>()
                .Ignore(dest => dest.Title)
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                ;
            config.NewConfig<UserDetailInsertInputVM, UserDetail>()
                .Ignore(dest => dest.Biography)
                ;
            config.NewConfig<UserDetail, UserDetailLog>()
                .Ignore(dest => dest.Id)
                ;

            config.NewConfig<Organization, OrganizationOuputDTO_On_UserOrganizationListOuputDTO>()
                .Ignore(dest => dest.Name)
                ;

            config.NewConfig<User, UserOuputDTO_On_UserOrganizationListOuputDTO>()
                .Ignore(dest => dest.FirstName)
                .Ignore(dest => dest.LastName)
                ;

            config.NewConfig<User, UserOuputDTO>()
                .Ignore(dest => dest.FirstName)
                .Ignore(dest => dest.LastName)
                ;

            config.NewConfig<UserDetail, UserOuputDTO_On_UserDetailOuputDTO>()
                .Ignore(dest => dest.Biography)
                ;

            config.NewConfig<User, User_On_UserPositionOuputDTO>()
                .Ignore(dest => dest.FirstName)
                .Ignore(dest => dest.LastName)
                ;

            config.NewConfig<Position, Position_On_UserPositionOuputDTO>()
                .Ignore(dest => dest.Name)
                ;
            config.NewConfig<UserInsertInputVM, User>()
                .Ignore(dest => dest.LastName)
                .Ignore(dest => dest.FirstName)
                ;

            config.NewConfig<PositionInsertInputVM, Position>()
                .Ignore(dest => dest.Name)
                .Ignore(dest => dest.JobName)
                ;

            config.NewConfig<AssetRoleUpdateInputVM, AssetRole>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                ;

            config.NewConfig<RoleInsertInputVM, Role>()
                .Ignore(dest => dest.Name)
                .Ignore(dest => dest.KeyName)
                .Ignore(dest => dest.RoleName)
                ;

            config.NewConfig<DocumentUpdateInputVM, Document>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                ;
            config.NewConfig<DocumentTypeUpdateInputVM, DocumentType>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                ;
            config.NewConfig<LocationTypeUpdateInputVM, LocationType>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                ;
            config.NewConfig<OrganizationLocationUpdateInputVM, OrganizationLocation>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.Title)
                .Ignore(dest => dest.Description)
                .Ignore(dest => dest.ManagerName)
                ;
            config.NewConfig<PackageRoleUpdateInputVM, PackageRole>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                ;
            config.NewConfig<PackageUpdateInputVM, Package>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                ;
            config.NewConfig<RoleUpdateInputVM, Role>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                ;
            config.NewConfig<PositionUpdateInputVM, Position>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                ;
            config.NewConfig<SocialMediaUpdateInputVM, SocialMedium>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.Title)
                ;
            config.NewConfig<TokenUpdateInputVM, Token>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.Jwttoken)
                ;
            config.NewConfig<UserAccessLevelUpdateInputVM, UserAccessLevel>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                ;
            config.NewConfig<UserDetailUpdateInputVM, UserDetail>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Biography)
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.UserId)
                ;

            config.NewConfig<UsersCourseUpdateInputVM, UserCourse>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.UserId)
                .Ignore(dest => dest.Level)
                .Ignore(dest => dest.Description)
                .Ignore(dest => dest.Type)
                .Ignore(dest => dest.CenterName)
                .Ignore(dest => dest.Title)
                ;

            config.NewConfig<Skill, SkillLog>()
                .Ignore(dest => dest.Id)
                ;

            config.NewConfig<UserSkill, UserSkillLog>()
                .Ignore(dest => dest.Id)
                ;
            config.NewConfig<UserAchivement, UserAchivementLog>()
                .Ignore(dest => dest.Id)
                ;
            config.NewConfig<UserCourse, UserCourseLog>()
                .Ignore(dest => dest.Id)
                ;
            config.NewConfig<UserContract, UserContractLog>()
                .Ignore(dest => dest.Id)
                ;
            config.NewConfig<UserEducation, UserEducationLog>()
                .Ignore(dest => dest.Id)
                ;
            config.NewConfig<UserHealthRecord, UserHealthRecordLog>()
                .Ignore(dest => dest.Id)
                ;

            config.NewConfig<UpdateSkillRequestDto, Skill>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Title)
                .Ignore(dest => dest.Id)
                ;

            config.NewConfig<UserOrganizationUpdateInputVM, UserOrganization>()
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                ;
            config.NewConfig<UserOrganization, UserOrganizationLog>()
                .Ignore(dest => dest.Id)
                ;

            config.NewConfig<UserPositionUpdateInputVM, UserPosition>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                ;
            config.NewConfig<UserRelationUpdateInputVM, UserRelation>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                ;
            config.NewConfig<UserUpdateInputVM, User>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.UserId)
                .Ignore(dest => dest.FirstName)
                .Ignore(dest => dest.LastName)
                .Ignore(dest => dest.UserId)
                .Ignore(dest => dest.Password)
                ;
            config.NewConfig<UsersLocationUpdateInputVM, UsersLocation>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.Title)
                .Ignore(dest => dest.Address)
                ;
            config.NewConfig<UsersSocialMediaUpdateInputVM, UsersSocialMedium>()
                .Ignore(dest => dest.CreatedOnDate)
                .Ignore(dest => dest.DeletedOnDate)
                .Ignore(dest => dest.LastModifiedOnDate)
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.Address)
                ;

        }
    }
}
