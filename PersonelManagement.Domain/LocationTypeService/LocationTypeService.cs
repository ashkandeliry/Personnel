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
using GetWay.Share.Model.Enums;
using MultiLanguage.Helper;
using System.Transactions;
using HRBoxLibrary.Helper.Enum;
using GetWay.Share.Model;
using Mapster;
namespace PersonelManagement.Domain
{
    public class LocationTypeService : Service<LocationType, LocationTypeInsertInputVM, BoolResult, LocationTypeUpdateInputVM, BoolResult, object, BoolResult, object, LocationTypeOuputDTO, LocationTypeListFilterVM, LocationTypeOuputDTO>, ILocationTypeService
    {
        private readonly ILocationTypeRepository _LocationTypeRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly ILocationTypeLogService _locationTypeLogService;
        private readonly IRequestLanguage _requestLanguage;


        public LocationTypeService(ILocationTypeRepository LocationTypeRepository,
            IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper,
            ILocationTypeLogService locationTypeLogService, IRequestInfo requestInfo, IRequestLanguage requestLanguage) : base(LocationTypeRepository, mapper)
        {
            _LocationTypeRepository = LocationTypeRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _locationTypeLogService = locationTypeLogService;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
        }


        public async Task<BoolResult> CreateAsync(LocationTypeInsertInputVM dto, CancellationToken cancellationToken)
        {
            LocationType obj = new LocationType
            {
                CreatedByUserId = _requestInfo.UserId,
                CreatedOnDate = DateTime.Now,
                RecordStatus = (byte)RecordStatus.On,
                IsDelete = false,
                Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title)
            };

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _LocationTypeRepository.AddEntityAsync(obj, cancellationToken);
                await _locationTypeLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _LocationTypeRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.IsDelete = true;
            getData.DeletedByUserId = _requestInfo.UserId;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _LocationTypeRepository.UpdateAsync(getData, cancellationToken);
                await _locationTypeLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<LocationTypeOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _LocationTypeRepository.GetByIdAsync(cancellationToken, id);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Title,_requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<LocationTypeOuputDTO>();
                    //var res = _mapper.Map<LocationTypeOuputDTO>(getData);
                    res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;
                    return res;
                }
                else
                    return null;
            }
            else
                return null;

        }

        public async Task<PagedResult<LocationTypeOuputDTO>> ListAsync(LocationTypeListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _LocationTypeRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<LocationTypeOuputDTO> PagedData = new PagedResult<LocationTypeOuputDTO>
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
                    var data = item.Adapt<LocationTypeOuputDTO>();
                    //var data = _mapper.Map<LocationTypeOuputDTO>(item);
                    data.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                    PagedData.Results.Add(data);
                }
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, LocationTypeUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _LocationTypeRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            if (!string.IsNullOrWhiteSpace(dto.Title))
                getData.Title = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Title, getData.Title);
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _LocationTypeRepository.UpdateAsync(getData, cancellationToken);
                await _locationTypeLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

