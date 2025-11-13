using GetWay.Share.Model.Enums;
using GetWay.Share.Model.Models;
using GetWay.Share.Model.Notification;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.ApiTools;
using HRBoxLibrary.Helper.Core.Model;
using HRBoxLibrary.Helper.Encryption;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MultiLanguage.Helper;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Models;
using PersonelManagement.Core.Service;
using Service.Core.Model.Settings;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using static PersonelManagement.Core.Model.UserOrganization.UserOrganizationDapper;

namespace PersonelManagement.Domain
{
    public class SsoService : ISsoService
    {
        private readonly ITokenRepository _Repository;
        private readonly IUserRepository _userRepository;
        private readonly IUserDetailRepository _userDetailRepository;
        private readonly IUserOrganizationRepository _userOrganizationRepository;
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IUserPositionRepository _userPositionRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CorePagingSettings _pagingSettings;
        private readonly CoreSiteSettings _siteSetting;
        private readonly GetWayServiceSettings _getWayServiceSettings;
        private readonly DnnServiceSettings _dnnServiceSetting;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        public SsoService(IUserOrganizationRepository userOrganizationRepository,
            IHttpContextAccessor httpContextAccessor,
            IOptionsSnapshot<CoreSiteSettings> settings,
            IUserRepository userRepository, ITokenRepository Repository,
            IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IOptionsSnapshot<GetWayServiceSettings> getWayServiceSettings,
            IUserDetailRepository userDetailRepository,
            IOrganizationRepository organizationRepository, IMapper mapper,
            IRequestInfo requestInfo, IRequestLanguage requestLanguage,
            IOptionsSnapshot<DnnServiceSettings> dnnservicesett,
            IUserPositionRepository userPositionRepository)
        {
            _userPositionRepository = userPositionRepository;
            _httpContextAccessor = httpContextAccessor;
            _userOrganizationRepository = userOrganizationRepository;
            _Repository = Repository;
            _siteSetting = settings.Value;
            _userRepository = userRepository;
            _userDetailRepository = userDetailRepository;
            _organizationRepository = organizationRepository;
            _pagingSettings = pagingSettings.Value;
            _getWayServiceSettings = getWayServiceSettings.Value;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _mapper = mapper;
            _dnnServiceSetting = dnnservicesett.Value;
        }

        public async Task<BoolResult> Authorize(CancellationToken cancellationToken)
        {
            string? token = _httpContextAccessor.HttpContext?.Request.Headers["AccessToken"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(token))
            {
                return new BoolResult() { Data = false, Message = "Token Not Found" };
            }
            var checkToken = await CheckToken(token, cancellationToken);
            if (!checkToken.Data)
            {
                return new BoolResult() { Data = false, Message = checkToken.Message };
            }
            return new BoolResult { Data = true, Message = "100" };
        }

        public async Task<BoolResult> CheckToken(string Token, CancellationToken cancellationToken)
        {
            var getByToken = await _Repository.ListByToken(Token, cancellationToken);
            if (getByToken.Count <= 0)
            {
                return new BoolResult() { Data = false, Message = "Token Not Found" };
            }
            var lastToken = getByToken.Where(w => w.ExpireDate > DateTime.Now).OrderBy(o => o.IssuDate).FirstOrDefault();
            if (lastToken == null)
            {
                return new BoolResult() { Data = false, Message = "Token Has Expired!" };
            }
            return new BoolResult { Data = true, Message = "100" };

        }

        public async Task<StringResult> GetCaptch(CancellationToken cancellationToken)
        {
            string Cap = StringGenerator.RandomConfirmationCode();
            return new StringResult { Result = true, Data = Cap, Message = "عملیات با موفقیت انجام شد" };
        }


