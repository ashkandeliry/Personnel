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
using GetWay.Share.Model.Enums;
using MultiLanguage.Helper;
using HRBoxLibrary.Helper.Enum;
using System.Transactions;
using GetWay.Share.Model;
using HRBoxLibrary.Helper;
using Mapster;
namespace PersonelManagement.Domain
{
    public class OrganizationService : Service<Organization, OrganizationInsertInputVM, BoolResult, OrganizationUpdateInputVM, BoolResult, object, BoolResult, object, OrganizationOuputDTO, OrganizationListFilterVM, OrganizationOuputDTO>, IOrganizationService
    {
        private readonly IOrganizationRepository _OrganizationRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IRequestInfo _requestInfo;
        private readonly IOrganizationLogService _organizationLogService;
        private readonly IMapper _mapper;
        private readonly IRequestLanguage _requestLanguage;

        public OrganizationService(IOrganizationRepository OrganizationRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IOrganizationLogService organizationLogService, IRequestLanguage requestLanguage) : base(OrganizationRepository, mapper)
        {
            _OrganizationRepository = OrganizationRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _organizationLogService = organizationLogService;
            _requestLanguage = requestLanguage;
        }


        /// <summary> TODO
        /// فیلد زی نباید در این جدول باشد : DefaultOrgPlaceId
        /// فیلد زیر چرا کلید خارجی روی جدول پکیج ندار ؟ PackageId
        /// </summary>
        /// <param name="dto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<BoolResult> CreateAsync(OrganizationInsertInputVM dto, CancellationToken cancellationToken)
        {
            Organization obj = dto.Adapt<Organization>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.LastModifiedOnDate = DateTime.Now;
            obj.LastModifiedByUserId = _requestInfo.UserId;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;
            obj.Name = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Name);
            obj.Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Description);

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _OrganizationRepository.AddEntityAsync(obj, cancellationToken);
                //dto.Id = result == null ? -1 : result.Id;
                await _organizationLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<LongResult> CreateEntityIdResponseAsync(OrganizationInsertInputVM dto, CancellationToken cancellationToken)
        {
            Organization obj = dto.Adapt<Organization>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;
            obj.Name = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Name);
            obj.Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Description);

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _OrganizationRepository.AddEntityAsync(obj, cancellationToken);
                //dto.Id = result == null ? -1 : result.Id;
                await _organizationLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
                return new LongResult { Data = result.Id, Message = SystemGeneralMessage.Success };
            }
        }


        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _OrganizationRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.IsDelete = true;
            getData.DeletedByUserId = _requestInfo.UserId;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _OrganizationRepository.UpdateAsync(getData, cancellationToken);
                await _organizationLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<OrganizationOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _OrganizationRepository.GetByIdAsync(cancellationToken, id);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Name, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<OrganizationOuputDTO>();
                    res.Name = LanguageManager.FilterByLanguage(getData.Name, _requestLanguage.Language).data;
                    res.Description = LanguageManager.FilterByLanguage(getData.Description, _requestLanguage.Language).data;

                    return res;
                }
                else
                    return null;
            }
            else
                return null;

        }

        public async Task<PagedResult<OrganizationOuputDTO>> ListAsync(OrganizationListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _OrganizationRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<OrganizationOuputDTO> PagedData = new PagedResult<OrganizationOuputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var fiterData = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language);
                if (fiterData != null && item.DeletedOnDate == null)
                {
                    var data = item.Adapt<OrganizationOuputDTO>();
                    data.Name = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language).data;
                    data.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
                    PagedData.Results.Add(data);
                }
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, OrganizationUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _OrganizationRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;



            if (!string.IsNullOrWhiteSpace(dto.Name))
            getData.Name = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Name, getData.Name);

            if (!string.IsNullOrWhiteSpace(dto.Description))
                getData.Description = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Description, getData.Description);

            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;

            getData.LastModifiedOnDate = DateTime.Now;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _OrganizationRepository.UpdateAsync(getData, cancellationToken);
                await _organizationLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

