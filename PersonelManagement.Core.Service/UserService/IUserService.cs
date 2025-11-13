using GetWay.Core.Model;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Messaging.Core.Model;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using Service.Core.Service;
namespace PersonelManagement.Core.Service
{
    public interface IUserService : IService<User, UserInsertInputVM, BoolResult, UserUpdateInputVM, BoolResult, object, BoolResult, object, UserOuputDTO, UserListFilterVM, UserOuputDTO>
    {
        public Task<BoolResult> CreateAsync(UserInsertInputVM dto, CancellationToken cancellationToken);
        Task<PagedResult<GetPersonnelInfoForSalaryDTO>> GetPersonnelInfo(GetPersonnelInfoForSalaryInputDTO model, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken);
        public Task<UserOuputDTO?> GetByToken(CancellationToken cancellationToken);
        public Task<UserOuputDTO> GetAsync(long id, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(long id, UserUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UserRegistration(CreateRegistration model, CancellationToken cancellationToken);
        public Task<PagedResult<UserOuputDTO>> ListAsync(UserListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken);
        public Task<BoolResult> UserRegistrationOtp(RegisterByOTPVM model, CancellationToken cancellationToken);
        public Task<UserChildRelationDTO> GetUserChildRelation(long id, CancellationToken cancellationToken);
        public Task<BoolResult> UploadUserProfile(UploadUserProfile model, CancellationToken cancellationToken);
        public Task<BoolResult> UploadUserSignature(UploadUserSignature model, CancellationToken cancellationToken);
        public Task<UserFiles> GetUserImages(int UserId, CancellationToken cancellationToken);
        public Task<PagedResult<SmallUserDto>> GetEmployeeByPermissionAndPosition(CancellationToken cancellationToken, string DisplayNameOrRoleName, int pageNumber, int pageSize, string personelCode = "", string nationalCode = "", int role = -1, string phoneNumber = "", int positionId = -1, long organizationId = -1);
        public Task<List<UserContactDTO>> ListForMessagingApi(UserContactSearchVM model, CancellationToken cancellationToken);
        public Task<UserContactDTO> GetForMessagingApi(long userId, CancellationToken cancellationToken);
    }
}