        public async Task<GetTokenByUserNameDTO> GetTokenByUserName(GetTokenByUserNameVM model, CancellationToken cancellationToken)
        {
            string EnccyptionPassword = new Encryptor().Encrypt(model.Password, Hash_.EncryptionHashKey());
            var getUser = await _userRepository.GetByUserNameAndPassword(model.UserName, EnccyptionPassword, cancellationToken);
            if (getUser == null)
                throw new Exception("101");


            var getToken = await ManageTokens(getUser.UserId, null, null, cancellationToken);
            if (!getToken.Result)
                throw new Exception(getToken.Message);

            var getOrgs = await GetUserOrganizations(getToken.Data, cancellationToken);
            getUser.DefaultOrganizationId = -1;
            await _userRepository.UpdateAsync(getUser, cancellationToken);
            if (_dnnServiceSetting != null && string.IsNullOrWhiteSpace(_dnnServiceSetting.SetTokenUrl) == false)
            {
                var t = await RestService.Post(_dnnServiceSetting.SetTokenUrl, "", new
                {

                    UserId = getUser.UserId,
                    Token = getToken.Data,
                    Key = _dnnServiceSetting.ApiKey,

                }.ToJson(), null);
            }
            GetTokenByUserNameDTO res = new GetTokenByUserNameDTO
            {
                Organnizations = getOrgs,
                Token = getToken.Data
            };
            return res;
        }

        public async Task<GetTokenByOrganizationDTO> GetTokenByOrganization(int OrgId, CancellationToken cancellationToken)
        {
            string? token = _httpContextAccessor.HttpContext?.Request.Headers["AccessToken"].FirstOrDefault();
            var getTokenData = await _Repository.ListByToken(token, cancellationToken);
            if (getTokenData.Count <= 0)
                throw new Exception("114");
            var getUser = await _userRepository.GetByUserId(_requestInfo.UserId, cancellationToken, o => o.UserOrganizations);
            if (getUser == null)
                throw new Exception("115");

            if (getUser.UserOrganizations.Count <= 0)
                throw new Exception("116");

            if (getUser.UserOrganizations.Any(w => w.OrganizationId == OrgId) == false)
                throw new Exception("117");

            var getToken = await ManageTokens(_requestInfo.UserId, OrgId, null, cancellationToken);
            if (!getToken.Result)
                throw new Exception(getToken.Message);
            _httpContextAccessor.HttpContext.Response.Headers.Remove("AccessToken");
            _httpContextAccessor.HttpContext.Response.Headers.Add("AccessToken", getToken.Data);
            getUser.DefaultOrganizationId = OrgId;
            await _userRepository.UpdateAsync(getUser, cancellationToken);
            List<PositionDtoForSSO> roleDtoForSSOs = new List<PositionDtoForSSO>();
            var userpos = await _userPositionRepository.GetByUserIdAndOrganizationIdAsync(getUser.UserId, OrgId, cancellationToken, O => O.Position);
            foreach (var item in userpos)
            {
                roleDtoForSSOs.Add(new PositionDtoForSSO
                {
                    PositionId = item.PositionId,
                    PositionName = LanguageManager.TryGetValueByLanguage(item.Position?.JobName, _requestLanguage.Language)
                });
            }
            GetTokenByOrganizationDTO res = new GetTokenByOrganizationDTO
            {
                Token = getToken.Data,
                UserPositions = roleDtoForSSOs
            };
            return res;
        }

        public async Task<StringResult> GetTokenByUserPosition(int PositionId, CancellationToken cancellationToken)
        {
            string? token = _httpContextAccessor.HttpContext?.Request.Headers["AccessToken"].FirstOrDefault();
            if (token == null)
            {
                return new StringResult() { Result = false, Message = "Token Not Found" };
            }
            var getTokenData = await _Repository.ListByToken(token, cancellationToken);
            if (getTokenData.Count <= 0)
            {
                return new StringResult() { Result = false, Message = "Token Not Found" };
            }
            if (_requestInfo.OrganizationId <= 0)
            {
                return new StringResult() { Result = false, Message = "Organization Not Found" };
            }
            if (_requestInfo.UserId <= 0)
            {
                return new StringResult() { Result = false, Message = "User Not Found" };
            }
            var getUser = await _userRepository.GetByUserId(_requestInfo.UserId, cancellationToken, o => o.UserPositions);
            if (getUser == null)
            {
                return new StringResult() { Result = false, Message = "User Not Found" };
            }
            if (getUser.UserPositions.Count <= 0)
            {
                return new StringResult() { Result = false, Message = "Position Not Found" };
            }
            var checkOrg = getUser.UserPositions.Where(w => w.PositionId == PositionId);
            if (checkOrg.Count() <= 0)
            {
                return new StringResult() { Result = false, Message = "Position Not Found" };
            }
            var getToken = await ManageTokens(_requestInfo.UserId, _requestInfo.OrganizationId, PositionId, cancellationToken);
            if (!getToken.Result)
            {
                return new StringResult() { Result = false, Message = getToken.Message };
            }

            return new StringResult { Result = true, Data = getToken.Data, Message = "100" };

        }

