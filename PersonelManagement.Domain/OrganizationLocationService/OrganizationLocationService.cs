using HRBoxLibrary.Helper.Utilities;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using Microsoft.Extensions.Options;
using HRBoxLibrary.Helper.Extensions;
using Service.Domain;
using MapsterMapper;
using PersonelManagement.Core.Service;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Model;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using GetWay.Share.Model.Enums;
using MultiLanguage.Helper;
using System.Transactions;
using GetWay.Share.Model;
using Mapster;
namespace PersonelManagement.Domain
{
    public class OrganizationLocationService : Service<OrganizationLocation, OrganizationLocationInsertInputVM, BoolResult, OrganizationLocationUpdateInputVM, BoolResult, object, BoolResult, object, OrganizationLocationOuputDTO, OrganizationLocationListFilterVM, OrganizationLocationOuputDTO>, IOrganizationLocationService
    {
        private readonly IOrganizationLocationRepository _OrganizationLocationRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IOrganizationLocationsLogService _organizationLocationsLogService;
        private readonly IRequestLanguage _requestLanguage;



        public OrganizationLocationService(IOrganizationLocationRepository OrganizationLocationRepository,
            IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper, IRequestInfo requestInfo,
            IOrganizationLocationsLogService organizationLocationsLogService, IRequestLanguage requestLanguage) : base(OrganizationLocationRepository, mapper)
        {
            _OrganizationLocationRepository = OrganizationLocationRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _organizationLocationsLogService = organizationLocationsLogService;
            _requestLanguage = requestLanguage;
        }


        public async Task<BoolResult> CreateAsync(OrganizationLocationInsertInputVM dto, CancellationToken cancellationToken)
        {
            var obj = dto.Adapt<OrganizationLocation>();
            //OrganizationLocation obj = _mapper.Map<OrganizationLocation>(dto);
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;
            obj.Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Description);
            obj.Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title);
            obj.ManagerName = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.ManagerName);

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _OrganizationLocationRepository.AddEntityAsync(obj, cancellationToken);
                await _organizationLocationsLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _OrganizationLocationRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _OrganizationLocationRepository.UpdateAsync(getData, cancellationToken);
                await _organizationLocationsLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<OrganizationLocationOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _OrganizationLocationRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.Organization);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<OrganizationLocationOuputDTO>();
                    //var res = _mapper.Map<OrganizationLocationOuputDTO>(getData);
                    res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;
                    res.ManagerName = LanguageManager.FilterByLanguage(getData.ManagerName, _requestLanguage.Language).data;
                    res.Description = LanguageManager.FilterByLanguage(getData.Description, _requestLanguage.Language).data;
                    //res.Organization = _mapper.Map<OrganizationOuputDTO_On_OrganizationLocationOuputDTO>(getData.Organization);
                    res.Organization = getData.Organization.Adapt<OrganizationOuputDTO_On_OrganizationLocationOuputDTO>();
                    res.Organization.Name = LanguageManager.FilterByLanguage(getData.Organization.Name, _requestLanguage.Language).data;
                    res.Organization.Description = LanguageManager.FilterByLanguage(getData.Organization.Description, _requestLanguage.Language).data;
                    return res;
                }
                else
                    return null;
            }
            else
                return null;
        }

        public async Task<PagedResult<OrganizationLocationOuputDTO>> ListAsync(OrganizationLocationListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _OrganizationLocationRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<OrganizationLocationOuputDTO> PagedData = new PagedResult<OrganizationLocationOuputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var fiterData = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language);
                if (fiterData != null && item.DeletedOnDate == null)
                {
                    var data = item.Adapt<OrganizationLocationOuputDTO>();
                    data.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
                    data.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                    data.ManagerName = LanguageManager.FilterByLanguage(item.ManagerName, _requestLanguage.Language).data;
                    data.Organization = null;
                    PagedData.Results.Add(data);
                }
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, OrganizationLocationUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _OrganizationLocationRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;


            //getData = dto.Adapt<OrganizationLocation>();
            //var data = item.Adapt<OrganizationLocationOuputDTO>();

            if (!string.IsNullOrWhiteSpace(dto.Title))
                getData.Title = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Title, getData.Title);

            if (!string.IsNullOrWhiteSpace(dto.Description))
                getData.Description = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Description, getData.Description);

            if (!string.IsNullOrWhiteSpace(dto.ManagerName))
                getData.ManagerName = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.ManagerName, getData.ManagerName);

            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;

            getData.LastModifiedOnDate = DateTime.Now;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _OrganizationLocationRepository.UpdateAsync(getData, cancellationToken);
                await _organizationLocationsLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

