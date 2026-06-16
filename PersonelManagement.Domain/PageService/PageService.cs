using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.Personel.Core.Model;
using GetWay.Share.Model.Personel.Core.Model.PageVM;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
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
using Service.Core.DataSource;
using Service.Domain;
using System.Transactions;

namespace PersonelManagement.Domain
{
    public class PageService : Service<Page, PageInsertInputVM, BoolResult, PageUpdateInputVM, BoolResult, object, BoolResult, object, PageOutputDTO, PageListFilterVM, PageOutputDTO>, IPageService
    {
        private readonly IRequestInfo _requestInfo;
        private readonly IPageRepository _pageRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IAssetPermissionTypeService _assetPermissionTypeService;
        private readonly IRequestLanguage _requestLanguage;


        public PageService(IRepository<Page> repository, IMapper mapper, IRequestInfo requestInfo, IPageRepository pageRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IAssetPermissionTypeService assetPermissionTypeService, IRequestLanguage requestLanguage) : base(repository, mapper)
        {
            _requestInfo = requestInfo;
            _pageRepository = pageRepository;
            _pagingSettings = pagingSettings.Value;
            _assetPermissionTypeService = assetPermissionTypeService;
            _requestLanguage = requestLanguage;
        }

        public async Task<BoolResult> CreateAsync(PageInsertInputVM dto, CancellationToken cancellationToken)
        {
            Page obj = dto.Adapt<Page>();
            if (dto.ParentId < 1)
                obj.ParentId = null;

            obj.Name = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Name);
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.RecordStatus = (byte)RecordStatus.On;

            var result = await _pageRepository.AddEntityAsync(obj, cancellationToken);

            if (result != null && result.Id > 0)
            {
                AssetPermissionTypeInsertInputVM assetPermissionType = new AssetPermissionTypeInsertInputVM()
                {
                    AssetType = ((int)AssetPermissionEnum.Page),
                    AssetId = (int)result.Id,
                    HasAdd = dto.HasAdd,
                    HasDelete = dto.HasDelete,
                    HasEdit = dto.HasEdit,
                    HasView = dto.HasView,
                };

                await _assetPermissionTypeService.CreateAsync(assetPermissionType, cancellationToken).ConfigureAwait(false); ;
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var assetPermissionTypeInfo = await _assetPermissionTypeService.GetByAssetTypeAndAssetIdAsync(((int)AssetPermissionEnum.Page),(int)id, cancellationToken);
            if (assetPermissionTypeInfo == null)
                throw new Exception("186");//assetPermissionType وجود ندارد

            var result = await _assetPermissionTypeService.DeleteAsync(assetPermissionTypeInfo.Id, cancellationToken);

            if (!result.Data)
                throw new Exception("186");//assetPermissionType وجود ندارد

            var getData = await _pageRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _pageRepository.UpdateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<PageOutputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _pageRepository.GetByIdAsync(cancellationToken, new object[] { id });

            if (getData != null && getData.DeletedOnDate == null)
            {
                var result = getData.Adapt<PageOutputDTO>();
                var assetPermissionType = await _assetPermissionTypeService.GetByAssetTypeAndAssetIdAsync(((int)AssetPermissionEnum.Page), (int)id,cancellationToken);
                result.AssetPermissionType = assetPermissionType;
                return result;
            }
            else
                return null;
        }

        public async Task<Page_List_Output_DTO> GetByIds(PageGetByIds_Dto model, CancellationToken cancellationToken)
        {
            Page_List_Output_DTO positionList = new Page_List_Output_DTO();
            positionList.result = new List<Page_Get_DTO>();

            var getData = await _pageRepository.GetByIds(model.positionIds, cancellationToken);
            foreach (var item in getData)
            {
                if (item != null && item.DeletedOnDate == null)
                {
                    var fiterData = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language);
                    if (fiterData != null)
                    {
                        var res = item.Adapt<Page_Get_DTO>();
                        res.Name = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language).data;
                        positionList.result.Add(res);
                    }
                }
            }
            return positionList;
        }

        public async Task<PagedResult<PageOutputDTO>> ListAsync(PageListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _pageRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<PageOutputDTO> PagedData = new PagedResult<PageOutputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var data = item.Adapt<PageOutputDTO>();

                var assetPermissionType = await _assetPermissionTypeService.GetByAssetTypeAndAssetIdAsync(((int)AssetPermissionEnum.Page), (int)data.Id, cancellationToken);
                data.AssetPermissionType = assetPermissionType;
                PagedData.Results.Add(data);
            }
            return PagedData;
        }

        public async Task<BoolResult> UpdateAsync(long id, PageUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var assetPermissionTypeInfo = await _assetPermissionTypeService.GetByAssetTypeAndAssetIdAsync(((int)AssetPermissionEnum.Page), (int)id, cancellationToken);
            if (assetPermissionTypeInfo == null)
                throw new Exception("186");//assetPermissionType وجود ندارد

            AssetPermissionTypeUpdateInputVM assetPermission = assetPermissionTypeInfo.Adapt<AssetPermissionTypeUpdateInputVM>();
            assetPermission.HasAdd = dto.HasAdd;
            assetPermission.HasDelete = dto.HasDelete;
            assetPermission.HasEdit = dto.HasEdit;
            assetPermission.HasView = dto.HasView;
            var assetPermissionResult = await _assetPermissionTypeService.UpdateAsync((long)assetPermissionTypeInfo.Id, assetPermission, cancellationToken);

            if (assetPermissionResult == null || !assetPermissionResult.Data)
                throw new Exception("186");//assetPermissionType وجود ندارد

            var getData = await _pageRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                throw new Exception("185");//page وجود ندارد

            if (dto.ParentId < 1)
                dto.ParentId = null;
            getData.ParentId = dto.ParentId;
            getData.KeyName = dto.KeyName;
            if (!string.IsNullOrWhiteSpace(dto.Name))
                getData.Name = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Name, getData.Name);
            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _pageRepository.UpdateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
    }
}