        public async Task<StringResult> RefreshToken(CancellationToken cancellationToken)
        {
            if (_requestInfo.UserId < 0)
            {
                return new StringResult() { Result = false, Message = "Token Not Correct" };
            }
            var getToken = await ManageTokens(_requestInfo.UserId, _requestInfo.OrganizationId, _requestInfo.PositionId, cancellationToken);
            if (!getToken.Result)
            {
                return new StringResult() { Result = false, Message = "Token Not Correct" };
            }

            return new StringResult { Result = true, Data = getToken.Data, Message = "100" };
        }

        public async Task<BoolResult> RemoveToken(CancellationToken cancellationToken)
        {
            string? token = _httpContextAccessor.HttpContext?.Request.Headers["AccessToken"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(token))
                return new BoolResult() { Data = false, Message = "Token Not Found" };

            var getByToken = await _Repository.ListByToken(token, cancellationToken);
            if (getByToken.Count == 0)
            {
                throw new Exception("103");
            }
            await _Repository.DeleteRangeAsync(getByToken, cancellationToken);
            return new BoolResult { Data = true, Message = "100" };
        }

        public async Task<List<OrganizarionForUserOrgsDto>> GetUserOrganizations(string token, CancellationToken cancellationToken)
        {
            var getTokenData = await _Repository.ListByToken(token, cancellationToken);
            if (getTokenData == null)
                throw new Exception("114");
            var model = new Subsidy_UserOrganization_List_Input_Model()
            {
                userId = getTokenData.First().UserId,
                pageIndex = 1,
                pageSize = int.MaxValue,
            };
            var result = await _userOrganizationRepository.GetByParam(model);


            var listUserOrgs = result.data.result.Adapt<List<UserOrganization>>();// await _userOrganizationRepository.GetByUserId(getTokenData.First().UserId, cancellationToken);
            List<OrganizarionForUserOrgsDto> organizarionDtos = new List<OrganizarionForUserOrgsDto>();

            foreach (var item in listUserOrgs)
            {
                organizarionDtos.Add(new OrganizarionForUserOrgsDto
                {
                    Id = item.Organization.Id,
                    Name = LanguageManager.TryGetValueByLanguage(item.Organization.Name, _requestLanguage.Language)
                });
            }
            return organizarionDtos;
        }

        public async Task<List<PositionDtoForSSO>> GetUserOrganizationPosition(int OrgId, CancellationToken cancellationToken)
        {
            if (!_httpContextAccessor.HttpContext.Request.Headers.Any(h => h.Key == "AccessToken"))
                throw new Exception("110");
            string token = _httpContextAccessor.HttpContext.Request.Headers["AccessToken"].FirstOrDefault();
            var getUserClaime = ClaimExtensions.GetClaimeByType(token, ClaimToken.UserId);
            if (string.IsNullOrWhiteSpace(getUserClaime))
                throw new Exception("118");

            var getdata = await _userPositionRepository.GetByUserIdAndOrganizationIdAsync(int.Parse(getUserClaime), OrgId, cancellationToken);
            if (getdata.Count <= 0)
                throw new Exception("119");

            List<PositionDtoForSSO> roleDtoForSSOs = new List<PositionDtoForSSO>();
            foreach (var item in getdata)
            {
                roleDtoForSSOs.Add(new PositionDtoForSSO
                {
                    PositionId = item.PositionId,
                    PositionName = item.Position?.Name
                });
            }
            return null;
        }

