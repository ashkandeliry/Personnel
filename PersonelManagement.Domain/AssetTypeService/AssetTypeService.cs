using GetWay.Share.Model.GeneralModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;

namespace PersonelManagement.Domain
{
    public class AssetTypeService : Service<AssetType, AssetTypeInsertInputVM, BoolResult, AssetTypeUpdateInputVM, BoolResult, object, BoolResult, object, AssetTypeOuputDTO, AssetTypeListFilterVM, AssetTypeOuputDTO>, IAssetTypeService
    {
        private readonly IAssetRoleRepository _AssetRoleRepository;
        private readonly IAssetTypeRepository _AssetTypeRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;


        public AssetTypeService(IAssetTypeRepository assetTypeRepository, IAssetRoleRepository assetRoleRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo,
            IRequestLanguage requestLanguage) : base(assetTypeRepository, mapper)
        {
            _AssetTypeRepository = assetTypeRepository;
            _AssetRoleRepository = assetRoleRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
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

            var result = await _AssetTypeRepository.AddEntityAsync(obj, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _AssetTypeRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            var hasDependency = await _AssetRoleRepository.GetByAssetTypeId(id, cancellationToken);
            if (hasDependency.Count > 0)
            {
                throw new Exception("35");
            }
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            await _AssetTypeRepository.UpdateAsync(getData, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<AssetTypeOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            AssetType getData = getData = await _AssetTypeRepository.GetByIdAsync(cancellationToken, id);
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

        public async Task<PagedResult<AssetTypeOuputDTO>> ListAsync(AssetTypeListFilterVM dto, CancellationToken cancellationToken)
        {
            int PageIndex = dto.pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = dto.pageSize ?? _pagingSettings.PageSize;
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

            await _AssetTypeRepository.UpdateAsync(getData, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

