using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;
using Personel.Core.Model;



namespace PersonelManagement.Core.Service
{
    public interface ISsoService
    {
        Task<UserTokenDTO> GetTokenByUserName(GetTokenByUserNameVM model, CancellationToken cancellationToken);
        Task<GetTokenByOrganizationDTO> GetTokenByOrganization(int OrgId, CancellationToken cancellationToken);
        Task<StringResult> GetToken(int positionId, CancellationToken cancellationToken);
        TokenDetailDto GetTokenDetaile(CancellationToken cancellationToken);
        Task<StringResult> GetTokenByUserPosition(int PositionId, CancellationToken cancellationToken);
        Task<StringResult> GetCaptch(CancellationToken cancellationToken);
        Task<BoolResult> Authorize(CancellationToken cancellationToken);
        Task<StringResult> RefreshToken(CancellationToken cancellationToken);
        Task<BoolResult> RemoveToken(CancellationToken cancellationToken);
        Task<BoolResult> SendOTP(SendOTPVM sendOTPVM, CancellationToken cancellationToken);
        Task<GetTokenByUserNameDTO> LoginByOTP(LoginByOTPVM loginByOTPVM, CancellationToken cancellationToken);
        Task<BoolResult> ResetPasswordByGuidCode(ResetPasswoedByOTPVM loginByOTPVM, CancellationToken cancellationToken);
        Task<GuidResult> CheckOTP(ResetPasswoedCheckOTP loginByOTPVM, CancellationToken cancellationToken);

        #region ITokenService
        public Task<BoolResult> CreateAsync(TokenInsertInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> UpdateAsync(Guid id, TokenUpdateInputVM dto, CancellationToken cancellationToken);
        public Task<BoolResult> DeleteAsync(Guid id, CancellationToken cancellationToken);
        public Task<TokenOuputDTO> GetAsync(Guid id, CancellationToken cancellationToken);
        public Task<PagedResult<TokenDTO>> ListAsync(Token_List_Input_Model dto, int? pageSize, int? pageIndex);
        #endregion
    }
}
