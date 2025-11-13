using GetWay.Share.Model.Enums;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Utilities;


namespace PersonelManagement.Core.Service
{
    public interface ISsoService
    {
        Task<GetTokenByUserNameDTO> GetTokenByUserName(GetTokenByUserNameVM model, CancellationToken cancellationToken);
        Task<GetTokenByOrganizationDTO> GetTokenByOrganization(int OrgId, CancellationToken cancellationToken);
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
    }
}
