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
using HRBoxLibrary.Helper.Enum;
using MultiLanguage.Helper;
using System.Transactions;
using GetWay.Share.Model;
using Mapster;
namespace PersonelManagement.Domain
{
    public class PackageRoleService : Service<PackageRole, PackageRoleInsertInputVM, BoolResult, PackageRoleUpdateInputVM, BoolResult, object, BoolResult, object, PackageRoleOuputDTO, PackageRoleListFilterVM, PackageRoleOuputDTO>, IPackageRoleService
    {
        private readonly IPackageRoleRepository _PackageRoleRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IPackageRoleLogService _packageRoleLogService;
        private readonly IRequestLanguage _requestLanguage;


        public PackageRoleService(IPackageRoleRepository PackageRoleRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper,
            IPackageRoleLogService packageRoleLogService, IRequestInfo requestInfo, IRequestLanguage requestLanguage) : base(PackageRoleRepository, mapper)
        {
            _PackageRoleRepository = PackageRoleRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _packageRoleLogService = packageRoleLogService;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
        }


        public async Task<BoolResult> CreateAsync(PackageRoleInsertInputVM dto, CancellationToken cancellationToken)
        {
            PackageRole obj = new PackageRole
            {
                CreatedByUserId = _requestInfo.UserId,
                CreatedOnDate = DateTime.Now,
                RecordStatus = (byte)RecordStatus.On,
                IsDelete = false,
                PackageId = dto.PackageId,
                RoleId = dto.RoleId
            };

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _PackageRoleRepository.AddEntityAsync(obj, cancellationToken);
                await _packageRoleLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _PackageRoleRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _PackageRoleRepository.UpdateAsync(getData, cancellationToken);
                await _packageRoleLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        /// <summary>
        /// TODO
        /// </summary>
        /// <param name="id"></param>
        /// <param name="language"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<PackageRoleOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _PackageRoleRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.Package);

            if (getData != null && getData.DeletedOnDate == null)
            {
                var result = getData.Adapt<PackageRoleOuputDTO>();
                //var result = _mapper.Map<PackageRoleOuputDTO>(getData);
                result.Package = getData.Package.Adapt<PackageRoleOuputDT_On_PackageOuputDTO>();
                //result.Package = _mapper.Map<PackageRoleOuputDT_On_PackageOuputDTO>(getData.Package);
                result.Package.Name = LanguageManager.FilterByLanguage(getData.Package.Name, _requestLanguage.Language).data;
                result.Package.Description = LanguageManager.FilterByLanguage(getData.Package.Description, _requestLanguage.Language).data;
                return result;
            }
            else
                return null;
        }

        public async Task<PagedResult<PackageRoleOuputDTO>> ListAsync(PackageRoleListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _PackageRoleRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<PackageRoleOuputDTO> PagedData = new PagedResult<PackageRoleOuputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var fiterData = LanguageManager.FilterByLanguage(item.Package.Name, _requestLanguage.Language);
                if (fiterData != null && item.DeletedOnDate == null)
                {
                    var data = item.Adapt<PackageRoleOuputDTO>();
                    data.Package = item.Package.Adapt<PackageRoleOuputDT_On_PackageOuputDTO>();
                    data.Package.Name = LanguageManager.FilterByLanguage(item.Package.Name, _requestLanguage.Language).data;
                    data.Package.Description = LanguageManager.FilterByLanguage(item.Package.Description, _requestLanguage.Language).data;
                    PagedData.Results.Add(data);
                }
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, PackageRoleUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _PackageRoleRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            getData.RoleId = dto.RoleId;
            getData.PackageId = dto.PackageId;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _PackageRoleRepository.UpdateAsync(getData, cancellationToken);
                await _packageRoleLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