        public TokenDetailDto GetTokenDetaile(CancellationToken cancellationToken)
        {
            string token = _httpContextAccessor.HttpContext.Request.Headers["AccessToken"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(token))
                throw new Exception("111");

            var getUserIdClaime = ClaimExtensions.GetClaimeByType(token, ClaimToken.UserId);
            if (string.IsNullOrWhiteSpace(getUserIdClaime))
                throw new Exception("118");
            var getOrgIdClaime = ClaimExtensions.GetClaimeByType(token, ClaimToken.OrganizationId);
            if (string.IsNullOrWhiteSpace(getOrgIdClaime))
                throw new Exception("117");

            var getPositionClaime = ClaimExtensions.GetClaimeByType(token, ClaimToken.PositionId);
            if (string.IsNullOrWhiteSpace(getPositionClaime))
                throw new Exception("119");

            return new TokenDetailDto
            {
                OrganizationId = int.Parse(getOrgIdClaime),
                PositionId = int.Parse(getPositionClaime),
                UserId = int.Parse(getUserIdClaime),
            };

        }

        public async Task<BoolResult> SendOTP(SendOTPVM sendOTPVM, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByUserName(sendOTPVM.UsernameOrMobile, cancellationToken);
            if (user == null)
            {
                user = await _userRepository.GetByMobileAsync(sendOTPVM.UsernameOrMobile, cancellationToken);
            }
            if (user == null)
            {
                return new BoolResult() { Data = false, Message = "User Not Found" };
            }
            if (string.IsNullOrWhiteSpace(user.Mobile))
            {
                return new BoolResult() { Data = false, Message = "Mobile in empty" };
            }
            var userDetail = await _userDetailRepository.GetByUserId(user.UserId, cancellationToken);
            if (userDetail == null)
            {
                return new BoolResult() { Data = false, Message = "User Not Found" };
            }
            if (string.IsNullOrWhiteSpace(userDetail.OtpCode) == false)
            {
                var oldotp = userDetail.OtpCode.ToObject<UserOtpCode>();
                if (oldotp.ExpireTime > DateTime.Now)
                {
                    return new BoolResult() { Data = false, Message = $"wait for {(oldotp.ExpireTime - DateTime.Now).TotalSeconds} sec" };
                }
            }
            Guid token;
            if (user.DefaultOrganizationId < 1)
            {
                token = _siteSetting.DefaultSmsToken;
            }
            else
            {
                var org = await _organizationRepository.GetByIdAsync(cancellationToken, user.DefaultOrganizationId);
                if (org == null || org.Token == null)
                {
                    throw new Exception("120");
                }
                token = org.Token.Value;
            }
            var otp = new UserOtpCode()
            {
                OtpCode = new Random().Next(100000, 999999).ToString(),
                ExpireTime = DateTime.Now.AddSeconds(_siteSetting.OtpExpireTime),
                UseCount = 0
            };
            userDetail.OtpCode = otp.ToJson();
            await _userDetailRepository.UpdateAsync(userDetail, cancellationToken);
            return new BoolResult() { Data = true, Message = $@"Test Environment Otp:{otp.OtpCode}-AppHash:{sendOTPVM.AppHash}" };
            var send = new SendNotificationVM()
            {
                Email = user.Email ?? "",
                Mobile = user.Mobile,
                TypeKey = nameof(NotificationTypeKey.SendOtp).ToString(),
                language = Language.Persian,
                Token = token,
                KeyValues = new Dictionary<string, string>()
                 {
                    {NotificationKey.DisplayName.ToString(), LanguageManager.TryGetValueByLanguage( user.DisplayName,Language.Persian) },
                    { NotificationKey.OtpCode.ToString(), otp.OtpCode},
                 }
            };
            try
            {
                return await HRBoxLibrary.Helper.ApiTools.RestService.Post<BoolResult>(_getWayServiceSettings.AppUrl, "api/v1/Notification/SendSmsAndEmail"
                    , send.ToJson(), _httpContextAccessor.HttpContext.Request.Headers);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<GetTokenByUserNameDTO> LoginByOTP(LoginByOTPVM loginByOTPVM, CancellationToken cancellationToken)
        {
            var getUser = await _userRepository.GetByUserName(loginByOTPVM.UsernameOrMobile, cancellationToken);
            if (getUser == null)
            {
                getUser = await _userRepository.GetByMobileAsync(loginByOTPVM.UsernameOrMobile, cancellationToken);
            }
            if (getUser == null)
            {
                throw new Exception("116");
            }
            var userDetail = await _userDetailRepository.GetByUserId(getUser.UserId, cancellationToken);
            if (string.IsNullOrWhiteSpace(userDetail.OtpCode))
            {
                throw new Exception($"Otp Not Found");
            }
            var oldotp = userDetail.OtpCode.ToObject<UserOtpCode>();
            if (oldotp.ExpireTime < DateTime.Now)
            {
                throw new Exception($"Otp Has Expired!");
            }
            if (loginByOTPVM.OtpCode.Equals(oldotp.OtpCode) == false)
            {
                throw new Exception($"Otp Not Match");
            }
            userDetail.OtpCode = null;
            await _userDetailRepository.UpdateAsync(userDetail, cancellationToken);
            var getToken = await ManageTokens(getUser.UserId, null, null, cancellationToken);
            if (!getToken.Result)
                throw new Exception(getToken.Message);

            var getOrgs = await GetUserOrganizations(getToken.Data, cancellationToken);

            GetTokenByUserNameDTO res = new GetTokenByUserNameDTO
            {
                Organnizations = getOrgs,
                Token = getToken.Data
            };
            return res;
        }

        public async Task<BoolResult> ResetPasswordByGuidCode(ResetPasswoedByOTPVM loginByOTPVM, CancellationToken cancellationToken)
        {
            if (loginByOTPVM.NewPassword != loginByOTPVM.NewPasswordRepeat)
            {
                return new BoolResult() { Data = false, Message = "Error On Password Repeat" };
            }
            var getUser = await _userRepository.GetByUserName(loginByOTPVM.UsernameOrMobile, cancellationToken);
            if (getUser == null)
            {
                getUser = await _userRepository.GetByMobileAsync(loginByOTPVM.UsernameOrMobile, cancellationToken);
            }
            if (getUser == null)
            {
                return new BoolResult() { Data = false, Message = "User Not Found" };
            }
            var userDetail = await _userDetailRepository.GetByUserId(getUser.UserId, cancellationToken);
            if (userDetail == null)
            {
                return new BoolResult() { Data = false, Message = "User Not Found" };
            }
            if (string.IsNullOrWhiteSpace(userDetail.OtpCode))
            {
                return new BoolResult() { Data = false, Message = "Otp Not Found" };
            }
            var oldotp = userDetail.OtpCode.ToObject<UserOtpCode>();
            if (oldotp.ExpireTime < DateTime.Now)
            {
                return new BoolResult() { Data = false, Message = "Guid Has Expired!" };
            }
            if (loginByOTPVM.GuidCode.Equals(oldotp.OtpGuid) == false)
            {
                return new BoolResult() { Data = false, Message = "Guid Not Match" };
            }
            userDetail.OtpCode = null;
            await _userDetailRepository.UpdateAsync(userDetail, cancellationToken);
            string EnccyptionPassword = new Encryptor().Encrypt(loginByOTPVM.NewPassword, Hash_.EncryptionHashKey());
            getUser.Password = EnccyptionPassword;
            await _userRepository.UpdateAsync(getUser, cancellationToken);
            return new BoolResult() { Data = true, Message = "Update Password is Success" };
        }
        public async Task<GuidResult> CheckOTP(ResetPasswoedCheckOTP loginByOTPVM, CancellationToken cancellationToken)
        {
            var getUser = await _userRepository.GetByUserName(loginByOTPVM.UsernameOrMobile, cancellationToken);
            if (getUser == null)
            {
                getUser = await _userRepository.GetByMobileAsync(loginByOTPVM.UsernameOrMobile, cancellationToken);
            }
            if (getUser == null)
            {
                return new GuidResult() { Success = false, Message = "User Not Found" };
            }
            var userDetail = await _userDetailRepository.GetByUserId(getUser.UserId, cancellationToken);
            if (string.IsNullOrWhiteSpace(userDetail?.OtpCode))
            {
                return new GuidResult() { Success = false, Message = "Otp Not Found" };
            }
            var oldotp = userDetail.OtpCode.ToObject<UserOtpCode>();
            if (oldotp.ExpireTime < DateTime.Now)
            {
                return new GuidResult() { Success = false, Message = "Otp Has Expire" };
            }
            if (loginByOTPVM.OtpCode.Equals(oldotp.OtpCode) == false)
            {
                return new GuidResult() { Success = false, Message = "Otp Not Match" };
            }
            var data = new UserOtpCode()
            {
                ExpireTime = DateTime.Now.AddMinutes(10),
                OtpGuid = Guid.NewGuid(),
            };
            userDetail.OtpCode = data.ToJson();
            await _userDetailRepository.UpdateAsync(userDetail, cancellationToken);
            return new GuidResult() { Success = true, Data = data.OtpGuid, Message = "Otp Is Match" };
        }

        #region Private

        private async Task<StringResult> ManageTokens(long UserId, int? OrganizationId, int? PositionId, CancellationToken cancellationToken)
        {
            try
            {
                bool RemoveExistingToken = true;
                string TokenString = string.Empty;
                var getUser = await _userRepository.GetByUserId(UserId, cancellationToken);
                var checkActiveToken = await _Repository.ListByUserIdNoPaging(UserId, cancellationToken);
                if (checkActiveToken.Count <= 0)
                    RemoveExistingToken = false;
                else
                    RemoveExistingToken = true;

                TokenString = await GenerateTokenAsync(getUser.Username, getUser.UserId, OrganizationId, PositionId);

                Token _token = new Token
                {
                    ExpireDate = DateTime.Now.AddHours(1),
                    Id = Guid.NewGuid(),
                    IssuDate = DateTime.Now,
                    UserId = getUser.UserId,
                    Jwttoken = TokenString,
                    CreatedOnDate = DateTime.Now,
                };

                if (RemoveExistingToken)
                    await _Repository.DeleteRangeAsync(checkActiveToken, cancellationToken);

                await _Repository.AddAsync(_token, cancellationToken);

                return new StringResult { Result = true, Data = TokenString, Message = "100" };

            }
            catch (Exception ex)
            {
                return new StringResult { Result = false, Data = string.Empty, Message = ex.Message };
            }
        }

        private async Task<string> GenerateTokenAsync(string UserName, long UserId, int? OrganizationId, int? PositionId)
        {
            var secretKey = Encoding.UTF8.GetBytes(_siteSetting.Jwt.Key);
            var signingCredentials = new SigningCredentials(new SymmetricSecurityKey(secretKey),
                SecurityAlgorithms.HmacSha256Signature);

            var claims = await _setClaimsAsync(UserName, UserId, OrganizationId, PositionId);

            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = _siteSetting.Jwt.Issuer,
                Audience = _siteSetting.Jwt.Issuer,
                IssuedAt = DateTime.Now,
                NotBefore = DateTime.Now.AddMinutes(_siteSetting.Jwt.NotBeforeMinutes),
                Expires = DateTime.Now.AddMinutes(_siteSetting.Jwt.ExpirationMinutes),
                SigningCredentials = signingCredentials,
                Subject = new ClaimsIdentity(claims)
            };


            var tokenHandler = new JwtSecurityTokenHandler();

            var securityToken = tokenHandler.CreateToken(descriptor);

            var jwt = tokenHandler.WriteToken(securityToken);

            return jwt;
        }

        private async Task<IEnumerable<Claim>> _setClaimsAsync(string UserName, long UserId, int? OrganizationId, int? PositionId)
        {
            var userClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, UserName),
                new Claim(ClaimToken.UserId.ToString(), UserId.ToString()),
                new Claim(ClaimToken.PositionId.ToString(), PositionId !=null ? PositionId.ToString() : string.Empty),
                new Claim(ClaimToken.OrganizationId.ToString(), OrganizationId !=null ? OrganizationId.ToString() : string.Empty),
            };
            return userClaims;
        }
        #endregion
    }
}
