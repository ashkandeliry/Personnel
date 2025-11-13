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
using MultiLanguage.Helper;
using HRBoxLibrary.Helper.Enum;
using GetWay.Share.Model.Enums;
using System.Transactions;
using GetWay.Share.Model;
using static HRBoxLibrary.Helper.Utilities.ResultModel;
using Mapster;
namespace PersonelManagement.Domain
{
    public class PackageService : Service<Package, PackageInsertInputVM, BoolResult, PackageUpdateInputVM, BoolResult, object, BoolResult, object, PackageOuputDTO, PackageListFilterVM, PackageOuputDTO>, IPackageService
    {
        private readonly IPackageRepository _PackageRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IPackageLogService _packageLogService;
        private readonly IRequestLanguage _requestLanguage;


        public PackageService(IPackageRepository PackageRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IPackageLogService packageLogService, IRequestLanguage requestLanguage) : base(PackageRepository, mapper)
        {
            _PackageRepository = PackageRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _packageLogService = packageLogService;
            _requestLanguage = requestLanguage;
        }


        public async Task<BoolResult> CreateAsync(PackageInsertInputVM dto, CancellationToken cancellationToken)
        {
            Package obj = new Package
            {
                CreatedByUserId = _requestInfo.UserId,
                CreatedOnDate = DateTime.Now,
                LastModifiedByUserId = _requestInfo.UserId,
                LastModifiedOnDate = DateTime.Now,
                RecordStatus = (byte)RecordStatus.On,
                Name = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Name),
                Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Description),
                MaxAdminNumber = dto.MaxAdminNumber,
                MaxJobIdNumber = dto.MaxJobIdNumber,
                IsDelete = false,
                MaxUserNumber = dto.MaxUserNumber,
                MonthsDuration = dto.MonthsDuration,
                Price = dto.Price
            };

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _PackageRepository.AddEntityAsync(obj, cancellationToken);
                await _packageLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _PackageRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _PackageRepository.UpdateAsync(getData, cancellationToken);
                await _packageLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<PackageOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _PackageRepository.GetByIdAsync(cancellationToken, id);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Name, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<PackageOuputDTO>();
                    //var res = _mapper.Map<PackageOuputDTO>(getData);
                    res.Name = LanguageManager.FilterByLanguage(getData.Name,_requestLanguage.Language).data;
                    res.Description = LanguageManager.FilterByLanguage(getData.Description,_requestLanguage.Language).data;
                    return res;
                }
                else
                    return null;
            }
            else
                return null;

        }

        public async Task<PagedResult<PackageOuputDTO>> ListAsync(PackageListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _PackageRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<PackageOuputDTO> PagedData = new PagedResult<PackageOuputDTO>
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
                    var data = item.Adapt<PackageOuputDTO>();
                    data.Name = LanguageManager.FilterByLanguage(item.Name, _requestLanguage.Language).data;
                    data.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
                    PagedData.Results.Add(data);
                }
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, PackageUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _PackageRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            if (!string.IsNullOrWhiteSpace(dto.Name))
                getData.Name = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Name, getData.Name);
            if (!string.IsNullOrWhiteSpace(dto.Description))
                getData.Description = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Description, getData.Description);
            getData.MaxAdminNumber = dto.MaxAdminNumber;
            getData.MaxJobIdNumber = dto.MaxJobIdNumber;
            getData.MaxUserNumber = dto.MaxUserNumber;
            getData.Price = dto.Price;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _PackageRepository.UpdateAsync(getData, cancellationToken);
                await _packageLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }

}

