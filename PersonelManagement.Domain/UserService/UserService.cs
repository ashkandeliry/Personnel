using GetWay.Share.Model.FileManager;
using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.ApiTools;
using HRBoxLibrary.Helper.Elastics;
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
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using System.Transactions;
using static Personel.Core.Model.Enums;
using AttachmentVM = GetWay.Share.Model.GeneralModels.CommonModels.AttachmentVM;


namespace PersonelManagement.Domain
{
    public class UserService : BaseService, IUserService
    {
        private readonly IUserRepository _UserRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IPendingUserSevice _pendingUserRepository;
        private readonly IUserRelationService _userRelationService;
        private readonly IOrganizationService _organizationService;
        private readonly GetWayServiceSettings getWayServiceSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IDocumentTypeService _documentTypeService;
        private readonly IUserPositionRepository _UserPositionRepository;
        private readonly IGenericElasticService<User> _elasticSearch;
        private readonly IUserCourseService _userCourseService;
        private readonly IUserEducationService _userEducationService;
        private readonly IUserSkillService _userSkillService;
        private readonly IUsersLocationService _usersLocationService;
        private readonly IUserAchivementsService _userAchivementsService;
        private readonly IUserHealthParametersService _userHealthParametersService;
        private readonly IUsersSocialMediaService _usersSocialMediaService;
        private readonly IDocumentService _documentService;
        private readonly IUserOrganizationService _userOrganizationService;
        private readonly IUserDetailService _userDetailService;

        public UserService(IUserRepository UserRepository, IGenericElasticService<User> elasticSearch, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IOptionsSnapshot<GetWayServiceSettings> sersetting,
            IUserDetailService userDetailService, IRequestLanguage requestLanguage, IPendingUserSevice pendingUser,
         IHttpContextAccessor httpContextAccessor, IUserOrganizationService userOrganizationService,
         IOrganizationService organizationService, IUserRelationService userRelationService, IDocumentService documentService,
         IUserPositionRepository userPositionRepository, IDocumentTypeService documentTypeService, IUserCourseService userCourseService,
         IUserEducationService userEducationService, IUserSkillService userSkillService, IUsersSocialMediaService usersSocialMediaService,
         IUsersLocationService usersLocationService, IUserAchivementsService userAchivementsService, IUserHealthParametersService userHealthParametersService) //: base(UserRepository, mapper)
        {
            _UserRepository = UserRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _userDetailService = userDetailService;
            _requestLanguage = requestLanguage;
            _pendingUserRepository = pendingUser;
            getWayServiceSettings = sersetting.Value;
            _httpContextAccessor = httpContextAccessor;
            _userOrganizationService = userOrganizationService;
            _organizationService = organizationService;
            _documentService = documentService;
            _userRelationService = userRelationService;
            _UserPositionRepository = userPositionRepository;
            _documentTypeService = documentTypeService;
            _userCourseService = userCourseService;
            _userEducationService = userEducationService;
            _userSkillService = userSkillService;
            _usersSocialMediaService = usersSocialMediaService;
            _usersLocationService = usersLocationService;
            _userAchivementsService = userAchivementsService;
            _userHealthParametersService = userHealthParametersService;
            _elasticSearch = elasticSearch;
        }

        public async Task<BoolResult> CreateAsync(UserInputVM dto, CancellationToken cancellationToken)
        {

            var getByUsername = await _UserRepository.GetByUserName(dto.Username, cancellationToken);
            if (getByUsername != null)
                return new BoolResult() { Data = false, Message = "177" };//کد ملی تکراری است

            UserDetailInputVM objUserDetail = dto.Detail.Adapt<UserDetailInputVM>();
            objUserDetail.Biography = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Detail.Biography);

            var objUser = DataMapping(dto, null, DataMappingMode.Create);

            User result = null;
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                result = await _UserRepository.AddEntityAsync(objUser, cancellationToken);
                objUserDetail.UserId = result.UserId;

