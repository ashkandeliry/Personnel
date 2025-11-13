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
using GetWay.Share.Model.Enums;
using GetWay.Share.Model;
using HRBoxLibrary.Helper.Enum;
using MultiLanguage.Helper;
using System.Transactions;
using HRBoxLibrary.Helper;
using Mapster;
namespace PersonelManagement.Domain
{
    public class UsersLocationService : Service<UsersLocation, UsersLocationInsertInputVM, BoolResult, UsersLocationUpdateInputVM, BoolResult, object, BoolResult, object, UsersLocationOuputDTO, UsersLocationListFilterVM, UsersLocationOuputDTO>, IUsersLocationService
    {
        private readonly IUsersLocationRepository _UsersLocationRepository;
        private readonly IUsersLocationsLogService _usersLocationsLogRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        public UsersLocationService(IUsersLocationRepository UsersLocationRepository, IRequestInfo requestInfo,
            IOptionsSnapshot<CorePagingSettings> pagingSettings, IMapper mapper, IUsersLocationsLogService usersLocationsLogRepository) : base(UsersLocationRepository, mapper)
        {
            _UsersLocationRepository = UsersLocationRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _usersLocationsLogRepository = usersLocationsLogRepository;
        }

        public async Task<BoolResult> CreateAsync(UsersLocationInsertInputVM dto, CancellationToken cancellationToken)
        {
            var usersLocation = dto.Adapt<UsersLocation>();
            //var usersLocation = _mapper.Map<UsersLocation>(dto);
            usersLocation.CreatedByUserId = _requestInfo.UserId;
            usersLocation.CreatedOnDate = DateTime.Now;
            usersLocation.RecordStatus = (byte)RecordStatus.On;
            usersLocation.IsDelete = false;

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
            return PagedData;
        }

        public async Task<BoolResult> UpdateAsync(long id, UsersLocationUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UsersLocationRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            if (getData.User.DeletedOnDate != null || getData.User.IsDelete == true)
                throw new Exception("داده مورد نظر حذف شده است و امکان بروزرسانی اطلاعات آن وجود ندارد");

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

