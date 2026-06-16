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
    public class UserJobService : Service<UserJob, UserJobInsertInputVM, BoolResult, UserJobUpdateInputVM, BoolResult, object, BoolResult, object, UserJobOuputDTO, UserJobListFilterVM, UserJobListOuputDTO>, IUserJobService
    {
        private readonly IUserJobRepository _UserJobRepository;
        private readonly IUserOrganizationRepository _UserOrganizationRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly GetWayServiceSettings _getWayServiceSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public UserJobService(IUserJobRepository UserJobRepository, IUserOrganizationRepository UserOrganizationRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IOptionsSnapshot<GetWayServiceSettings> getWayServiceSettings,
            IMapper mapper, IRequestInfo requestInfo,
            IRequestLanguage requestLanguage, IHttpContextAccessor httpContextAccessor) : base(UserJobRepository, mapper)
        {
            _UserJobRepository = UserJobRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _httpContextAccessor = httpContextAccessor;
            _getWayServiceSettings = getWayServiceSettings.Value;
            _UserOrganizationRepository = UserOrganizationRepository;
        }

        public async Task<LongResult> CreateAsync(UserJobInsertInputVM dto, CancellationToken cancellationToken)
        {
            try
            {
                UserJob objUser = dto.Adapt<UserJob>();
                //UserJob objUser = _mapper.Map<UserJob>(dto);
                objUser.CreatedByUserId = _requestInfo.UserId;
                objUser.LastModifiedByUserId = _requestInfo.UserId;
                objUser.CreatedOnDate = DateTime.Now;
                objUser.LastModifiedOnDate = DateTime.Now;
                //objUser.RecordStatus = (byte)RecordStatus.On;//TODO
                objUser.IsDelete = false;
                objUser.RecordStatus = (byte)RecordStatus.On;
                objUser.Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title);
                objUser.Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Description);
                long id = 0;
                var result = await _UserJobRepository.AddEntityAsync(objUser, cancellationToken);
                id = result.Id;
                return new LongResult { Data = id, Message = SystemGeneralMessage.Success };
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var getData = await _UserJobRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.UserOrganization.Organization);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.IsDelete = true;
            getData.DeletedByUserId = _requestInfo.UserId;



            await _UserJobRepository.UpdateAsync(getData, cancellationToken);


            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<UserJobOuputDTO> GetAsync(int id, CancellationToken cancellationToken)
        {
            var getData = await _UserJobRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.UserOrganization.Organization);
            if (getData == null || getData.DeletedOnDate != null)
            {
                return null;
            }
            var fiterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
            if (fiterData == null)
            {
                return null;
            }
            var cleanHeaders = new HeaderDictionary();

            if (_httpContextAccessor.HttpContext.Request.Headers.TryGetValue("Authorization", out var token))
            {
                cleanHeaders.Add("Authorization", token);
            }
            var res = getData.Adapt<UserJobOuputDTO>();
            res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;
            res.Description = LanguageManager.FilterByLanguage(getData.Description, _requestLanguage.Language).data;
            res.CompanyName = LanguageManager.FilterByLanguage(getData.UserOrganization.Organization.Name, _requestLanguage.Language).data;
            //var data = await RestService.Get<StringResults>(_getWayServiceSettings.AppUrl, $"api/v1/Province/{res.ProvinceId}", cleanHeaders);
            //res.Province=data.
            //TODO
            //res.Province = (await RestService.Get<PlaceOuputDTO>(_getWayServiceSettings.AppUrl, $"api/v1/Place/{getData.ProvinceId}", _httpContextAccessor?.HttpContext?.Request.Headers))?.Name ?? "";
            //res.Industry = (await RestService.Get<IndustryOuputDTO>(_getWayServiceSettings.AppUrl, $"api/v1/Industry/{getData.IndustryId}", _httpContextAccessor?.HttpContext?.Request.Headers))?.Name ?? "";
            //res.JobGroup = (await RestService.Get<JobGroupOuputDTO>(_getWayServiceSettings.AppUrl, $"api/v1/JobGroup/{getData.JobGroupId}", _httpContextAccessor?.HttpContext?.Request.Headers))?.Name ?? "";
            return res;
        }


        public async Task<BoolResult> UpdateAsync(int id, UserJobUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UserJobRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.UserOrganization.Organization);
            if (getData == null || getData.DeletedOnDate != null)
                return null;


            //getData = dto.Adapt<UserJob>();
            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;

            if (!string.IsNullOrWhiteSpace(dto.Title))
                getData.Title = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Title, getData.Title);

            if (!string.IsNullOrWhiteSpace(dto.Description))
                getData.Description = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Description, getData.Description);


            await _UserJobRepository.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<ServiceResult<UserJobOuputDTOList>> GetByParams(UserJobListFilterVM model)
        {
            var mappingModel = model.Adapt<UserJobListFilterVM>();
            mappingModel.UserId = _requestInfo.UserId;
            var result = await _UserJobRepository.GetByParam(mappingModel);
            if (result == null)
                return new ServiceResult<UserJobOuputDTOList>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };
            foreach (var item in result.data.result)
            {
                item.CompanyName = LanguageManager.FilterByLanguage(item.CompanyName, _requestLanguage.Language).data;
                item.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                item.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
                item.ProvinceName = LanguageManager.FilterByLanguage(item.ProvinceName, _requestLanguage.Language).data;
            }
            return new ServiceResult<UserJobOuputDTOList>()
            {
                data = new UserJobOuputDTOList()
                {
                    result = result.data.result.Adapt<List<UserJobOuputDTO>>(),

                    totalCount = result.data.totalCount,
                },
                isSuccessful = result.isSuccessful,
                errorMessage = result.errorMessage,
            };
        }
    }
}

