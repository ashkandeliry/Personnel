using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Elastics;
using HRBoxLibrary.Helper.Encryption;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MultiLanguage.Helper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace PersonelManagement.Domain
{
    public class SsoService : ISsoService
    {
        private readonly ITokenRepository _tokenRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserDetailRepository _userDetailRepository;
        private readonly IUserService _userService;
        private readonly IUserOrganizationRepository _userOrganizationRepository;
        private readonly IOrganizationRepository _organizationRepository;
        private readonly IUserPositionRepository _userPositionRepository;
        private readonly IPositionRepository _positionRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CorePagingSettings _pagingSettings;
        private readonly CoreSiteSettings _siteSetting;
        private readonly GetWayServiceSettings _getWayServiceSettings;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IMemoryCache _cache;
        private readonly IGenericElasticService<User> _elasticSearch;
        public SsoService(IUserOrganizationRepository userOrganizationRepository,
            IHttpContextAccessor httpContextAccessor,
            IGenericElasticService<User> elasticSearch,
            IOptionsSnapshot<CoreSiteSettings> settings,
            IUserRepository userRepository, ITokenRepository tokenRepository,
            IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IOptionsSnapshot<GetWayServiceSettings> getWayServiceSettings,
            IUserDetailRepository userDetailRepository,
            IOrganizationRepository organizationRepository,
            IRequestInfo requestInfo, IRequestLanguage requestLanguage,
            IUserPositionRepository userPositionRepository, IPositionRepository positionRepository, IUserService userService, IMemoryCache cache)
        {
            _userPositionRepository = userPositionRepository;
            _httpContextAccessor = httpContextAccessor;
            _userOrganizationRepository = userOrganizationRepository;
            _tokenRepository = tokenRepository;
            _siteSetting = settings.Value;
            _userRepository = userRepository;
            _elasticSearch = elasticSearch;
            _userDetailRepository = userDetailRepository;
            _organizationRepository = organizationRepository;
            _pagingSettings = pagingSettings.Value;
            _getWayServiceSettings = getWayServiceSettings.Value;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _positionRepository = positionRepository;
            _userService = userService;
            _cache = cache;
        }

        public async Task<BoolResult> Authorize(CancellationToken cancellationToken)
        {
            var authHeader = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();

            var token = authHeader?.Replace("Bearer ", "");
            if (string.IsNullOrWhiteSpace(token))
            {
                return new BoolResult() { Data = false, Message = "142" };//توکن یافت نشد
            }
            var checkToken = await CheckToken(token, cancellationToken);
            if (!checkToken.Data)
            {
                return new BoolResult() { Data = false, Message = checkToken.Message };
            }
            return new BoolResult { Data = true, Message = "200" };
        }


        public async Task<BoolResult> CheckToken(string token, CancellationToken cancellationToken)
        {
            var model = new Token_List_Input_Model
            {
                JWTToken = token
            };
            var spResult = await _tokenRepository.GetByParams(model);
            if (spResult == null || spResult.data == null)
                return new BoolResult { Data = false, Message = "144" };//پاسخ خالی از سمت پایگاه داده
            var tokens = spResult.data.result ?? new List<TokenVM>();
            if (tokens.Count <= 0)
                return new BoolResult { Data = false, Message = "142" };
            var now = DateTime.UtcNow;
            var validToken = tokens
                .Where(t => t.ExpireDate > now)
                .OrderByDescending(t => t.IssuDate)
                .FirstOrDefault();

            if (validToken == null)
                return new BoolResult { Data = false, Message = "145" };

            return new BoolResult { Data = true, Message = "200" };
        }


        public async Task<StringResult> GetCaptch(CancellationToken cancellationToken)
        {
            string Cap = StringGenerator.RandomConfirmationCode();
            return new StringResult { Result = true, Data = Cap, Message = "200" };
        }


        public async Task<UserTokenDTO> GetTokenByUserName(GetTokenByUserNameVM model, CancellationToken cancellationToken)
        {
            #region lock username by request count in a time period
            string cacheKey = $"LoginAttempt_{model.UserName}";

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(_siteSetting.UserAccountLockMinuts))
                .SetSize(1);
            ;

            if (_cache.TryGetValue(cacheKey, out LoginAttemptVM? attempt))
            {
                if ((DateTime.UtcNow - attempt.LastAttemptTime).TotalMinutes > _siteSetting.UserAccountLockMinuts)
                {
                    attempt = new LoginAttemptVM
                    {
                        UserName = model.UserName,
                        FailedAttempts = 0,
                        LastAttemptTime = DateTime.UtcNow
                    };
                }
                else
                {
                    attempt.FailedAttempts++;
                    attempt.LastAttemptTime = DateTime.UtcNow;
                }

                _cache.Set(cacheKey, attempt, cacheOptions);

                if (attempt.FailedAttempts >= _siteSetting.UserAccountLockAttemptCount)
                {
                    throw new Exception("176");//User account is locked due to too many failed login attempts.
                }
            }
            else
            {
                var newAttempt = new LoginAttemptVM
                {
                    UserName = model.UserName,
                    FailedAttempts = 0,
                    LastAttemptTime = DateTime.UtcNow
                };
                _cache.Set(cacheKey, newAttempt, cacheOptions);
            }

            #endregion


            #region generate token 

            string encryptPass = new Encryptor().Encrypt(model.Password, Hash_.EncryptionHashKey());

            long userId = 0;

            var es_res = await _elasticSearch.SearchAsync(s => s.ElasticWhere(
                p => p.Term(
                    t => t.Field(f => f.Username).Value(model.UserName)
                    )
                ,
                p => p.Term(
                    t => t.Field(f => f.Password).Value(encryptPass)
                    )
                ));
            if (es_res != null)
            {
                if (es_res.Count() > 0)
                {
                    userId = es_res.First().UserId;
                }

            }
            if (/*es_res.Count() <= 0 ||*/ es_res == null)
            {
                var getUser = await _userRepository.GetByUserNameAndPassword(model.UserName, encryptPass, cancellationToken);
                if (getUser == null)
                    throw new Exception("177");
                _cache.Remove(cacheKey);
                userId = getUser.UserId;
            }


            var userPositions = await _userPositionRepository.GetByUserIdAsync(userId, cancellationToken);
            var positions = await _positionRepository.GetByIds(userPositions.Select(s => s.PositionId).Distinct().ToList(), cancellationToken);
            var organizations = await _organizationRepository.GetByIds(positions.Select(s => s.OrganizationId!.Value).Distinct().ToList(), cancellationToken);
            var user = await _userService.GetAsync(userId, cancellationToken);
            string prifile = user.Profiles.Count <= 0 ? string.Empty : user.Profiles.First().url;
            List<UserPositionDtoForSSO> result = new List<UserPositionDtoForSSO>();
            foreach (var item in userPositions)
            {
                int organizationId = positions.Where(w => w.Id == item.PositionId).First().OrganizationId!.Value;
                var orgName = LanguageManager.FilterByLanguage(organizations.Where(w => w.Id == organizationId).First().Name, _requestLanguage.Language).data;
                var positionName = LanguageManager.FilterByLanguage(positions.Where(w => w.Id == item.PositionId).First().Name, _requestLanguage.Language).data;
                UserPositionDtoForSSO res = new UserPositionDtoForSSO
                {
                    Profile = prifile,
                    UserFirstName = user.FirstName,
                    UserLastName = user.LastName,
                    UserOrganizationName = orgName,
                    UserPositionName = positionName,
                    PositionId = item.PositionId
                };
                result.Add(res);
            }
            if (result.Count <= 0)
                throw new Exception("178");//no position or oranization set to user.

            string token = string.Empty;
            if (userPositions.Count <= 1)
            {
                int positionId = userPositions.First().PositionId;
                int organizationId = positions.Where(w => w.Id == positionId).First().OrganizationId!.Value;
                var getToken = await ManageTokens(userId, organizationId, positionId, cancellationToken);
                if (!getToken.Result)
                    throw new Exception(getToken.Message);
                token = getToken.Data;
            }
            else
            {
                var getToken = await ManageTokens(userId, null, null, cancellationToken);
                if (!getToken.Result)
                    throw new Exception(getToken.Message);
                token = getToken.Data;
            }

            UserTokenDTO output = new UserTokenDTO
            {
                Token = token,
                UserPositions = result
            };
            return output;

            #endregion

        }

        public async Task<GetTokenByOrganizationDTO> GetTokenByOrganization(int OrgId, CancellationToken cancellationToken)
        {
            string? token = _httpContextAccessor.HttpContext?.GetAccessToken();
            var model = new Token_List_Input_Model
            {
                JWTToken = token
            };
            var getTokenData = await _tokenRepository.GetByParams(model);
            var tokens = getTokenData.data.result ?? new List<TokenVM>();
            if (tokens.Count <= 0)
                throw new Exception("142");//توکن یافت نشد
            var getUser = await _userRepository.GetByUserId(_requestInfo.UserId, cancellationToken);
            if (getUser == null)
                throw new Exception("167");//کاربر یافت نشد

            var userOrganizations = await _userOrganizationRepository.GetByUserIdAsync(getUser.UserId, cancellationToken);

            if (userOrganizations.Count <= 0)
                throw new Exception("116");//هیچ سازمانی برای کاربر یافت نشد

            if (userOrganizations.Any(w => w.OrganizationId == OrgId) == false)
                throw new Exception("117");//کاربر در سازمان مورد نظر عضویت ندارد

            var getToken = await ManageTokens(_requestInfo.UserId, OrgId, null, cancellationToken);
            if (!getToken.Result)
                throw new Exception(getToken.Message);
            _httpContextAccessor.HttpContext.Response.Headers.Remove("Authorization");
            _httpContextAccessor.HttpContext.Response.Headers.Add("Authorization", getToken.Data);
            getUser.DefaultOrganizationId = OrgId;
            await _userRepository.UpdateAsync(getUser, cancellationToken);
            List<PositionDtoForSSO> roleDtoForSSOs = new List<PositionDtoForSSO>();
            var userpos = await _userPositionRepository.GetByUserIdAndOrganizationIdAsync(getUser.UserId, OrgId, cancellationToken);
            foreach (var item in userpos)
            {
                roleDtoForSSOs.Add(new PositionDtoForSSO
                {
                    PositionId = item.PositionId,
                    PositionName = LanguageManager.FilterByLanguage(item.Position?.Name, _requestLanguage.Language).data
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
            string? token = _httpContextAccessor.HttpContext?.GetAccessToken();
            if (token == null)
            {
                return new StringResult() { Result = false, Message = "142" };//توکن یافت نشد
            }
            var model = new Token_List_Input_Model
            {
                JWTToken = token
            };
            var getTokenData = await _tokenRepository.GetByParams(model);
            var tokens = getTokenData.data.result ?? new List<TokenVM>();
            if (tokens.Count <= 0)
            {
                return new StringResult() { Result = false, Message = "142" };//توکن یافت نشد
            }
            if (_requestInfo.OrganizationId <= 0)
            {
                return new StringResult() { Result = false, Message = "146" };//سازمان یافت نشد
            }
            if (_requestInfo.UserId <= 0)
            {
                return new StringResult() { Result = false, Message = "167" };//کاربر یافت نشد
            }

            var getUser = await _userRepository.GetByUserId(_requestInfo.UserId, cancellationToken);
            if (getUser == null)
            {
                return new StringResult() { Result = false, Message = "167" };//کاربر یافت نشد
            }

            var userPositions = await _userPositionRepository.GetByUserIdAsync(getUser.UserId, cancellationToken);
            var checkOrg = userPositions.Where(w => w.PositionId == PositionId);
            if (checkOrg.Count() <= 0)
            {
                return new StringResult() { Result = false, Message = "147" };
            }
            var getToken = await ManageTokens(_requestInfo.UserId, _requestInfo.OrganizationId, PositionId, cancellationToken);
            if (!getToken.Result)
            {
                return new StringResult() { Result = false, Message = getToken.Message };
            }

            return new StringResult { Result = true, Data = getToken.Data, Message = "200" };

        }

        public async Task<StringResult> RefreshToken(CancellationToken cancellationToken)
        {
            if (_requestInfo.UserId < 0)
            {
                return new StringResult() { Result = false, Message = "153" };//Token Not Correct 
            }
            var getToken = await ManageTokens(_requestInfo.UserId, _requestInfo.OrganizationId, _requestInfo.PositionId, cancellationToken);
            if (!getToken.Result)
            {
                return new StringResult() { Result = false, Message = "153" };//Token Not Correct
            }

            return new StringResult { Result = true, Data = getToken.Data, Message = "200" };
        }

        public async Task<BoolResult> RemoveToken(CancellationToken cancellationToken)
        {
            string? token = _httpContextAccessor.HttpContext?.GetAccessToken();
            if (string.IsNullOrWhiteSpace(token))
                return new BoolResult() { Data = false, Message = "142" };//توکن یافت نشد
            var model = new Token_List_Input_Model
            {
                JWTToken = token
            };
            var getTokenData = await _tokenRepository.GetByParams(model);
            var tokens = getTokenData.data.result ?? new List<TokenVM>();
            if (tokens.Count == 0)
            {
                throw new Exception("142");//توکن یافت نشد
            }
            var tokenEntities = tokens.Select(x => new Token
            {
                Id = x.Id,
                UserId = x.UserId,
                ExpireDate = x.ExpireDate,
                IssuDate = x.IssuDate,
                Jwttoken = x.JWTToken,
                CreatedOnDate = x.CreatedOnDate
            }).ToList();

            await _tokenRepository.DeleteRangeAsync(tokenEntities, cancellationToken);

            return new BoolResult { Data = true, Message = "200" };
        }

        public async Task<List<OrganizarionForUserOrgsDto>> GetUserOrganizations(long userId, CancellationToken cancellationToken)
        {
            List<OrganizarionForUserOrgsDto> dto = new List<OrganizarionForUserOrgsDto>();

            var userOrg = await _userOrganizationRepository.GetByUserIdAsync(userId, cancellationToken);
            if (userOrg.Count <= 0)
                throw new Exception("organization not found for user.");

            foreach (var item in userOrg)
            {
                dto.Add(new OrganizarionForUserOrgsDto
                {
                    Id = item.Organization.Id,
                    Name = LanguageManager.TryGetValueByLanguage(item.Organization.Name, _requestLanguage.Language)
                });
            }
            return dto;
        }


        public async Task<List<PositionDtoForSSO>> GetUserOrganizationPosition(int OrgId, CancellationToken cancellationToken)
        {
            string? token = _httpContextAccessor.HttpContext?.GetAccessToken();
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
            var authHeader = _httpContextAccessor.HttpContext?
    .Request.Headers["Authorization"].ToString();

            var token = authHeader?.Replace("Bearer ", "");

            if (string.IsNullOrWhiteSpace(token))
                throw new Exception("111");//توکن دسترسی یافت نشد یا نامعتبر است

            var getUserIdClaime = ClaimExtensions.GetClaimeByType(token, ClaimToken.UserId);
            if (string.IsNullOrWhiteSpace(getUserIdClaime))
                throw new Exception("118");//شناسه کاربر در توکن یافت نشد
            var getOrgIdClaime = ClaimExtensions.GetClaimeByType(token, ClaimToken.OrganizationId);
            //if (string.IsNullOrWhiteSpace(getOrgIdClaime))
            //    throw new Exception("117");//کاربر در سازمان مورد نظر عضویت ندارد

            var getPositionClaime = ClaimExtensions.GetClaimeByType(token, ClaimToken.PositionId);
            //if (string.IsNullOrWhiteSpace(getPositionClaime))
            //    throw new Exception("119");//شناسه سمت در توکن یافت نشد

            return new TokenDetailDto
            {
                OrganizationId = string.IsNullOrWhiteSpace(getOrgIdClaime) ? null : int.Parse(getOrgIdClaime),
                PositionId = string.IsNullOrWhiteSpace(getPositionClaime) ? null : int.Parse(getPositionClaime),
                UserId = long.Parse(getUserIdClaime),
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
                return new BoolResult() { Data = false, Message = "167" };//User Not Found
            }
            if (string.IsNullOrWhiteSpace(user.Mobile))
            {
                return new BoolResult() { Data = false, Message = "154" };//Mobile is empty
            }
            var userDetail = await _userDetailRepository.GetByUserIdAsync(user.UserId, cancellationToken);
            if (userDetail == null)
            {
                return new BoolResult() { Data = false, Message = "167" };//User Not Found
            }
            if (string.IsNullOrWhiteSpace(userDetail.OtpCode) == false)
            {
                if (userDetail.OtpCode.StartsWith('{') & userDetail.OtpCode.EndsWith('}'))
                {
                    var oldotp = userDetail.OtpCode.ToObject<UserOtpCode>();
                    if (oldotp.ExpireTime > DateTime.Now)
                    {
                        return new BoolResult() { Data = false, Message = $"wait for {(oldotp.ExpireTime - DateTime.Now).TotalSeconds} sec" };
                    }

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
                UseCount = 0,
                OtpGuid = Guid.NewGuid(),

            };
            userDetail.OtpCode = otp.ToJson();
            await _userDetailRepository.UpdateAsync(userDetail, cancellationToken);
            //to do deliry
            return new BoolResult() { Data = true, Message = $@"Test Environment Otp:{otp.OtpCode}-AppHash:{sendOTPVM.AppHash}-OtpGuid:{otp.OtpGuid}" };
            var send = new SendNotificationVM()
            {
                Email = user.Email ?? "",
                Mobile = user.Mobile,
                TypeKey = nameof(NotificationTypeKey.SendOtp).ToString(),
                language = Language.Persian,
                Token = token,
                KeyValues = new Dictionary<string, string>()
                 {
                    {NotificationKey.DisplayName.ToString(), "" },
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
                throw new Exception("167");//user not found
            }
            var userDetail = await _userDetailRepository.GetByUserIdAsync(getUser.UserId, cancellationToken);
            if (string.IsNullOrWhiteSpace(userDetail.OtpCode))
            {
                throw new Exception($"155");//Otp Not Found
            }
            var oldotp = userDetail.OtpCode.ToObject<UserOtpCode>();
            if (oldotp.ExpireTime < DateTime.Now)
            {
                throw new Exception($"156");//Otp Has Expired!
            }
            if (loginByOTPVM.OtpCode.Equals(oldotp.OtpCode) == false)
            {
                throw new Exception($"157");//Otp Not Match
            }
            userDetail.OtpCode = null;
            await _userDetailRepository.UpdateAsync(userDetail, cancellationToken);
            var getToken = await ManageTokens(getUser.UserId, null, null, cancellationToken);
            if (!getToken.Result)
                throw new Exception(getToken.Message);

            var getOrgs = await GetUserOrganizations(getUser.UserId, cancellationToken);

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
                return new BoolResult() { Data = false, Message = "158" };//Error On Password Repeat
            }
            var getUser = await _userRepository.GetByUserName(loginByOTPVM.UsernameOrMobile, cancellationToken);
            if (getUser == null)
            {
                getUser = await _userRepository.GetByMobileAsync(loginByOTPVM.UsernameOrMobile, cancellationToken);
            }
            if (getUser == null)
            {
                return new BoolResult() { Data = false, Message = "167" };//user not found
            }
            var userDetail = await _userDetailRepository.GetByUserIdAsync(getUser.UserId, cancellationToken);
            if (userDetail == null)
            {
                return new BoolResult() { Data = false, Message = "167" };//user not found
            }
            if (string.IsNullOrWhiteSpace(userDetail.OtpCode))
            {
                return new BoolResult() { Data = false, Message = "155" };//Otp Not Found
            }
            var oldotp = userDetail.OtpCode.ToObject<UserOtpCode>();
            if (oldotp.ExpireTime < DateTime.Now)
            {
                return new BoolResult() { Data = false, Message = "159" };//Guid Has Expired!
            }
            if (loginByOTPVM.GuidCode.Equals(oldotp.OtpGuid) == false)
            {
                return new BoolResult() { Data = false, Message = "169" };//Guid Not Match
            }
            userDetail.OtpCode = null;
            await _userDetailRepository.UpdateAsync(userDetail, cancellationToken);
            string EnccyptionPassword = new Encryptor().Encrypt(loginByOTPVM.NewPassword, Hash_.EncryptionHashKey());
            getUser.Password = EnccyptionPassword;
            await _userRepository.UpdateAsync(getUser, cancellationToken);
            return new BoolResult() { Data = true, Message = "170" };//Update Password is Success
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
                return new GuidResult() { Success = false, Message = "167" };//user not found
            }
            var userDetail = await _userDetailRepository.GetByUserIdAsync(getUser.UserId, cancellationToken);
            if (string.IsNullOrWhiteSpace(userDetail?.OtpCode))
            {
                return new GuidResult() { Success = false, Message = "155" };//Otp Not Found
            }
            var oldotp = userDetail.OtpCode.ToObject<UserOtpCode>();
            if (oldotp.ExpireTime < DateTime.Now)
            {
                return new GuidResult() { Success = false, Message = "156" };//Otp Has Expire
            }
            if (loginByOTPVM.OtpCode.Equals(oldotp.OtpCode) == false)
            {
                return new GuidResult() { Success = false, Message = "157" }; //Otp Not Match
            }
            var data = new UserOtpCode()
            {
                ExpireTime = DateTime.Now.AddMinutes(10),
                OtpGuid = Guid.NewGuid(),
            };
            userDetail.OtpCode = data.ToJson();
            await _userDetailRepository.UpdateAsync(userDetail, cancellationToken);
            return new GuidResult() { Success = true, Data = data.OtpGuid, Message = "171" };// Otp Is Match
        }

        #region Private

        private async Task<StringResult> ManageTokens(long UserId, int? OrganizationId, int? PositionId, CancellationToken cancellationToken)
        {
            try
            {
                bool RemoveExistingToken = true;
                string TokenString = string.Empty;
                var getUser = await _userRepository.GetByUserId(UserId, cancellationToken);
                var model = new Token_List_Input_Model
                {
                    UserId = UserId
                };
                var getTokenData = await _tokenRepository.GetByParams(model);
                var tokens = getTokenData.data.result ?? new List<TokenVM>();
                if (tokens.Count <= 0)
                    RemoveExistingToken = false;
                else
                    RemoveExistingToken = true;

                TokenString = await GenerateTokenAsync(getUser.Username, getUser.UserId, OrganizationId, PositionId);

                Token _token = new Token
                {
                    ExpireDate = DateTime.UtcNow.AddHours(8),//change ExpireDate to 8 hours
                    Id = Guid.NewGuid(),
                    IssuDate = DateTime.Now,
                    UserId = getUser.UserId,
                    Jwttoken = TokenString,
                    CreatedOnDate = DateTime.Now,
                };

                if (RemoveExistingToken)
                {
                    var tokenEntities = tokens.Select(x => new Token
                    {
                        Id = x.Id,
                        UserId = x.UserId,
                        ExpireDate = x.ExpireDate,
                        IssuDate = x.IssuDate,
                        Jwttoken = x.JWTToken,
                        CreatedOnDate = x.CreatedOnDate
                    }).ToList();

                    await _tokenRepository.DeleteRangeAsync(tokenEntities, cancellationToken);
                }

                await _tokenRepository.AddAsync(_token, cancellationToken);

                return new StringResult { Result = true, Data = TokenString, Message = "200" };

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
                IssuedAt = DateTime.UtcNow,
                NotBefore = DateTime.UtcNow.AddMinutes(_siteSetting.Jwt.NotBeforeMinutes),
                Expires = DateTime.UtcNow.AddMinutes(_siteSetting.Jwt.ExpirationMinutes),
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

        #region TokenService
        public async Task<BoolResult> CreateAsync(TokenInsertInputVM dto, CancellationToken cancellationToken)
        {
            var obj = dto.Adapt<Token>();
            var user = await _userRepository.GetByUserId(dto.UserId, cancellationToken);
            if (user == null)
            {
                throw new Exception("167");//user not found

            }
            obj.Id = Guid.NewGuid();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.RecordStatus = (byte)RecordStatus.On;
            obj.UserId = dto.UserId;
            await _tokenRepository.AddEntityAsync(obj, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var getData = await _tokenRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            await _tokenRepository.UpdateAsync(getData, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<TokenOuputDTO> GetAsync(Guid id, CancellationToken cancellationToken)
        {
            var getData = await _tokenRepository.GetByIdAsync(cancellationToken, id);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var res = getData.Adapt<TokenOuputDTO>();
                //var res = _mapper.Map<TokenOuputDTO>(getData);
                return res;
            }
            else
                return null;
        }

        public async Task<PagedResult<TokenDTO>> ListAsync(Token_List_Input_Model dto, int? pageSize, int? pageIndex)
        {
            return await GetByParams(dto.UserId, dto.JWTToken, dto.UserOrgId, pageSize, pageIndex);
        }
        public async Task<BoolResult> UpdateAsync(Guid id, TokenUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _tokenRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            dto.Adapt(getData);
            getData.Jwttoken = dto.JwtTokenUpdateInputVM;
            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            await _tokenRepository.UpdateAsync(getData, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        private async Task<PagedResult<TokenDTO>> GetByParams(long? userId, string? token, long? userOrgId, int? pageSize, int? pageIndex)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;
            Token_List_Input_Model dalMode = new Token_List_Input_Model();
            dalMode.pageIndex = pageIndex;
            dalMode.pageSize = PageSize;
            dalMode.UserId = userId;
            dalMode.UserOrgId = userOrgId;
            dalMode.JWTToken = token;
            var getData = await _tokenRepository.GetByParams(dalMode);

            if (getData.data.totalCount <= 0)
                return null;

            PagedResult<TokenDTO> result = new PagedResult<TokenDTO>();
            result.Results = getData.data.result.Adapt<List<TokenDTO>>();
            result.TotalCount = getData.data.totalCount;
            result.PageSize = PageSize;
            result.CurrentPage = PageIndex;

            return result;
        }

        public async Task<StringResult> GetToken(int positionId, CancellationToken cancellationToken)
        {
            TokenDetailDto tokenDetaile = GetTokenDetaile(cancellationToken);
            var user = await _userService.GetAsync(tokenDetaile.UserId, cancellationToken);
            var userPosition = await _userPositionRepository.GetByUserIdAsync(user.UserId, cancellationToken);
            var positionItem = userPosition.Where(w => w.PositionId == positionId).FirstOrDefault();
            if (positionItem == null)
                throw new Exception("position is not valid for this user");
            var position = await _positionRepository.GetByIdAsync(cancellationToken, positionItem.PositionId);
            if (position == null)
                throw new Exception("position not found ");
            if (position.DeletedOnDate != null)
                throw new Exception("position not found ");

            var organization = await _organizationRepository.GetByIdAsync(cancellationToken, position.OrganizationId);
            if (organization == null)
                throw new Exception("organization not found ");
            if (organization.DeletedOnDate != null)
                throw new Exception("organization not found ");

            var getToken = await ManageTokens(user.UserId, organization.Id, position.Id, cancellationToken);
            if (!getToken.Result)
                throw new Exception("token generation failed");
            return getToken;
        }

        #endregion
    }
}
