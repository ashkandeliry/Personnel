using GetWay.Share.Model.GeneralModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;

namespace PersonelManagement.Domain
{
    public class HealthParametersService : IHealthParametersService
    {
        private readonly IUserHealthParametersRepository _userHealthParametersRepository;
        private readonly IHealthParametersRepository _healthParametersRepository;
        private readonly IOrganizationRepository _organizationRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IDocumentService _documentService;


        public HealthParametersService(IHealthParametersRepository healthParametersRepository, IUserHealthParametersRepository userHealthParametersRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IRequestLanguage requestLanguage, IDocumentService documentService,
            IOrganizationRepository organizationRepository)
        {
            _userHealthParametersRepository = userHealthParametersRepository;
            _healthParametersRepository = healthParametersRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
            _organizationRepository = organizationRepository;
            _documentService = documentService;
        }

        public async Task<BoolResult> CreateAsync(HeathParameterInsertInputVM dto, CancellationToken cancellationToken)
        {
            HealthParameter obj = dto.Adapt<HealthParameter>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.OrganizationId = dto.OrganizationId;
            obj.CreatedOnDate = DateTime.Now;
            obj.Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title);
            obj.ParrentId = dto.ParentId;
            var result = await _healthParametersRepository.AddEntityAsync(obj, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var getData = await _healthParametersRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            var hasDependency = await _userHealthParametersRepository.GetByHealthParamId(id, cancellationToken);
            if (hasDependency.Count > 0)
            {
                throw new Exception("35");
            }
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;

            await _healthParametersRepository.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<HeathParametersOutPutVM> GetAsync(int id, CancellationToken cancellationToken)
        {
            HeathParametersOutPutVM res = null;
            HealthParameter healthParameter = null;
            var getData = await _healthParametersRepository.GetByIdAsync(cancellationToken, id);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
                if (fiterData != null)
                {
                    res = new HeathParametersOutPutVM();
                    res = getData.Adapt<HeathParametersOutPutVM>();
                    res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;
                    res.ParentId = getData.ParrentId.Value;
                    if (res.ParentId > 0)
                        healthParameter = await _healthParametersRepository.GetByParentId(res.ParentId, cancellationToken);
                    if (getData.OrganizationId != null)
                    {
                        var getOrg = await _organizationRepository.GetByIdAsync(cancellationToken, getData.OrganizationId);
                        var fiterDataOrg = LanguageManager.FilterByLanguage(getOrg.Name, _requestLanguage.Language);
                        if (fiterDataOrg != null)
                        {
                            res.OrganizationName = LanguageManager.FilterByLanguage(getOrg.Name, _requestLanguage.Language).data;
                            res.ParentName = LanguageManager.FilterByLanguage(healthParameter.Title, _requestLanguage.Language).data;
                        }
                    }
                    return res;
                }
            }

            return res;
        }

        public async Task<BoolResult> UpdateAsync(int id, HeathParameterUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _healthParametersRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            dto.Adapt(getData);
            var filterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
            if (filterData != null)
            {
                getData.ParrentId = dto.ParentId;
                if (!string.IsNullOrWhiteSpace(dto.Title))
                    getData.Title = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Title, getData.Title);
            }

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;

            await _healthParametersRepository.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
        public async Task<ServiceResult<HeathParametersOutPutVMList>> GetByParams(HeathParametersFilterVM model)
        {
            var mappingModel = model.Adapt<HeathParametersFilterVM>();
            var result = await _healthParametersRepository.GetByParam(mappingModel);
            if (result == null)
                return new ServiceResult<HeathParametersOutPutVMList>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };
            foreach (var item in result.data.result)
            {
                if (item.OrganizationId != null)
                {
                    var getOrg = await _organizationRepository.GetByIdAsync(CancellationToken.None, item.OrganizationId);
                    if (getOrg != null)
                    {
                        item.OrganizationName = LanguageManager.FilterByLanguage(getOrg.Name, _requestLanguage.Language).data;
                    }
                }
                item.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                item.ParentName = LanguageManager.FilterByLanguage(item.ParentName, _requestLanguage.Language).data;
            }
            return new ServiceResult<HeathParametersOutPutVMList>()
            {
                data = new HeathParametersOutPutVMList()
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

