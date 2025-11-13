using GetWay.Core.Model;
using GetWay.Share.Model;
using GetWay.Share.Model.Enums;
using GetWay.Share.Model.FileManager;
using GetWay.Share.Model.Models;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.ApiTools;
using HRBoxLibrary.Helper.Encryption;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Messaging.Core.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using Newtonsoft.Json;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model.Models;
using PersonelManagement.Core.Service;
using Service.Core.Model.Settings;
using Service.Domain;
using System.Drawing.Printing;
using System.Transactions;
using static GetWay.Core.Model.Enums;
using static PersonelManagement.Core.Model.User.UserDapper;
namespace PersonelManagement.Domain
{
    public class UserService : Service<User, UserInsertInputVM, BoolResult, UserUpdateInputVM, BoolResult, object, BoolResult, object, UserOuputDTO, UserListFilterVM, UserOuputDTO>, IUserService
    {
        private readonly IUserRepository _UserRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IUsersLogService _usersLogService;
        private readonly IUserDetailService _userDetailService;
        private readonly IPendingUserSevice _pendingUserRepository;
        private readonly IUserOrganizationService _userOrganizationService;
        private readonly IUserRelationService _userRelationService;
        private readonly IOrganizationService _organizationService;
        private readonly GetWayServiceSettings getWayServiceSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IDocumentService _documentService;
        private readonly IUserDetailRepository _userDetailRepository;
        // private readonly IPlaces _placeService;


        public UserService(IUserRepository UserRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IUsersLogService usersLogService, IOptionsSnapshot<GetWayServiceSettings> sersetting,
            IUserDetailService userDetailService, IRequestLanguage requestLanguage, IPendingUserSevice pendingUser,
         IHttpContextAccessor httpContextAccessor, IUserOrganizationService userOrganizationService,
         IOrganizationService organizationService, IUserRelationService userRelationService, IDocumentService documentService, IUserDetailRepository userDetailRepository) : base(UserRepository, mapper)
        {
            _UserRepository = UserRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _usersLogService = usersLogService;
            _userDetailService = userDetailService;
            _requestLanguage = requestLanguage;
            _pendingUserRepository = pendingUser;
            getWayServiceSettings = sersetting.Value;
            _httpContextAccessor = httpContextAccessor;
            _userOrganizationService = userOrganizationService;
            _organizationService = organizationService;
            _documentService = documentService;
            _userRelationService = userRelationService;
            _userDetailRepository = userDetailRepository;
        }

        public async Task<BoolResult> CreateAsync(UserInsertInputVM dto, CancellationToken cancellationToken)
        {
            var getByUsername = await _UserRepository.GetByUserName(dto.Username, cancellationToken);
            if (getByUsername != null)
                return new BoolResult() { Data = false, Message = "User Not Found" };

            User objUser = dto.Adapt<User>();
            objUser.CreatedByUserId = _requestInfo.UserId;
            objUser.CreatedOnDate = DateTime.Now;
            objUser.RecordStatus = (byte)RecordStatus.On;
            objUser.IsDelete = false;
            objUser.FirstName = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.FirstName);
            objUser.LastName = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.LastName);

