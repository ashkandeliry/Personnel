using GetWay.Share.Model.FileManager;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Messaging.Core.Model;
using Personel.Core.Model;
namespace PersonelManagement.Core.Service
{
    public interface IUserService: IElasticSearchService
    {
        Task<List<SmallUserDto>> GetAllEmployee(string states, string name, CancellationToken cancellationToken);
        Task<BoolResult> CreateAsync(UserInputVM dto, CancellationToken cancellationToken);
        Task<PagedResult<GetPersonnelInfoForSalaryDTO>> GetPersonnelInfo(GetPersonnelInfoForSalaryInputDTO model);
        Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        Task<UserOuputDTO?> GetByToken(CancellationToken cancellationToken);
        Task<UserOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        Task<BoolResult> UpdateAsync(long id, UserInputVM dto, CancellationToken cancellationToken);
        Task<BoolResult> UserRegistration(CreateRegistration model, CancellationToken cancellationToken);
        Task<BoolResult> UserRegistrationOtp(RegisterByOTPVM model, CancellationToken cancellationToken);
        Task<UserChildRelationDTO> GetUserChildRelation(long id, CancellationToken cancellationToken);
        Task<GetAttachmentResultVM> UploadUserProfile(UploadUserProfile model, CancellationToken cancellationToken);
        Task<GetAttachmentResultVM> UploadUserSignature(UploadUserSignature model, CancellationToken cancellationToken);
        Task<UserFiles> GetUserImages(int UserId, CancellationToken cancellationToken);
        Task<List<UserContactDTO>> GetContacts(UserContactSearchVM model, CancellationToken cancellationToken);
        Task<PagedResult<SmallUserDto>> GetEmployeeByPermissionAndPosition(CancellationToken cancellationToken, string DisplayNameOrRoleName, int pageNumber, int pageSize, string personelCode = "", string nationalCode = "", int role = -1, string phoneNumber = "", int positionId = -1, int organizationId = -1);
        Task<UserContactDTO> GetForMessagingApi(long userId, CancellationToken cancellationToken);
        Task<PagedResult<UserDTO>> GetByParams(UserListFilterVM model);
        Task<UserOuputDTO> GetByPersonelCodeAsync(int code, int organizationId, CancellationToken cancellationToken);
        Task<ApiResult<Search_User_List_Model>> GetUsersByPositionInfoAsync(Filter_UserByPosition_Model model);
        Task<ApiResult<Search_User_List_Model>> GetUsersByPositionIdAsync(int id, PagingDto pagination);
        Task<UserMinimizedInfoOuputDTO> GetMinimizedInfoAsync(long id, CancellationToken cancellationToken);
    }
}

