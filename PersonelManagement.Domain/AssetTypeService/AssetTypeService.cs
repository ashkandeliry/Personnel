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
using System.Transactions;
using GetWay.Share.Model;
using MultiLanguage.Helper;
using GetWay.Share.Model.Enums;
using Mapster;
namespace PersonelManagement.Domain
{
    public class AssetTypeService : Service<AssetType, AssetTypeInsertInputVM, BoolResult, AssetTypeUpdateInputVM, BoolResult, object, BoolResult, object, AssetTypeOuputDTO, AssetTypeListFilterVM, AssetTypeOuputDTO>, IAssetTypeService
    {
        private readonly IAssetTypeRepository _AssetTypeRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IAssetTypeLogService _assetTypeLogService;
        private readonly IRequestLanguage _requestLanguage;
        private readonly IElasticSearchService<AssetType> _elasticSearch;


        public AssetTypeService(IAssetTypeRepository AssetTypeRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo,
            IAssetTypeLogService assetTypeLogService,
            IRequestLanguage requestLanguage, IElasticSearchService<AssetType> elasticSearch) : base(AssetTypeRepository, mapper)
        {
            _AssetTypeRepository = AssetTypeRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _assetTypeLogService = assetTypeLogService;
            _requestLanguage = requestLanguage;
            _elasticSearch = elasticSearch;
        }


        public async Task<BoolResult> CreateAsync(AssetTypeInsertInputVM dto, CancellationToken cancellationToken)
        {
            AssetType obj = new AssetType
            {
                CreatedByUserId = _requestInfo.UserId,
                CreatedOnDate = DateTime.Now,
                RecordStatus = (byte)RecordStatus.On,
                DefaultUrlToEdit = dto.DefaultUrlToEdit,
                DefaultUrlToOpen = dto.DefaultUrlToOpen,
                FormRelationType = dto.FormRelationType,
                IsInCartable = dto.IsInCartable,
                KeyName = dto.KeyName,
                IsDelete = false,
                ParentId = dto.ParentId,
                Name = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Name),
                Value = dto.Value,
                Type = dto.Type,
            };

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _AssetTypeRepository.AddEntityAsync(obj, cancellationToken);
                await _assetTypeLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
                await _elasticSearch.IndexAsync(obj, obj.Id.ToString());
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _AssetTypeRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _AssetTypeRepository.UpdateAsync(getData, cancellationToken);
                await _assetTypeLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
                await _elasticSearch.DeleteAsync(id.ToString());
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<AssetTypeOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            AssetType getData;
            var elasticRes = await _elasticSearch.GetByIdAsync(id.ToString());
            if (elasticRes == null)
                getData = await _AssetTypeRepository.GetByIdAsync(cancellationToken, id);
            else
                getData = elasticRes;
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Name, _requestLanguage.Language);
                if (fiterData != null)
                {
                    //var res = _mapper.Map<AssetTypeOuputDTO>(getData);
                    var res = getData.Adapt<AssetTypeOuputDTO>();

                    res.Name = LanguageManager.FilterByLanguage(getData.Name, _requestLanguage.Language).data;
                    return res;
                }
                else
                    return null;
            }
            else
                return null;

        }

        public async Task<PagedResult<AssetTypeOuputDTO>> ListAsync(AssetTypeListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;
            var res = await _elasticSearch.SearchAsync(s=>s.ElasticWhere(
                p=>p.Term(t=>t.Field(f=>f.IsDelete ).Value(false))
                )
                , PageIndex, PageSize
                );
            var getData = await _AssetTypeRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<AssetTypeOuputDTO> PagedData = new PagedResult<AssetTypeOuputDTO>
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
                    //var data = _mapper.Map<AssetTypeOuputDTO>(item);
                    var data = item.Adapt<AssetTypeOuputDTO>();

                    data.Name = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language).data;
                    PagedData.Results.Add(data);
                }
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, AssetTypeUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _AssetTypeRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            if (!string.IsNullOrWhiteSpace(dto.Name))
                getData.Name = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Name, getData.Name);
            getData.ParentId = dto.ParentId;
            getData.DefaultUrlToEdit = dto.DefaultUrlToEdit;
            getData.DefaultUrlToOpen = dto.DefaultUrlToOpen;
            getData.FormRelationType = dto.FormRelationType;
            getData.IsInCartable = dto.IsInCartable;
            getData.KeyName = dto.KeyName;
            getData.Name = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Name, getData.Name);
            getData.Type = dto.Type;
            getData.Value = dto.Value;
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _AssetTypeRepository.UpdateAsync(getData, cancellationToken);
                await _assetTypeLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
                //await _elasticSearch.UpdateAsync(getData, id.ToString());
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