            UserDetailInsertInputVM objUserDetail = dto.Detail.Adapt<UserDetailInsertInputVM>();
            objUserDetail.Biography = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Detail.Biography);
            objUser.Password = new Encryptor().Encrypt(dto.Password, Hash_.EncryptionHashKey());

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _UserRepository.AddEntityAsync(objUser, cancellationToken);
                objUserDetail.UserId = result.UserId;
                await _userDetailService.CreateAsync(objUserDetail, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.UserDetails);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            if (getData.UserDetails.Count > 0)
            {
                long userDetailId = getData.UserDetails.First().Id;
                await _userDetailService.DeleteAsync(userDetailId, cancellationToken);
            }
            getData.DeletedOnDate = DateTime.Now;
            getData.IsDelete = true;
            getData.DeletedByUserId = _requestInfo.UserId;
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserRepository.UpdateAsync(getData, cancellationToken);
                await _usersLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<UserOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.UserDetails);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.FirstName, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<UserOuputDTO>();
                    res.FirstName = LanguageManager.FilterByLanguage(getData.FirstName, _requestLanguage.Language).data;
                    res.LastName = LanguageManager.FilterByLanguage(getData.LastName, _requestLanguage.Language).data;
                    if (getData.UserDetails.Count > 0)
                    {
                        res.Detail = getData.UserDetails.First().Adapt<UserOuputDTO_On_UserDetailOuputDTO>();
                        //res.Detail = _mapper.Map<UserOuputDTO_On_UserDetailOuputDTO>(getData.UserDetails.First());
                        res.Detail.Biography = LanguageManager.FilterByLanguage(getData.UserDetails.First().Biography, _requestLanguage.Language).data;
                    }
                    return res;
                }

            }
            return null;
        }

        public async Task<PagedResult<UserOuputDTO>> ListAsync(UserListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _UserRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<UserOuputDTO> PagedData = new PagedResult<UserOuputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var fiterData = LanguageManager.FilterByLanguage(item.FirstName, _requestLanguage.Language);
                if (fiterData != null && item.DeletedOnDate == null)
                {
                    var data = item.Adapt<UserOuputDTO>();
                    data.FirstName = LanguageManager.FilterByLanguage(item.FirstName, _requestLanguage.Language).data;
                    data.LastName = LanguageManager.FilterByLanguage(item.LastName, _requestLanguage.Language).data;
                    PagedData.Results.Add(data);
                }
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, UserUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UserRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.UserDetails);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            if (!string.IsNullOrWhiteSpace(dto.FirstName))
                getData.FirstName = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.FirstName, getData.FirstName);

            if (!string.IsNullOrWhiteSpace(dto.LastName))
                getData.LastName = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.LastName, getData.LastName);

            getData.Password = new Encryptor().Encrypt(dto.Password, Hash_.EncryptionHashKey());
            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;

            UserDetailUpdateInputVM? userDetailUpdateInputVM = null;
            long? userDetailId = null;
            if (dto.Detail != null)
            {
                userDetailUpdateInputVM = new UserDetailUpdateInputVM();
                userDetailUpdateInputVM = dto.Detail.Adapt<UserDetailUpdateInputVM>();
                userDetailId = getData.UserDetails.First().Id;
            }

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserRepository.UpdateAsync(getData, cancellationToken);
                await _usersLogService.CreateAsync(getData, cancellationToken);
                if (userDetailUpdateInputVM != null && userDetailId != null)
                    await _userDetailService.UpdateAsync((long)userDetailId, userDetailUpdateInputVM, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<UserOuputDTO?> GetByToken(CancellationToken cancellationToken)
        {
            var getData = await _UserRepository.GetByUserId(_requestInfo.UserId, cancellationToken);
            if (getData == null)
            {
                return null;
            }
            var fiterData = LanguageManager.FilterByLanguage(getData.FirstName, _requestLanguage.Language);
            if (fiterData != null)
            {
                var data = getData.Adapt<UserOuputDTO>();
                data.FirstName = LanguageManager.FilterByLanguage(getData.FirstName, _requestLanguage.Language).data;
                data.LastName = LanguageManager.FilterByLanguage(getData.LastName, _requestLanguage.Language).data;
                data.DisplayName = LanguageManager.FilterByLanguage(getData.DisplayName, _requestLanguage.Language).data;
                return data;
            }
            return null;
        }

        public async Task<BoolResult> UserRegistration(CreateRegistration model, CancellationToken cancellationToken)
        {
            if (ExtValidators.IsNationalCode(model.NationalCode) == false)
            {
                return new BoolResult() { Data = false, Message = "NationalCode Not Valid" };
            }
            var getCmpByNatioalCode = await _UserRepository.GetByNationalCodeAsync(model.NationalCode, cancellationToken);
            if (getCmpByNatioalCode != null)
                return new BoolResult() { Data = false, Message = "NationalCode Is Reapeat" };
            getCmpByNatioalCode = await _UserRepository.GetByMobileAsync(model.Mobile, cancellationToken);
            if (getCmpByNatioalCode != null)
                return new BoolResult() { Data = false, Message = "Mobile Is Reapeat" };
            var user = _mapper.Map<User>(model);
            user.CreatedOnDate = DateTime.UtcNow;
            user.LastModifiedOnDate = DateTime.UtcNow;
            user.DisplayName = LanguageManager.ModelNormalizer(model.FirstName + " " + model.LastName, _requestLanguage.Language);
            user.Username = model.NationalCode;
            user.FirstName = LanguageManager.ModelNormalizer(model.FirstName, _requestLanguage.Language);
            user.LastName = LanguageManager.ModelNormalizer(model.LastName, _requestLanguage.Language);
            user.IsSuperUser = false;
            user.IsDelete = false;
            user.Password = new Encryptor().Encrypt(model.Password, Hash_.EncryptionHashKey());
            UserDetail userDetail = new UserDetail
            {
                CreatedOnDate = DateTime.UtcNow,
                LastModifiedOnDate = DateTime.UtcNow,
            };
            Organization organization = new Organization();
            UserOrganization userOrganization = new UserOrganization();
            if (model.registrationType == RegistrationType.KarFarma)
            {
                organization.Name = LanguageManager.ModelNormalizer(model.CompanyName, _requestLanguage.Language);
                organization.CreatedOnDate = DateTime.UtcNow;
                organization.LastModifiedOnDate = DateTime.UtcNow;
                organization.RegisterDate = DateTime.UtcNow;
                organization.Token = Guid.NewGuid();

                userOrganization.CreatedOnDate = DateTime.Now;
                userOrganization.LastModifiedOnDate = DateTime.Now;
                userOrganization.OrganizationId = organization.Id;
            }
            var penduser = await _pendingUserRepository.GetByUserName(model.NationalCode, cancellationToken);
            if (penduser != null)
            {
                //await _pendingUserRepository.Delete(penduser.Id, cancellationToken);//TODO
            }
            penduser = new PendingUser();
            penduser.Username = model.NationalCode;
            penduser.ExpireDate = DateTime.UtcNow.AddMinutes(20);
            penduser.UserData = new PendingUserDto(user, userDetail, userOrganization, organization).ToJson();
            penduser.OtpCode = new Random().Next(100000, 999999).ToString();
            await _pendingUserRepository.Create(penduser, cancellationToken);
            return new BoolResult { Data = true, Message = $"Test Environment Otp:{penduser.OtpCode}-AppHash:{model.AppHash}" };
        }

        public async Task<UserDTO> Get(int id, Language language, CancellationToken cancellationToken)
        {
            var _userData = await _UserRepository.GetByIdAsync(cancellationToken, id);
            if (_userData == null)
                throw new Exception("101");

            var _userDitaile = await _userDetailService.GetByUserIdAsync(_userData.UserId, cancellationToken);
            if (_userDitaile == null)
                throw new Exception("101");

            var _userOrgData = await _userOrganizationService.ListByUserIdAsync(id, cancellationToken);

            var filterByLang = LanguageManager.FilterByLanguage(_userData.FirstName, language);
            if (filterByLang == null)
                throw new Exception("102");

            UserDTO _data = _mapper.Map<UserDTO>(_userData);
            _data.DisplayName = LanguageManager.TryGetValueByLanguage(_userData.DisplayName, language);
            _data.FirstName = LanguageManager.TryGetValueByLanguage(_userData.FirstName, language);
            _data.LastName = LanguageManager.TryGetValueByLanguage(_userData.LastName, language);
            _data.userDetail = _mapper.Map<UserDetailDTO>(_userDitaile);
            _data.userOrganization = _userOrgData.Select(o => o.Adapt<UserOrganizationDTO>()).ToList();
            _data.userPosition = _userData.UserPositions.Select((o) =>
            {
                var t = o.Adapt<UserPositionDto>();
                t.PositionName = LanguageManager.TryGetValueByLanguage(o.Position?.JobName, language);
                return t;
            }
            ).ToList();
            return _data;
        }

        public async Task<UserChildRelationDTO> GetUserChildRelation(long id, CancellationToken cancellationToken)
        {
            var getUserInfo = await _UserRepository.GetByIdAsync(cancellationToken, id);
            if (getUserInfo == null)
                throw new Exception("101");
            var getRelations = await _userRelationService.GetChildren(id, cancellationToken);
            if (getRelations.Count <= 0)
                throw new Exception("125");

            if (getUserInfo.UserDetails == null)
                throw new Exception("126");

            var getChildInfo = await _UserRepository.GetByListUserId(getRelations.Select(s => s.UserIdSecondSide).ToList(), cancellationToken);

            UserChildRelationDTO userChildRelation = getUserInfo.Adapt<UserChildRelationDTO>();

            userChildRelation.Children = new List<UserChildRelationDTO>();
            foreach (var item in getChildInfo)
            {
                var getUserDetailes = await _userDetailService.GetByUserIdAsync(item.UserId, cancellationToken);
                if (getUserDetailes == null)
                    throw new Exception("127");

                userChildRelation.Children.Add(item.Adapt<UserChildRelationDTO>());
            }
            return userChildRelation;
        }

        public async Task<List<UserContactDTO>> ListForMessagingApi(UserContactSearchVM model, CancellationToken cancellationToken)
        {
            var data = await _UserRepository.List(1, 10000, cancellationToken, model.Name);
            if (data == null)
                return null;
            List<UserContactDTO> result = new List<UserContactDTO>();
            foreach (var item in data.Results)
            {
                result.Add(new UserContactDTO
                {
                    Description = LanguageManager.FilterByLanguage(item.UserDetails.First().Biography, _requestLanguage.Language).data,
                    FullName = LanguageManager.FilterByLanguage(item.FirstName, _requestLanguage.Language).data + LanguageManager.FilterByLanguage(item.LastName, _requestLanguage.Language).data,
                    Image = "",
                    UserID = item.UserId,
                    UserName = item.Username
                });
            }

            return result;
        }

        public async Task<UserContactDTO> GetForMessagingApi(long userId, CancellationToken cancellationToken)
        {
            var _userData = await _UserRepository.GetByIdAsync(cancellationToken, userId);
            if (_userData == null)
                return null;
            UserContactDTO result = new UserContactDTO
            {
                Description = _userData.UserDetails.Count > 0 ? LanguageManager.FilterByLanguage(_userData.UserDetails.First().Biography, _requestLanguage.Language).data : "",
                FullName = LanguageManager.FilterByLanguage(_userData.FirstName, _requestLanguage.Language).data + LanguageManager.FilterByLanguage(_userData.LastName, _requestLanguage.Language).data,
                Image = "",
                UserID = _userData.UserId,
                UserName = _userData.Username
            };
            return result;
        }
        public async Task<PagedResult<UserDTO>> List(UserListVM model, CancellationToken cancellationToken)
        {
            int PageIndex = model.Page_Index ?? _pagingSettings.DefaultPage;
            int PageSize = model.Page_Size ?? _pagingSettings.PageSize;
            var data = await _UserRepository.List(PageIndex, PageSize, cancellationToken, model.FullName);
            if (data == null)
                throw new Exception("101");

            PagedResult<UserDTO> PagedData = new PagedResult<UserDTO>
            {
                CurrentPage = data.CurrentPage,
                PageCount = data.PageCount,
                PageSize = data.PageSize,
                RowCount = data.RowCount,
                TotalCount = data.TotalCount
            };

            foreach (var item in data.Results)
            {
                var filterByLang = LanguageManager.FilterByLanguage(item.FirstName, _requestLanguage.Language);
                if (filterByLang == null)
                    throw new Exception("102");

                PagedData.Results.Add(new UserDTO
                {
                    DisplayName = item.DisplayName,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    IsSuperUser = item.IsSuperUser,
                    Username = item.Username
                });
            }
            return PagedData;
        }

        public async Task<PagedResult<UserRoleOrganOutputDTO>> ListUserRoleOrgan(UserRoleOrganInPutDTO model, CancellationToken cancellationToken)
        {
            int PageIndex = model.Page_Index ?? _pagingSettings.DefaultPage;
            int PageSize = model.Page_Size ?? _pagingSettings.PageSize;
            var data = await _UserRepository.List(PageIndex, PageSize, cancellationToken);
            if (data == null)
                throw new Exception("101");
            PagedResult<UserRoleOrganOutputDTO> PagedData = new PagedResult<UserRoleOrganOutputDTO>
            {
                CurrentPage = data.CurrentPage,
                PageCount = data.PageCount,
                PageSize = data.PageSize,
                RowCount = data.RowCount,
                TotalCount = data.TotalCount
            };
            foreach (var item in data.Results)
            {
                var _userOrgData = await _userOrganizationService.ListByUserIdAsync(item.UserId, cancellationToken);
                int _userOrgDataFirst = _userOrgData.Count > 0 ? _userOrgData.First().OrganizationId.Value : 0;
                //var _userRoles = await _userRolesRepository.ListByUserIdAsync(item.UserId, cancellationToken);
                //int _userRolesFirst = _userRoles.Count > 0 ? _userRoles.First().RoleId : 0;

                PagedData.Results.Add(new UserRoleOrganOutputDTO
                {
                    UserId = item.UserId,
                    OrgId = _userOrgDataFirst,
                    //RoleId = _userRolesFirst
                });
            }
            return PagedData;
        }

        public async Task<BoolResult> Remove(long id, CancellationToken cancellationToken)
        {
            var res = await _UserRepository.GetByIdAsync(cancellationToken, id);
            if (res == null)
                return new BoolResult() { Data = false, Message = "User Not Found" };

            res.IsDelete = true;

            await _UserRepository.UpdateAsync(res, cancellationToken);

            return new BoolResult { Data = true, Message = "100" };
        }


        public async Task<List<UserContactDTO>> getContacts(UserContactSearchVM model, CancellationToken cancellationToken)
        {
            List<UserContactDTO> result = new List<UserContactDTO>();
            var getOrganUsers = await _userOrganizationService.ListByOrganizationIdAndDisplaynameAsync(_requestInfo.OrganizationId, model.Name, cancellationToken);
            foreach (var user in getOrganUsers)
            {
                UserContactDTO obj = new UserContactDTO
                {
                    //FullName = LanguageManager.TryGetValueByLanguage(user..DisplayName, _requestLanguage.Language),
                    UserID = user.UserId,
                    Image = "",
                };
                result.Add(obj);
            }

            return result;

        }
        public async Task<BoolResult> UserRegistrationOtp(RegisterByOTPVM model, CancellationToken cancellationToken)
        {
            var pendingUser = await _pendingUserRepository.GetByUserName(model.NationalCode, cancellationToken);
            if (pendingUser == null)
            {
                return new BoolResult() { Data = false, Message = "User Not Found" };
            }
            if (pendingUser.ExpireDate < DateTime.UtcNow)
            {
                return new BoolResult() { Data = false, Message = "Expire Date" };
            }
            if (model.OtpCode.Equals(pendingUser.OtpCode) == false)
            {
                return new BoolResult() { Data = false, Message = "Otp Not Match" };
            }
            var pendingUserDto = pendingUser.UserData.ToObject<PendingUserDto>();
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var userResult = await _UserRepository.AddEntityAsync(pendingUserDto.User, cancellationToken);
                pendingUserDto.UserDetail.UserId = userResult.UserId;
                await _userDetailService.CreateAsync(pendingUserDto.UserDetail.Adapt<UserDetailInsertInputVM>(), cancellationToken);
                if (string.IsNullOrEmpty(pendingUserDto.Organization.Name) != true)
                {
                    var org = pendingUserDto.Organization.Adapt<OrganizationInsertInputVM>();
                    var orgCreateResult = await _organizationService.CreateEntityIdResponseAsync(org, cancellationToken);
                    pendingUserDto.UserOrganization.OrganizationId = orgCreateResult.Data;
                    pendingUserDto.UserOrganization.UserId = userResult.UserId;
                    await _userOrganizationService.CreateAsync(pendingUserDto.UserOrganization.Adapt<UserOrganizationInsertInputVM>(), cancellationToken);
                }
                transaction.Complete();
            }
            //await _pendingUserRepository.Delete(pendingUser.Id, cancellationToken);//TODO
            return new BoolResult { Data = true, Message = "100" };
        }

        public async Task<BoolResult> UploadUserProfile(UploadUserProfile model, CancellationToken cancellationToken)
        {
            var user = await _UserRepository.GetByUserId(model.UserId, cancellationToken);
            if (user == null)
            {
                return new BoolResult() { Data = false, Message = "User Not Found" };
            }
            var data = await RestService.SendFile(getWayServiceSettings.AppUrl, "/api/v1/FileManager/Create", model.Profile, ((int)AssetTypeEnum.PersonelManagment));
            await _documentService.CreateByCodeAsync(new DocumentInsertInputByCodeVM()
            {
                DocumentTypeCode = (int)UserDocumentType.Profile,
                Title = UserDocumentType.Profile.ToString(),
                FileId = data,
                UserId = user.UserId,
            }, cancellationToken);
            return new BoolResult() { Data = true };
        }

        public async Task<BoolResult> UploadUserSignature(UploadUserSignature model, CancellationToken cancellationToken)
        {
            var user = await _UserRepository.GetByUserId(model.UserId, cancellationToken);
            if (user == null)
            {
                return new BoolResult() { Data = false, Message = "User Not Found" };
            }
            var userDetail = await _userDetailService.GetByUserIdAsync(model.UserId, cancellationToken);
            if (userDetail == null)
            {
                return new BoolResult() { Data = false, Message = "User Not Found" };
            }
            var data = await RestService.SendFile(getWayServiceSettings.AppUrl, "/api/v1/FileManager/Create", model.Signature, ((int)AssetTypeEnum.PersonelManagment));
            await _documentService.CreateByCodeAsync(new DocumentInsertInputByCodeVM()
            {
                DocumentTypeCode = (int)UserDocumentType.Signature,
                Title = UserDocumentType.Signature.ToString(),
                FileId = data,
                UserId = user.UserId,
            }, cancellationToken);
            return new BoolResult() { Data = true };
        }

        public async Task<UserFiles> GetUserImages(int UserId, CancellationToken cancellationToken)
        {
            var user = await _UserRepository.GetByUserId(UserId, cancellationToken);
            if (user == null)
            {
                throw new Exception("101");
            }

            var files = new UserFiles() { UserId = user.UserId };
            var contentValue = new GetListAttachmentVM();
            var Profile = await _documentService.GetByUsreIdAndCodeAsync(_requestInfo.UserId, ((int)UserDocumentType.Profile), cancellationToken);
            if (Profile != null)
            {
                contentValue.Ids.Add(Profile.FileId);
            }
            var Signature = await _documentService.GetByUsreIdAndCodeAsync(_requestInfo.UserId, ((int)UserDocumentType.Signature), cancellationToken);
            if (Signature != null)
            {
                contentValue.Ids.Add(Signature.FileId);
            }
            if (contentValue.Ids.Count == 0)
            {
                return files;
            }
            var res = await RestService.Post<ApiResult<List<GetAttachmentVM>>>(getWayServiceSettings.AppUrl,
                "api/v1/Attachment/GetListByName", contentValue.ToJson(),
                _httpContextAccessor.HttpContext.Request.Headers);
            if (res.IsSuccess == false)
            {
                throw new Exception(res.Message);
            }
            if (res.Data == null || res.Data.Count == 0)
            {
                return files;
            }
            files.SignatureUrl = res.Data.Where(o => o.Id == Signature?.FileId).FirstOrDefault()?.Fullurl;
            files.ProfileUrl = res.Data.Where(o => o.Id == Profile?.FileId).FirstOrDefault()?.Fullurl;
            return files;
        }

        public async Task<PagedResult<SmallUserDto>> GetEmployeeByPermissionAndPosition(CancellationToken cancellationToken, string DisplayNameOrRoleName, int pageNumber, int pageSize, string personelCode = "", string nationalCode = "", int role = -1, string phoneNumber = "", int positionId = -1, long organizationId = -1)
        {
            var curentUser = await _UserRepository.GetByUserId(_requestInfo.UserId, cancellationToken);
            if (curentUser == null || curentUser.DefaultOrganizationId < 0)
            {
                throw new Exception("101");
            }
            if (organizationId < 1 || curentUser.IsSuperUser == false)
            {
                organizationId = curentUser.DefaultOrganizationId ?? -1;
            }
            var organization = await _organizationService.GetAsync(organizationId, cancellationToken);
            if (organization == null)
            {
                throw new Exception("109");
            }
            var userOrganization = await _userOrganizationService.GetByUserAndOrganizationId(curentUser.UserId, organizationId, cancellationToken);
            if (userOrganization == null && curentUser.IsSuperUser == false)
            {
                throw new Exception("120");
            }
            var a = new { data = "" };
            var userOrganizationDepartmentEmployees = new List<UserPosition>();
            if (userOrganization != null)
            {
                //userOrganizationDepartmentEmployees = await userOrganizationDepartmentEmployeeRepository.GetByUserOrganizationIdAsync(userOrganization.Id, cancellationToken);
            }
            var hasAllAccess = userOrganizationDepartmentEmployees.Where(o => o.PositionId == -1);
            if (((organization.CreatedByUserId == curentUser.UserId) || curentUser.IsSuperUser || hasAllAccess.Count() > 0) && positionId < 0 && positionId != ((int)PersonelGroupType.ManagerUnit))
            {
                return null;
                //return SearchSmallUsersByOrganizationIdAndDisplayNameAndPersonelCode(organizationId,
                //    DisplayNameOrRoleName, "", pageNumber, pageSize,
                //    new int[] { (int)UserOrganizationState.Employee, (int)UserOrganizationState.UserEmployee }, personelCode: personelCode, nationalCode: nationalCode, role: role, phoneNumber: phoneNumber);
            }
            else
            {
                List<SmallUserDto> smallUsers = new List<SmallUserDto>();

                if (positionId > 0)
                {
                    var model = new Subsidy_User_Input_Model()
                    {
                        positionId = positionId,
                        type = (int)PositionType.Normal,
                        pageSize = int.MaxValue
                    };
                    var userList = await _UserRepository.SearchAllLowerUserPositionsByPositionId(model);
                    var nodelist = userList.data.result.Adapt<User>();
                    // smallUsers.AddRange(CastSmallUser.CastUser(nodelist));
                }
                else
                {
                    if (positionId == ((int)PersonelGroupType.ManagerUnit))
                    {
                        var users = await _UserRepository.GetByOrganizationId(organizationId, cancellationToken);
                        // var userDetail = CastSmallUser.CastUser(users);
                        //smallUsers.AddRange(userDetail);
                    }
                    else
                    {
                        foreach (var userorgDep in userOrganizationDepartmentEmployees.Where(x => x.PositionId > 0))
                        {
                            var model = new Subsidy_User_Input_Model()
                            {
                                positionId = userorgDep.PositionId,
                                type = (int)PositionType.Normal,
                                pageSize = int.MaxValue
                            };
                            var userList = await _UserRepository.
                                SearchAllLowerUserPositionsByPositionId(model);
                            var nodelist = userList.data.result.Adapt<User>();
                            // smallUsers.AddRange(CastSmallUser.CastUser(nodelist));
                        }
                        if (userOrganizationDepartmentEmployees.Any(x => x.PositionId == ((int)Enums.PersonelGroupType.ManagerUnit)))
                        {
                            var users = await _UserRepository.GetByOrganizationId(organizationId, cancellationToken);
                            // var userDetail = CastSmallUser.CastUser(users);
                            //smallUsers.AddRange(userDetail);
                        }
                    }
                }
                var totalCount = smallUsers.Count();
                if (smallUsers.Count == 0 && positionId != ((int)PersonelGroupType.ManagerUnit))
                {
                    //smallUsers = CastSmallUser.CastUser(new List<KcUserDetail>
                    //{await _UserRepository.GetByUserId(curentUser.UserId,cancellationToken) }).ToList();
                    totalCount = 1;
                }
                if (string.IsNullOrWhiteSpace(DisplayNameOrRoleName) == false)
                {
                    smallUsers = smallUsers.Where(o => o.DisplayName.Contains(DisplayNameOrRoleName)
                    || o.CurentOrgRoleNames != null && o.CurentOrgRoleNames.Contains(DisplayNameOrRoleName)).ToList();
                }
                if (!string.IsNullOrEmpty(personelCode))
                {
                    smallUsers = smallUsers.Where(s => s.PersonnelCode.Contains(personelCode)).ToList();
                }
                if (!string.IsNullOrEmpty(nationalCode))
                {
                    smallUsers = smallUsers.Where(s => s.NationalCode.Contains(nationalCode)).ToList();
                }
                //TODO : search users by phoneNumber
                if (!string.IsNullOrEmpty(phoneNumber))
                {
                    //smallUsers = smallUsers.Where(s => s.Mobile.Contains(nationalCode)).ToList();
                }
                //Serchi ke too query bood inja dobare ba link piade sazish kon
                PagedResult<SmallUserDto> result = new PagedResult<SmallUserDto>();
                result.Results = smallUsers;
                result.TotalCount = totalCount;
                result.PageSize = pageSize;
                result.CurrentPage = pageNumber;
                return result;
            }
        }

        public async Task<PagedResult<GetPersonnelInfoForSalaryDTO>> GetPersonnelInfo(GetPersonnelInfoForSalaryInputDTO model)
        {
            int PageIndex = model.page_Index ?? _pagingSettings.DefaultPage;
            int PageSize = model.page_Size ?? _pagingSettings.PageSize;

            var jsonFilter = JsonConvert.SerializeObject(model.filters);
            Subsidy_UserInfo_Input_Model myModel = new Subsidy_UserInfo_Input_Model()
            {
                filters = jsonFilter,
                pageIndex = PageIndex,
                pageSize = PageSize
            };
            var data = await _UserRepository.GetPersonnelInfo(myModel);
            if (data == null)
                throw new Exception("101");


            PagedResult<GetPersonnelInfoForSalaryDTO> PagedData = new PagedResult<GetPersonnelInfoForSalaryDTO>
            {
                CurrentPage = PageIndex,
                PageCount = (int)Math.Ceiling((double)data.data.result.Count() / PageSize),
                PageSize = PageSize,
                RowCount = PageSize,
                TotalCount = data.data.result.Count,
            };


            foreach (var item in data.data.result)
            {
                var filterByLang = LanguageManager.FilterByLanguage(item.UserName, _requestLanguage.Language);
                if (filterByLang == null)
                    throw new Exception("102");

                PagedData.Results.Add(new GetPersonnelInfoForSalaryDTO
                {
                    AttachmentId = null,
                    EmployeeId = item.UserId,
                    EmployementDate = item.CreatedOnDate,
                    FullName = item.FirstName + " " + item.LastName,
                    JobId = (int)item.JobId,
                    JobTitle = item.JobTitle,
                    OrganizationId = (int)item.OrganizationId,
                    OrganizationTitle = item.OrganizationTitle,
                    PaySlipId = null,
                    PositionId = (int)item.PositionId,
                    PositionTitle = item.PositionTitle,
                    TotalAmount = null
                });
            }
            return PagedData;
        }
    }
}

