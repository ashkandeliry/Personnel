using System.Transactions;
using GetWay.Share.Model;
using GetWay.Share.Model.Enums;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;
namespace PersonelManagement.Domain
{
    public class AssetRoleService : Service<AssetRole, AssetRoleInsertInputVM, BoolResult, AssetRoleUpdateInputVM, BoolResult, object, BoolResult, object, AssetRoleOuputDTO, AssetRoleListFilterVM, AssetRoleOuputDTO>, IAssetRoleService
    {
        private readonly IAssetRoleRepository _AssetRoleRepository;
        private readonly IRequestInfo _requestInfo;
        private readonly IAssetRoleLogService _assetRoleLogService;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestLanguage _requestLanguage;

        public AssetRoleService(IAssetRoleRepository AssetRoleRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IAssetRoleLogService assetRoleLogService, IRequestInfo requestInfo, IRequestLanguage requestLanguage) : base(AssetRoleRepository, mapper)
        {
            _AssetRoleRepository = AssetRoleRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _assetRoleLogService = assetRoleLogService;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
        }


        public async Task<BoolResult> CreateAsync(AssetRoleInsertInputVM dto, CancellationToken cancellationToken)
        {
            AssetRole obj = new AssetRole
            {
                CreatedByUserId = _requestInfo.UserId,
                CreatedOnDate = DateTime.Now,
                RecordStatus = (byte)RecordStatus.On,
                AssetTypeId = dto.AssetTypeId,
                RoleId = dto.RoleId,
                IsDelete = false,
            };

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _AssetRoleRepository.AddEntityAsync(obj, cancellationToken);
                await _assetRoleLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _AssetRoleRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _AssetRoleRepository.UpdateAsync(getData, cancellationToken);
                await _assetRoleLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        /// <summary>
        ///   public int RoleId { get; set; }
        ///   public int AssetId { get; set; }
        ///   اطلاعات این دو فیلد باید پر شود TODO.Deliry
        /// </summary>
        /// <param name="id"></param>
        /// <param name="language"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<AssetRoleOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _AssetRoleRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.AssetType);

            if (getData != null && getData.DeletedOnDate == null)
            {
                //var result = _mapper.Map<AssetRoleOuputDTO>(getData);
                var result = getData.Adapt<AssetRoleOuputDTO>();
                result.Type = new AssetType_On_AssetRoleOuputDTO
                {
                    Name = LanguageManager.FilterByLanguage(getData.AssetType.Name, _requestLanguage.Language).data,
                    Id = getData.AssetType.Id
                };
                return result;
            }
            else
                return null;
        }

        /// <summary>
        ///   public int RoleId { get; set; }
        ///   public int AssetId { get; set; }
        ///   اطلاعات این دو فیلد باید پر شود TODO.Deliry
        /// </summary>
        /// <param name="id"></param>
        /// <param name="language"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<PagedResult<AssetRoleOuputDTO>> ListAsync(AssetRoleListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _AssetRoleRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<AssetRoleOuputDTO> PagedData = new PagedResult<AssetRoleOuputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var data = item.Adapt<AssetRoleOuputDTO>();

                //var data = _mapper.Map<AssetRoleOuputDTO>(item);
                data.Type = new AssetType_On_AssetRoleOuputDTO
                {
                    Name = LanguageManager.FilterByLanguage(item.AssetType.Name, _requestLanguage.Language).data,
                    Id = item.AssetType.Id
                };
                PagedData.Results.Add(data);
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, AssetRoleUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _AssetRoleRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            getData.RoleId = dto.RoleId;
            getData.AssetId = dto.AssetId;
            getData.AssetTypeId = dto.AssetTypeId;
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _AssetRoleRepository.UpdateAsync(getData, cancellationToken);
                await _assetRoleLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

