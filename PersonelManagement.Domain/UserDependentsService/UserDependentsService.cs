
using GetWay.Share.Model.GeneralModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;

namespace PersonelManagement.Domain
{
    public class UserDependentsService : Service<UserDependent, UserDependentsInsertInputVM, BoolResult, UserDependentsUpdateInputVM, BoolResult, object, BoolResult, object, UserDependentsOuputDTO, UserDependentsListFilterVM, UserDependentsOuputDTO>, IUserDependentsService
    {
        private readonly IUserDependentsRepository _UserDependentsRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly GetWayServiceSettings _getWayServiceSettings;
        private readonly IUserService _userService;

        public UserDependentsService(IUserDependentsRepository UserDependentsRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
    IMapper mapper, IRequestInfo requestInfo, IRequestLanguage requestLanguage, IUserService userService,
    IHttpContextAccessor httpContextAccessor, IOptionsSnapshot<GetWayServiceSettings> getWayServiceSettings) : base(UserDependentsRepository, mapper)
        {
            _UserDependentsRepository = UserDependentsRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _httpContextAccessor = httpContextAccessor;
            _getWayServiceSettings = getWayServiceSettings.Value;
            _userService = userService;
        }
        public async Task<BoolResult> CreateAsync(UserDependentsInsertInputVM dto, CancellationToken cancellationToken)
        {
            UserDependent objUser = dto.Adapt<UserDependent>();
            objUser.CreatedByUserId = _requestInfo.UserId;
            objUser.CreatedOnDate = DateTime.Now;
            objUser.UserId = dto.UserId;
            objUser.FirstName = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, objUser.FirstName);
            objUser.LastName = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, objUser.LastName);
            objUser.Job = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, objUser.Job);
            objUser.Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, objUser.Description);
            if (dto.RelationType == (int)RelationType.Spouse)
            {
                objUser.IsSpouse = true;
                objUser.IsRelatives = false;
                objUser.IsDependents = false;
            }
            if (dto.RelationType == (int)RelationType.Dependents)
            {
                objUser.IsDependents = true;
                objUser.IsRelatives = false;
                objUser.IsSpouse = false;

            }
            if (dto.RelationType == (int)RelationType.Relatives)
            {
                objUser.IsRelatives = true;
                objUser.IsSpouse = false;
                objUser.IsDependents = false;
            }
            var result = await _UserDependentsRepository.AddEntityAsync(objUser, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserDependentsRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;


            await _UserDependentsRepository.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<UserDependentsOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserDependentsRepository.GetByIdAsync(cancellationToken, id);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.FirstName, _requestLanguage.Language);
                var users = await _userService.GetAsync(getData.UserId, cancellationToken);

                var res = new UserDependentsOuputDTO
                {
                    Id = getData.Id,
                    UserId = getData.UserId,

                    FirstName = LanguageManager.FilterByLanguage(getData.FirstName, _requestLanguage.Language)?.data,
                    LastName = LanguageManager.FilterByLanguage(getData.LastName, _requestLanguage.Language)?.data,
                    Job = LanguageManager.FilterByLanguage(getData.Job, _requestLanguage.Language)?.data,
                    Mobile = LanguageManager.FilterByLanguage(getData.Mobile, _requestLanguage.Language)?.data,
                    Description = LanguageManager.FilterByLanguage(getData.Description, _requestLanguage.Language)?.data,
                    DateOfBirth = getData.DateOfBirth,
                    NationalId = getData.NationalId,
                    Education = getData.Education,
                    Relation = getData.Relation,
                    RelationType = getData.RelationType,

                    IsDependents = getData.IsDependents,
                    IsRelatives = getData.IsRelatives,

                    User = users == null ? null : new UserDependentUserDto
                    {
                        FirstName = users.FirstName,
                        LastName = users.LastName
                    },
                    EducationName = getData.Education.HasValue
    ? EnumHelper.GetDescription((Education)getData.Education.Value)
    : null,

                    RelativeName = getData.RelationType.HasValue
    ? EnumHelper.GetDescription((RelationType)getData.RelationType.Value)
    : null,

                    RelativeTypeName = getData.Relation.HasValue
    ? EnumHelper.GetDescription((Relations)getData.Relation.Value)
    : null

                };

                return res;
            }
            else
                return null;
        }

        public async Task<BoolResult> UpdateAsync(long id, UserDependentsUpdateInputVM model, CancellationToken cancellationToken)
        {
            var getData = await _UserDependentsRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            model.Adapt(getData);
            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;


            if (!string.IsNullOrWhiteSpace(model.FirstName))
                getData.FirstName = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, model.FirstName, getData.FirstName);
            if (!string.IsNullOrWhiteSpace(model.LastName))
                getData.LastName = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, model.LastName, getData.LastName);
            if (!string.IsNullOrWhiteSpace(model.Job))
                getData.Description = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, model.Description, getData.Description);
            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            getData.NationalId = model.NationalId;
            getData.Mobile = model.Mobile;
            getData.DateOfBirth = model.DateOfBirth;
            if (model.RelationType == (int)RelationType.Spouse)
            {
                getData.IsSpouse = true;
                getData.IsRelatives = false;
                getData.IsDependents = false;
            }
            if (model.RelationType == (int)RelationType.Dependents)
            {
                getData.IsDependents = true;
                getData.IsRelatives = false;
                getData.IsSpouse = false;
            }
            if (model.RelationType == (int)RelationType.Relatives)
            {
                getData.IsRelatives = true;
                getData.IsSpouse = false;
                getData.IsDependents = false;
            }
            await _UserDependentsRepository.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<ServiceResult<UserDependentsOuputDTOList>> GetByParams(UserDependentsListFilterVM model)
        {
            var mappingModel = model.Adapt<UserDependentsListFilterVM>();
            mappingModel.UserId = _requestInfo.UserId;
            var result = await _UserDependentsRepository.GetByParam(mappingModel);
            if (result == null)
                return new ServiceResult<UserDependentsOuputDTOList>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };
            foreach (var item in result.data.result)
            {
                var users = await _userService.GetAsync(_requestInfo.UserId, CancellationToken.None);

                item.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
                item.Job = LanguageManager.FilterByLanguage(item.Job, _requestLanguage.Language).data;
                item.FirstName = LanguageManager.FilterByLanguage(item.FirstName, _requestLanguage.Language).data;
                item.LastName = LanguageManager.FilterByLanguage(item.LastName, _requestLanguage.Language).data;
                item.EducationName = item.Education.HasValue
                            ? EnumHelper.GetDescription((Education)item.Education.Value)
                            : null;

                item.RelativeName = item.RelationType.HasValue
                     ? EnumHelper.GetDescription((RelationType)item.RelationType.Value)
                     : null;

                item.RelativeTypeName = item.Relation.HasValue
                     ? EnumHelper.GetDescription((Relationship)item.Relation.Value)
                     : null;
                item.User = users == null ? null : new UserDependentUserDto
                {
                    FirstName = users.FirstName,
                    LastName = users.LastName
                };
            }

            return new ServiceResult<UserDependentsOuputDTOList>()
            {
                data = new UserDependentsOuputDTOList()
                {
                    result = result.data.result,

                    totalCount = result.data.totalCount,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
            };
        }
    }
}
