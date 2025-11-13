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
using System.Transactions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PersonelManagement.Domain
{
    public class UsersLocationService : Service<UsersLocation, UsersLocationInsertInputVM, BoolResult, UsersLocationUpdateInputVM, BoolResult, object, BoolResult, object, UsersLocationOuputDTO, UsersLocationListFilterVM, UsersLocationOuputDTO>, IUsersLocationService
    {
        private readonly IUsersLocationRepository _UsersLocationRepository;
        private readonly IUsersLocationsLogService _usersLocationsLogRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly IRequestLanguage _requestLanguage;

        public UsersLocationService(IUsersLocationRepository UsersLocationRepository, IRequestInfo requestInfo,
            IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper, IUsersLocationsLogService usersLocationsLogRepository, IRequestLanguage requestLanguage) : base(UsersLocationRepository, mapper)
        {
            _UsersLocationRepository = UsersLocationRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _usersLocationsLogRepository = usersLocationsLogRepository;
            _requestLanguage = requestLanguage;

        }

        public async Task<BoolResult> CreateAsync(UsersLocationInsertInputVM dto, CancellationToken cancellationToken)
        {
            var usersLocation = dto.Adapt<UsersLocation>();
            //var usersLocation = _mapper.Map<UsersLocation>(dto);
            usersLocation.CreatedByUserId = _requestInfo.UserId;
            usersLocation.CreatedOnDate = DateTime.Now;
            usersLocation.RecordStatus = (byte)RecordStatus.On;
            usersLocation.IsDelete = false;
            usersLocation.Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title);
            usersLocation.Address = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Address);

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _UsersLocationRepository.AddEntityAsync(usersLocation, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UsersLocationRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.IsDelete = true;
            getData.DeletedByUserId = _requestInfo.UserId;

            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("کاربر مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد");

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UsersLocationRepository.UpdateAsync(getData, cancellationToken);
                await _usersLocationsLogRepository.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<UsersLocationOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UsersLocationRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, o => o.User);
            if (getData != null && getData.DeletedOnDate == null)
            {
                var res = getData.Adapt<UsersLocationOuputDTO>();
                res.Address = LanguageManager.FilterByLanguage(getData.Address, _requestLanguage.Language).data;
                res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;
                //var res = _mapper.Map<UsersLocationOuputDTO>(getData);
                return res;
            }
            else
                return null;

        }

        public async Task<PagedResult<UsersLocationOuputDTO>> ListAsync(UsersLocationListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _UsersLocationRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            var PagedData = new PagedResult<UsersLocationOuputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var data in getData.Results)
            {
                    var res = data.Adapt<UsersLocationOuputDTO>();
                    res.Address = LanguageManager.FilterByLanguage(data.Address, _requestLanguage.Language).data;
                    res.Title = LanguageManager.FilterByLanguage(data.Title, _requestLanguage.Language).data;
                    PagedData.Results.Add(res);
                
            }
            return PagedData;
        }

        public async Task<BoolResult> UpdateAsync(long id, UsersLocationUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UsersLocationRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("داده مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد");
            getData.Title = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Title, getData.Title);
            getData.Address = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Address, getData.Address);
            //getData = dto.Adapt<UsersLocation>();
            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UsersLocationRepository.UpdateAsync(getData, cancellationToken);
                await _usersLocationsLogRepository.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

