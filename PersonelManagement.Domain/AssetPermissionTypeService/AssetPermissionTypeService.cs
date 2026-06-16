using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Options;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Core.DataSource;
using Service.Domain;
using System.Transactions;

namespace PersonelManagement.Domain
{
    public class AssetPermissionTypeService : Service<AssetPermissionType, AssetPermissionTypeInsertInputVM, BoolResult, AssetPermissionTypeUpdateInputVM, BoolResult, object, BoolResult, object, AssetPermissionTypeOutputDTO, AssetPermissionTypeListFilterVM, AssetPermissionTypeOutputDTO>, IAssetPermissionTypeService
    {
        private readonly IAssetPermissionTypeRepository _assetPermissionTypeRepository;
        private readonly IPositionService _positionService;
        private readonly IRequestInfo _requestInfo;
        private readonly CorePagingSettings _pagingSettings;

        public AssetPermissionTypeService(IRepository<AssetPermissionType> repository, IMapper mapper, IPositionService positionService, IRequestInfo requestInfo, IAssetPermissionTypeRepository assetPermissionTypeRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings) : base(repository, mapper)
        {
            _positionService = positionService;
            _requestInfo = requestInfo;
            _assetPermissionTypeRepository = assetPermissionTypeRepository;
            _pagingSettings = pagingSettings.Value;
        }

        public async Task<BoolResult> CreateAsync(AssetPermissionTypeInsertInputVM dto, CancellationToken cancellationToken)
        {
            AssetPermissionType obj = dto.Adapt<AssetPermissionType>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.RecordStatus = (byte)RecordStatus.On;

            await _assetPermissionTypeRepository.AddEntityAsync(obj, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _assetPermissionTypeRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _assetPermissionTypeRepository.UpdateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<AssetPermissionTypeOutputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _assetPermissionTypeRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id });

            if (getData != null && getData.DeletedOnDate == null)
            {
                var result = getData.Adapt<AssetPermissionTypeOutputDTO>();
                var names = await _assetPermissionTypeRepository.GetAssetName(result.AssetType, result.AssetId, cancellationToken);

                result.AssetName = names[0];
                result.AssetTypeName = names[1];
                return result;
            }
            else
                return null;
        }

        public async Task<PagedResult<AssetPermissionTypeOutputDTO>> ListAsync(AssetPermissionTypeListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _assetPermissionTypeRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<AssetPermissionTypeOutputDTO> PagedData = new PagedResult<AssetPermissionTypeOutputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var data = item.Adapt<AssetPermissionTypeOutputDTO>();

                var names = await _assetPermissionTypeRepository.GetAssetName(item.AssetType, item.AssetId, cancellationToken);

                data.AssetName = names[0];
                data.AssetTypeName = names[1];
                PagedData.Results.Add(data);
            }
            return PagedData;
        }


        public async Task<ServiceResult<AssetPermissionTypeOutputDTOList>> GetByParams(AssetPermissionTypeListFilterVM dto, CancellationToken cancellationToken)
        {

            int PageIndex = dto?.pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = dto?.pageSize ?? _pagingSettings.PageSize;

            var getData = await _assetPermissionTypeRepository.GetListByParams(dto, cancellationToken);
            
            if (getData == null || getData.data.result.Count == 0)
                return null;

            return new ServiceResult<AssetPermissionTypeOutputDTOList>()
            {
                data = new AssetPermissionTypeOutputDTOList()
                {
                    result = getData.data.result,
                    totalCount = getData.data.totalCount,
                },
                isSuccessful = getData.isSuccessful,
                errorMessage = getData.errorMessage,
            };
        }

        public async Task<BoolResult> UpdateAsync(long id, AssetPermissionTypeUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _assetPermissionTypeRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            getData.AssetType = dto.AssetType;
            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            getData.AssetId = dto.AssetId;
            getData.HasAdd = dto.HasAdd;
            getData.HasDelete = dto.HasDelete;
            getData.HasEdit = dto.HasEdit;
            getData.HasView = dto.HasView;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _assetPermissionTypeRepository.UpdateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<AssetPermissionTypeOutputDTO> GetByAssetTypeAndAssetIdAsync(int assetType, int assetId, CancellationToken cancellationToken)
        {
            var getData = await _assetPermissionTypeRepository.GetByAssetTypeAndAssetId(assetType, assetId, cancellationToken);

            if (getData != null && getData.DeletedOnDate == null)
            {
                var result = getData.Adapt<AssetPermissionTypeOutputDTO>();
                var names = await _assetPermissionTypeRepository.GetAssetName(result.AssetType, result.AssetId, cancellationToken);

                if (names != null && names.Count() > 0)
                {
                    result.AssetName = names[0];
                    result.AssetTypeName = names[1];
                }
                return result;
            }
            else
                return null;
        }
    }
}
