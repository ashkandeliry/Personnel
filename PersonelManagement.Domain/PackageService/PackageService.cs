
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
using System.Transactions;
using Personel.Core.Model;
using GetWay.Share.Model.GeneralModels;

namespace PersonelManagement.Domain
{
    public class PackageService : Service<Package, PackageInsertInputVM, BoolResult, PackageUpdateInputVM, BoolResult, object, BoolResult, object, PackageOuputDTO, PackageListFilterVM, PackageOuputDTO>, IPackageService
    {
        private readonly IPackageRepository _PackageRepository;
        private readonly IPackageRoleRepository _PackageRoleRepository;
        private readonly IOrganizationRepository _OrganizationRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;


        public PackageService(IPackageRepository PackageRepository, IPackageRoleRepository PackageRoleRepository, IOrganizationRepository OrganizationRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IRequestLanguage requestLanguage) : base(PackageRepository, mapper)
        {
            _OrganizationRepository = OrganizationRepository;
            _PackageRepository = PackageRepository;
            _PackageRoleRepository = PackageRoleRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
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


            var result = await _PackageRepository.AddEntityAsync(obj, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _PackageRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            var hasDependency = await _PackageRoleRepository.GetByPackageId(id, cancellationToken);
            var HasDependency = await _OrganizationRepository.GetByPackageId(id, cancellationToken);
            if (hasDependency.Count > 0 | HasDependency.Count > 0)
            {
                throw new Exception("35");
            }
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            await _PackageRepository.UpdateAsync(getData, cancellationToken);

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

        public async Task<PagedResult<PackageOuputDTO>> ListAsync(PackageListFilterVM dto, CancellationToken cancellationToken)
        {
            int PageIndex = dto.pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = dto.pageSize ?? _pagingSettings.PageSize;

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
            getData.MonthsDuration = dto.MonthsDuration;
            getData.Price = dto.Price;

            await _PackageRepository.UpdateAsync(getData, cancellationToken);
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }

}