                await _userDetailService.CreateAsync(objUserDetail, cancellationToken);
                transaction.Complete();
            }
            await new UserElasticsHelper(_elasticSearch, _UserRepository).ElasticIndexer(result, _requestLanguage, cancellationToken);

            var esFilterVm = new ElasticUserFilterVM
            {
                userId = result.UserId
            };
            var esRes = await new UserElasticsHelper(_elasticSearch, _UserRepository).ElasticFilter(esFilterVm, 1, 10);


            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<BoolResult> UpdateAsync(long id, UserInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UserRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.UserDetails);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData = DataMapping(dto, getData, DataMappingMode.Update);

            UserDetailInputVM? userDetailUpdateInputVM = null;
            if (dto.Detail != null)
            {
                userDetailUpdateInputVM = new UserDetailInputVM();
                userDetailUpdateInputVM = dto.Detail.Adapt<UserDetailInputVM>();
                userDetailUpdateInputVM.Biography = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Detail.Biography);
            }

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserRepository.UpdateAsync(getData, cancellationToken);
                if (userDetailUpdateInputVM != null && getData.UserDetails != null)
                {
                    if (getData.UserDetails.Count > 0)
                        await _userDetailService.UpdateAsync(getData.UserDetails.First().Id, userDetailUpdateInputVM, cancellationToken);
                }
                transaction.Complete();
            }
            await new UserElasticsHelper(_elasticSearch, _UserRepository).ElasticIndexer(getData, _requestLanguage, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id },
                x => x.UserDetails,
                x => x.UserCourses,
                x => x.UserEducations,
                x => x.UserSkills,
                x => x.UsersLocations,
                x => x.UserAchivements,
                x => x.UserHealthParameters,
                x => x.UsersSocialMedia,
                x => x.UserPositions,
                x => x.Documents
            );

            if (getData == null || getData.DeletedOnDate != null)
                throw new Exception("167"); // user not found

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                if (getData.UserDetails != null && getData.UserDetails.Any())
                {
                    await _userDetailService.DeleteAsync(getData.UserDetails.First().Id, cancellationToken);
                }

                if (getData.UserOrganizations != null && getData.UserOrganizations.Any())
                {
                    foreach (var org in getData.UserOrganizations)
                    {
                        await _userOrganizationService.DeleteAsync(org.Id, cancellationToken);
                    }
                }

                if (getData.UserCourses != null && getData.UserCourses.Any())
                {
                    foreach (var course in getData.UserCourses)
                    {
                        await _userCourseService.DeleteAsync(course.Id, cancellationToken);
                    }
                }

                if (getData.UserEducations != null && getData.UserEducations.Any())
                {
                    foreach (var education in getData.UserEducations)
                    {
                        await _userEducationService.DeleteAsync(education.Id, cancellationToken);
                    }
                }

                if (getData.UserSkills != null && getData.UserSkills.Any())
                {
                    foreach (var skill in getData.UserSkills)
                    {
                        await _userSkillService.DeleteAsync(skill.Id, cancellationToken);
                    }
                }

                if (getData.UsersLocations != null && getData.UsersLocations.Any())
                {
                    foreach (var location in getData.UsersLocations)
                    {
                        await _usersLocationService.DeleteAsync(location.Id, cancellationToken);
                    }
                }

                if (getData.UserAchivements != null && getData.UserAchivements.Any())
                {
                    foreach (var achivement in getData.UserAchivements)
                    {
                        await _userAchivementsService.DeleteAsync(achivement.Id, cancellationToken);
                    }
                }

                if (getData.UserHealthParameters != null && getData.UserHealthParameters.Any())
                {
                    foreach (var health in getData.UserHealthParameters)
                    {
                        await _userHealthParametersService.DeleteAsync(health.Id, cancellationToken);
                    }
                }

                if (getData.UsersSocialMedia != null && getData.UsersSocialMedia.Any())
                {
                    foreach (var social in getData.UsersSocialMedia)
                    {
                        await _usersSocialMediaService.DeleteAsync(social.Id, cancellationToken);
                    }
                }

                if (getData.Documents != null && getData.Documents.Any())
                {
                    foreach (var document in getData.Documents)
                    {
                        await _documentService.DeleteAsync(document.Id, cancellationToken);
                    }
                }
                getData.IsDelete = true;
                getData.DeletedOnDate = DateTime.UtcNow;
                getData.DeletedByUserId = _requestInfo.UserId;

                await _UserRepository.UpdateAsync(getData, cancellationToken);

                transaction.Complete();
            }



            await _elasticSearch.DeleteAsync(getData.UserId.ToString());
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<UserOuputDTO> GetByPersonelCodeAsync(int code, int organizationId, CancellationToken cancellationToken)
        {
            var userId = await _userOrganizationService.GetByPersonnelCodeAsync(code, organizationId, cancellationToken);
            if (userId == null)
                return null;
            return await GetAsync(userId.Value, cancellationToken);
        }

        public async Task<UserMinimizedInfoOuputDTO> GetMinimizedInfoAsync(long id, CancellationToken cancellationToken)
        {
            UserMinimizedInfoOuputDTO? result = null;

            var getData = await _UserRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.UserDetails);
            if (getData != null && getData.DeletedOnDate == null)
            {
                result = new UserMinimizedInfoOuputDTO();
                result = getData.Adapt<UserMinimizedInfoOuputDTO>();

                Guid? fileId = getData.UserDetails.First().FileId;
                if (fileId != null)
                {
                    var Attachment = await _documentService.GetFileAsync(fileId.Value, cancellationToken);
                    result.Profiles = new List<AttachmentVM>();
                    result.Profiles.Add(new AttachmentVM { url = Attachment.url });
                }
            }

            return result;
        }
        public async Task<UserOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.UserDetails);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var res = getData.Adapt<UserOuputDTO>();

                Guid? fileId = getData.UserDetails.First().FileId;
                AttachmentVM userProfile = new AttachmentVM();
                if (fileId != null)
                {
                    var Attachment = await _documentService.GetFileAsync(fileId.Value, cancellationToken);
                    userProfile.url = Attachment.url;
                }


                var inputModel = new UserPosition_List_Input_Model
                {
                    userId = getData.UserId,
                    pageSize = 10,
                    pageIndex = 1
                };

                var positions = await _UserPositionRepository.GetByParam(new UserPosition_List_Input_Model
                {
                    userId = res.UserId,
                    pageIndex = 1,
                    pageSize = 100
                });
                res.UserPosition = new List<UserPositionDto>();
                if (positions.isSuccessful)
                {
                    foreach (var pos in positions.data.result)
                    {
                        res.UserPosition.Add(new UserPositionDto
                        {
                            Id = pos.Id,
                            PositionId = pos.PositionId,
                            PositionName = LanguageManager.FilterByLanguage(pos.Name, _requestLanguage.Language)?.data,
                            UserId = pos.UserId
                        });
                    }
                }

                res.FirstName = LanguageManager.FilterByLanguage(getData.FirstName, _requestLanguage.Language).data;
                res.LastName = LanguageManager.FilterByLanguage(getData.LastName, _requestLanguage.Language).data;
                res.Profiles = new List<AttachmentVM>();
                res.Profiles.Add(userProfile);
                if (getData.UserDetails.Count > 0)
                {
                    res.Detail = getData.UserDetails.First().Adapt<UserOuputDTO_On_UserDetailOuputDTO>();
                    //res.Detail = _mapper.Map<UserOuputDTO_On_UserDetailOuputDTO>(getData.UserDetails.First());
                    res.Detail.Biography = LanguageManager.FilterByLanguage(getData.UserDetails.First().Biography, _requestLanguage.Language).data;
                }
                return res;

            }
            else
                throw new Exception("167");//user not found
        }
        public async Task<List<SmallUserDto>> GetAllEmployee(string states, string name, CancellationToken cancellationToken)
        {
            List<SmallUserDto> userList = new List<SmallUserDto>();
            var user = await _UserRepository.GetByIdAsync(cancellationToken, _requestInfo.UserId);
            var stateEnums = new int[] { (int)UserOrganizationState.Employee, (int)UserOrganizationState.UserEmployee };
            if (states != "-1" && !string.IsNullOrEmpty(states) && states != null && states != "")
            {
                stateEnums = StringGenerator.GetIntListFromText(states).ToArray();
            }
            var users = await _UserRepository.SearchUsers(new Filter_User_Model { orgId = user.DefaultOrganizationId, pageIndex = 1, pageSize = 1000 });

            foreach (var item in users.data.result)
            {
                var userItem = _mapper.Map<SmallUserDto>(item);
                userItem.FirstName = LanguageManager.FilterByLanguage(item.FirstName, _requestLanguage.Language).data;
                userItem.LastName = LanguageManager.FilterByLanguage(item.FirstName, _requestLanguage.Language).data;
                userList.Add(userItem);
            }
            return userList;
        }



        public async Task<UserOuputDTO?> GetByToken(CancellationToken cancellationToken)
        {
            return await GetAsync(_requestInfo.UserId, cancellationToken);
        }

        public async Task<BoolResult> UserRegistration(CreateRegistration model, CancellationToken cancellationToken)
        {
            if (ExtValidators.IsNationalCode(model.NationalCode) == false)
            {
                return new BoolResult() { Data = false, Message = "176" };//NationalCode Not Valid
            }
            var getCmpByNatioalCode = await _UserRepository.GetByNationalCodeAsync(model.NationalCode, cancellationToken);
            if (getCmpByNatioalCode != null)
                return new BoolResult() { Data = false, Message = "177" };//NationalCode Is Reapeat
            getCmpByNatioalCode = await _UserRepository.GetByMobileAsync(model.Mobile, cancellationToken);
            if (getCmpByNatioalCode != null)
                return new BoolResult() { Data = false, Message = "178" };//Mobile Is Reapeat
            var user = _mapper.Map<User>(model);
            user.CreatedOnDate = DateTime.UtcNow;
            user.LastModifiedOnDate = DateTime.UtcNow;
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

            var userModel = _mapper.Map<User_Get_Model>(user);
            var userDetailModel = _mapper.Map<UserDetail_Get_Model>(userDetail);
            var userOrganizationModel = _mapper.Map<UserOrganization_Get_Model>(userOrganization);
            var organizationModel = _mapper.Map<Organization_Get_Model>(organization);
            penduser.UserData = new PendingUserDto(userModel, userDetailModel, userOrganizationModel, organizationModel).ToJson();
            penduser.OtpCode = new Random().Next(100000, 999999).ToString();
            await _pendingUserRepository.Create(penduser, cancellationToken);
            //to do deliry
            return new BoolResult { Data = true, Message = $"Test Environment Otp:{penduser.OtpCode}-AppHash:{model.AppHash}" };
        }

        public async Task<UserChildRelationDTO> GetUserChildRelation(long id, CancellationToken cancellationToken)
        {
            var getUserInfo = await _UserRepository.GetByIdAsync(cancellationToken, id);
            if (getUserInfo == null)
                throw new Exception("167");//user not found
            var getRelations = await _userRelationService.GetChildren(id, cancellationToken);
            if (getRelations.Count <= 0)
                throw new Exception("181");//برای این کاربر، هیچ فرزندی ثبت نشده است

            if (getUserInfo.UserDetails == null)
                throw new Exception("182");//اطلاعات تکمیلی کاربر موجود نمی‌باشد

            var getChildInfo = await _UserRepository.GetByListUserId(getRelations.Select(s => s.UserIdSecondSide).ToList(), cancellationToken);

            UserChildRelationDTO userChildRelation = getUserInfo.Adapt<UserChildRelationDTO>();

            userChildRelation.Children = new List<UserChildRelationDTO>();
            foreach (var item in getChildInfo)
            {
                var getUserDetailes = await _userDetailService.GetByUserIdAsync(item.UserId, cancellationToken);
                if (getUserDetailes == null)
                    throw new Exception("182");//اطلاعات تکمیلی کاربر موجود نمی‌باشد

                userChildRelation.Children.Add(item.Adapt<UserChildRelationDTO>());
            }
            return userChildRelation;
        }

        public async Task<UserContactDTO> GetForMessagingApi(long userId, CancellationToken cancellationToken)
        {
            UserContactDTO result = new UserContactDTO();
            var getData = await GetByParams(new UserListFilterVM { userId = userId, pageIndex = 1, pageSize = 1 });
            if (getData.Results.Count > 0)
            {
                var firstResult = getData?.Results?.FirstOrDefault();

                if (firstResult?.detail != null)
                {
                    result.Description = firstResult.detail.Biography ?? "";
                    result.Image = firstResult.detail.Profiles?.url ?? "";
                }
                result.FullName = getData.Results.FirstOrDefault().FirstName + " " + getData.Results.FirstOrDefault().LastName;
                result.UserID = getData.Results.First().UserId;
                result.UserName = getData.Results.First().Username;
            }
            return result;
        }

        public async Task<BoolResult> Remove(long id, CancellationToken cancellationToken)
        {
            var res = await _UserRepository.GetByIdAsync(cancellationToken, id);
            if (res == null)
                return new BoolResult() { Data = false, Message = "167" }; //User Not Found

            res.IsDelete = true;

            await _UserRepository.UpdateAsync(res, cancellationToken);

            return new BoolResult { Data = true, Message = "200" };
        }


        public async Task<List<UserContactDTO>> GetContacts(UserContactSearchVM model, CancellationToken cancellationToken)
        {
            List<UserContactDTO> result = new List<UserContactDTO>();
            var getData = await GetByParams(new UserListFilterVM { FirstName = model.Name, LastName = model.Name, pageIndex = 1, pageSize = 1000 });
            foreach (var item in getData.Results)
            {
                result.Add(new UserContactDTO
                {
                    Description = item.detail.Biography,
                    FullName = $"{item.FirstName} {item.LastName}",
                    Image = item.detail.Profiles.url,
                    UserID = item.UserId,
                    UserName = item.Username
                });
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
                var userModel = _mapper.Map<User>(pendingUserDto.User);
                var userResult = await _UserRepository.AddEntityAsync(userModel, cancellationToken);
                pendingUserDto.UserDetail.UserId = userResult.UserId;
                await _userDetailService.CreateAsync(pendingUserDto.UserDetail.Adapt<UserDetailInputVM>(), cancellationToken);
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
            return new BoolResult { Data = true, Message = "200" };
        }

        public async Task<GetAttachmentResultVM> UploadUserProfile(UploadUserProfile model, CancellationToken cancellationToken)
        {
            var user = await _UserRepository.GetByUserId(_requestInfo.UserId, cancellationToken);
            if (user == null)
            {
                return new GetAttachmentResultVM() { FileUrl = "167" };//User Not Found
            }
            var data = await RestService.SendFile(getWayServiceSettings.AppUrl, "api/v1/Attachment", model.Profile, ((int)AssetTypeEnum.PersonelManagment));
            await _documentService.CreateByCodeAsync(new DocumentInsertInputByCodeVM()
            {
                DocumentTypeCode = (int)UserDocumentType.Profile,
                Title = UserDocumentType.Profile.ToString(),
                FileId = data.DataResult.Id,
                UserId = user.UserId,
            }, cancellationToken);
            AttachmentVM Attachment = new AttachmentVM();
            if (data.Id != null)
                Attachment = await _documentService.GetFileAsync(data.DataResult.Id, cancellationToken);
            return new GetAttachmentResultVM() { FileUrl = Attachment.url.ToString() };
        }

        public async Task<GetAttachmentResultVM> UploadUserSignature(UploadUserSignature model, CancellationToken cancellationToken)
        {
            var user = await _UserRepository.GetByUserId(_requestInfo.UserId, cancellationToken);
            if (user == null)
            {
                return new GetAttachmentResultVM() { FileUrl = "167" };//User Not Found
            }
            var userDetail = await _userDetailService.GetByUserIdAsync(model.UserId, cancellationToken);
            if (userDetail == null)
            {
                return new GetAttachmentResultVM() { FileUrl = "167" };//User Not Found
            }
            var data = await RestService.SendFile(getWayServiceSettings.AppUrl, "api/v1/Attachment", model.Signature, ((int)AssetTypeEnum.PersonelManagment));
            await _documentService.CreateByCodeAsync(new DocumentInsertInputByCodeVM()
            {
                DocumentTypeCode = (int)UserDocumentType.Signature,
                Title = UserDocumentType.Signature.ToString(),
                FileId = data.Id,
                UserId = user.UserId,
            }, cancellationToken);
            return new GetAttachmentResultVM() { FileUrl = data.DataResult.FullPath };
        }

        public async Task<UserFiles> GetUserImages(int UserId, CancellationToken cancellationToken)
        {
            var user = await _UserRepository.GetByUserId(UserId, cancellationToken);
            if (user == null)
            {
                throw new Exception("167");//User Not Found
            }

            var files = new UserFiles() { UserId = user.UserId };
            var contentValue = new GetListAttachmentVM();
            var Profile = await _documentService.GetByUsreIdAndCodeAsync(UserId, ((int)UserDocumentType.Profile), cancellationToken);
            if (Profile != null)
            {
                contentValue.Ids.Add(Profile.FileId);
            }
            var Signature = await _documentService.GetByUsreIdAndCodeAsync(UserId, ((int)UserDocumentType.Signature), cancellationToken);
            if (Signature != null)
            {
                contentValue.Ids.Add(Signature.FileId);
            }
            if (contentValue.Ids.Count == 0)
            {
                return files;
            }
            var res = await RestService.Post<ApiResult<List<GetAttachmentVM>>>(getWayServiceSettings.AppUrl,
                "api/v1/Attachment/ListByName", contentValue.ToJson(),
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
            files.FileUrl = res.Data.Where(o => o.Id == Profile?.FileId).FirstOrDefault()?.Fullurl;
            return files;
        }

        public async Task<PagedResult<SmallUserDto>> GetEmployeeByPermissionAndPosition(CancellationToken cancellationToken, string DisplayNameOrRoleName, int pageNumber, int pageSize, string personelCode = "", string nationalCode = "", int role = -1, string phoneNumber = "", int positionId = -1, int organizationId = -1)
        {
            var curentUser = await _UserRepository.GetByUserId(_requestInfo.UserId, cancellationToken);
            if (curentUser == null || curentUser.DefaultOrganizationId < 0)
            {
                throw new Exception("167");//User Not Found
            }
            if (organizationId < 1 || curentUser.IsSuperUser == false)
            {
                organizationId = curentUser.DefaultOrganizationId ?? -1;
            }
            var organization = await _organizationService.GetAsync(organizationId, cancellationToken);
            if (organization == null)
            {
                throw new Exception("146");//سازمان یافت نشد
            }
            var userOrganization = await _userOrganizationService.GetByUserAndOrganizationId(curentUser.UserId, organizationId, cancellationToken);
            if (userOrganization == null && curentUser.IsSuperUser == false)
            {
                throw new Exception("117");//کاربر در سازمان مورد نظر عضویت ندارد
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
                    var model = new User_Input_Model()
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
                            var model = new User_Input_Model()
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
                    smallUsers = smallUsers.Where(o => o.CurentOrgRoleNames != null && o.CurentOrgRoleNames.Contains(DisplayNameOrRoleName)).ToList();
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
            UsersInfo_Input_Model myModel = new UsersInfo_Input_Model()
            {
                filters = jsonFilter,
                pageIndex = PageIndex,
                pageSize = PageSize
            };
            var data = await _UserRepository.GetPersonnelInfo(myModel);
            if (data == null)
                throw new Exception("167");//user not found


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
                    throw new Exception("102");//کاربر در زبان مورد نظر وجود ندارد
                string fullName = LanguageManager.FilterByLanguage(item.FirstName + " " + item.LastName, _requestLanguage.Language)?.data;
                string organizationTitle = LanguageManager.FilterByLanguage(item.OrganizationTitle, _requestLanguage.Language)?.data;
                string positionTitle = LanguageManager.FilterByLanguage(item.PositionTitle, _requestLanguage.Language)?.data;

                PagedData.Results.Add(new GetPersonnelInfoForSalaryDTO
                {
                    UserId = item.UserId,
                    AttachmentId = null,
                    EmployeeId = item.UserId,
                    EmployementDate = item.CreatedOnDate,
                    FullName = fullName,
                    JobId = (int)item.JobId,
                    JobTitle = item.JobTitle,
                    OrganizationId = (int)item.OrganizationId,
                    OrganizationTitle = organizationTitle,
                    PaySlipId = null,
                    PositionId = (int)item.PositionId,
                    PositionTitle = positionTitle,
                    TotalAmount = null
                });
            }
            return PagedData;
        }

        public async Task<ApiResult<Search_User_List_Model>> GetUsersByPositionInfoAsync(Filter_UserByPosition_Model model)
        {
            try
            {
                if (model.type == null)
                    model.type = -1;

                if (model.level == null)
                    model.level = -1;

                var result = await _UserRepository.GetUsersByPositionIdAsync(model);
                if (result.data.result.Count <= 0)
                    return ServiceResponseHandler<Search_User_List_Model>(null, ApiResultStatusCode.NotFound, "404");
                foreach (var item in result.data.result)
                {
                    string firstName = LanguageManager.FilterByLanguage(item.FirstName, _requestLanguage.Language)?.data;
                    string lastName = LanguageManager.FilterByLanguage(item.LastName, _requestLanguage.Language)?.data;
                    item.FirstName = firstName;
                    item.LastName = lastName;
                }
                return ServiceResponseHandler(result.data, ApiResultStatusCode.Success, "200");
            }
            catch (Exception ex)
            {
                return ServiceResponseHandler<Search_User_List_Model>(null, ApiResultStatusCode.BadRequest, ex.Message);
            }
        }

        public async Task<ApiResult<Search_User_List_Model>> GetUsersByPositionIdAsync(int id, PagingDto pagination)
        {
            try
            {
                Filter_UserByPosition_Model model = new Filter_UserByPosition_Model
                {
                    positionId = id,
                    PageIndex = pagination.PageIndex,
                    PageSize = pagination.PageSize
                };
                var result = await _UserRepository.GetUsersByPositionIdAsync(model);
                if (result.data.result.Count <= 0)
                    return ServiceResponseHandler<Search_User_List_Model>(null, ApiResultStatusCode.NotFound, "404");
                foreach (var item in result.data.result)
                {
                    string firstName = LanguageManager.FilterByLanguage(item.FirstName, _requestLanguage.Language)?.data;
                    string lastName = LanguageManager.FilterByLanguage(item.LastName, _requestLanguage.Language)?.data;
                    item.FirstName = firstName;
                    item.LastName = lastName;
                }
                return ServiceResponseHandler(result.data, ApiResultStatusCode.Success, "200");
            }
            catch (Exception ex)
            {
                return ServiceResponseHandler<Search_User_List_Model>(null, ApiResultStatusCode.BadRequest, ex.Message);
            }
        }


        public async Task<PagedResult<UserDTO>> GetByParams(UserListFilterVM model)
        {
            int PageIndex = model?.pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = model?.pageSize ?? _pagingSettings.PageSize;
            model.pageSize = PageSize;
            model.pageIndex = PageIndex;

            var esFilterVm = model.Adapt<ElasticUserFilterVM>();
            var esRes = await new UserElasticsHelper(_elasticSearch, _UserRepository).ElasticFilter(esFilterVm, PageIndex, PageSize);
            var elasticData = esRes?.Data?.Select(u => u.Adapt<UserOuputDTO>()).ToList();
            var sourceList = elasticData?.Any() == true
    ? elasticData
    : (await _UserRepository.GetByParam(model))?.data?.result
        ?? new List<UserOuputDTO>();

            //if (sourceList == null || !sourceList.Any())
            //    return null;

            var outputList = new List<UserDTO>();

            foreach (var item in sourceList)
            {
                //-----------UserDetail
                var detail = await _userDetailService.GetByUserIdAsync(item.UserId, CancellationToken.None);

                //-----------UserDetail Attachment
                AttachmentVM userProfile = new AttachmentVM();
                if (detail?.FileId != null)
                {
                    var attachment = await _documentService.GetFileAsync(detail.FileId.Value, CancellationToken.None);
                    if (attachment != null)
                        userProfile.url = attachment.url;
                }
                //-----------User Position


                string firstName = LanguageManager.FilterByLanguage(item.FirstName, _requestLanguage.Language)?.data;
                string lastName = LanguageManager.FilterByLanguage(item.LastName, _requestLanguage.Language)?.data;


                var positions = await _UserPositionRepository.GetByParam(new UserPosition_List_Input_Model
                {
                    userId = item.UserId,
                    pageIndex = 1,
                    pageSize = 100
                });


                var userDto = item.Adapt<UserDTO>();
                userDto.FirstName = firstName;
                userDto.LastName = lastName;
                //userDto.userPosition = positions.Adapt<List<UserPositionDto>>();

                userDto.userPosition = new List<UserPositionDto>();
                if (positions.isSuccessful)
                {
                    foreach (var pos in positions.data.result)
                    {
                        userDto.userPosition.Add(new UserPositionDto
                        {
                            Id = pos.Id,
                            PositionId = pos.PositionId,
                            PositionName = LanguageManager.FilterByLanguage(pos.Name, _requestLanguage.Language)?.data,
                            UserId = pos.UserId
                        });
                    }
                }
                userDto.detail = new UserOuputDTO_On_UserDetailOuputDTO();
                if (detail != null)
                {

                    userDto.detail = detail.Adapt<UserOuputDTO_On_UserDetailOuputDTO>();
                    if (userProfile.url != null)
                        userDto.detail.Profiles = new AttachmentVM { url = userProfile.url };
                    userDto.detail.Biography = LanguageManager.FilterByLanguage(detail?.Biography, _requestLanguage.Language)?.data ?? "";
                }
                outputList.Add(userDto);
            }

            return new PagedResult<UserDTO>
            {
                CurrentPage = PageIndex,
                PageSize = PageSize,
                RowCount = sourceList.Count,
                TotalCount = sourceList.Count,
                Results = outputList
            };
        }

        private User DataMapping(UserInputVM model, User? getData, DataMappingMode dataMappingMode)
        {
            getData ??= new User();


            model.Adapt(getData);
            if (dataMappingMode == DataMappingMode.Create)
            {
                getData.CreatedByUserId = _requestInfo.UserId;
                getData.CreatedOnDate = DateTime.Now;
                getData.LastModifiedByUserId = null;
                getData.LastModifiedOnDate = null;

                getData.FirstName = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.FirstName);
                getData.LastName = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.LastName);
                getData.Password = new Encryptor().Encrypt(model.Password, Hash_.EncryptionHashKey());
            }
            else
            {
                getData.LastModifiedByUserId = _requestInfo.UserId;
                getData.LastModifiedOnDate = DateTime.Now;

                if (!string.IsNullOrWhiteSpace(model.FirstName))
                    getData.FirstName = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.FirstName, getData.FirstName);

                if (!string.IsNullOrWhiteSpace(model.LastName))
                    getData.LastName = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.LastName, getData.LastName);

                if (!string.IsNullOrWhiteSpace(model.Password))
                    getData.Password = new Encryptor().Encrypt(model.Password, Hash_.EncryptionHashKey());
            }
            return getData;
        }

        public async Task<BoolResult> Reindex(CancellationToken cancellationToken)
            => await new UserElasticsHelper(_elasticSearch, _UserRepository).Reindex(_requestLanguage, cancellationToken);

        public async Task<BoolResult> IndexRemove()
            => await new UserElasticsHelper(_elasticSearch, _UserRepository).IndexRemove();

        public Task<BoolResult> DeleteAllIndicesAsync()
        {
            throw new NotImplementedException();
        }
    }
}

