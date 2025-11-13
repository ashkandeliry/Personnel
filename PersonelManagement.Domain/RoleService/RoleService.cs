using BaseInfo.Core.Model;
using GetWay.Share.Model;
using GetWay.Share.Model.Enums;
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
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;
using System.Transactions;

namespace PersonelManagement.Domain
{
    public class RoleService : Service<Role, RoleInsertInputVM, BoolResult, RoleUpdateInputVM, BoolResult, object, BoolResult, object, RoleOuputDTO, RoleListFilterVM, RoleOuputDTO>, IRoleService
    {
        private readonly IRoleRepository _RoleRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IPermissionRoleLogService _permissionRoleLogService;
        private readonly IRequestLanguage _requestLanguage;


        public RoleService(IRoleRepository PermissionRoleRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IPermissionRoleLogService permissionRoleLogService, IRequestLanguage requestLanguage) : base(PermissionRoleRepository, mapper)
        {
            _RoleRepository = PermissionRoleRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _permissionRoleLogService = permissionRoleLogService;
            _requestLanguage = requestLanguage;
        }

        public async Task<BoolResult> CreateAsync(RoleInsertInputVM dto, CancellationToken cancellationToken)
        {
            Role obj = dto.Adapt<Role>();
            //PermissionRole obj = _mapper.Map<PermissionRole>(dto);
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;
            obj.Name = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Name);
            obj.KeyName = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.KeyName);
            obj.RoleName = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.RoleName);

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _RoleRepository.AddEntityAsync(obj, cancellationToken);
                await _permissionRoleLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _RoleRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _RoleRepository.UpdateAsync(getData, cancellationToken);
                await _permissionRoleLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<RoleOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _RoleRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id });
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Name, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<RoleOuputDTO>();
                    res.Name = LanguageManager.FilterByLanguage(getData.Name, _requestLanguage.Language).data;
                    res.KeyName = LanguageManager.FilterByLanguage(getData.KeyName, _requestLanguage.Language).data;
                    res.RoleName = LanguageManager.FilterByLanguage(getData.RoleName, _requestLanguage.Language).data;

                    return res;
                }
                else
                    return null;
            }
            else
                return null;
        }

        //public async Task<List<RoleRoutOutputDto>> GetRouteListAsynce(CancellationToken cancellationToken)
        //{
        //    List<RoleRoutOutputDto> result = new List<RoleRoutOutputDto>();
        //    var getData = await _RoleRepository.GetRoutList(cancellationToken);
        //    if (getData == null)
        //    {
        //        return null;
        //    }
        //    foreach (var item in getData)
        //    {
        //        var fiterData = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language);
        //        if (fiterData != null)
        //        {
        //            var res = getData.Adapt<RoleRoutOutputDto>();
        //            res.Title = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language).data;
        //            res.KeyName = LanguageManager.FilterByLanguage(item.KeyName, _requestLanguage.Language).data;
        //            res.RoleName = LanguageManager.FilterByLanguage(item.RoleName, _requestLanguage.Language).data;
        //            res.HasChild = await _RoleRepository.HasChild(item.Id, cancellationToken);
        //            res.RoleId = item.Id;
        //            result.Add(res);
        //        }
        //    }
        //    return result;
        //}
        /*public async Task<PagedResult<RoleOuputDTO>> ListAsync(RoleListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _RoleRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<RoleOuputDTO> PagedData = new PagedResult<RoleOuputDTO>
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
                    var data = item.Adapt<RoleOuputDTO>();
                    data.Name = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language).data;
                    data.KeyName = LanguageManager.FilterByLanguage(item.KeyName, _requestLanguage.Language).data;
                    data.RoleName = LanguageManager.FilterByLanguage(item.RoleName, _requestLanguage.Language).data;
                    PagedData.Results.Add(data);
                }
            }
            return PagedData;

        }*/

        public async Task<BoolResult> UpdateAsync(long id, RoleUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _RoleRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            //getData = dto.Adapt<PermissionRole>();
            //getData = _mapper.Map<PermissionRole>(dto);

            if (!string.IsNullOrWhiteSpace(dto.Name))
                getData.Name = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Name, getData.Name);

            if (!string.IsNullOrWhiteSpace(dto.KeyName))
                getData.KeyName = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.KeyName, getData.KeyName);

            if (!string.IsNullOrWhiteSpace(dto.RoleName))
                getData.RoleName = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.RoleName, getData.RoleName);

            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;

            getData.LastModifiedOnDate = DateTime.Now;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _RoleRepository.UpdateAsync(getData, cancellationToken);
                await _permissionRoleLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

