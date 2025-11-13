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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Mapster;
namespace PersonelManagement.Domain
{
    public class UserRelationService : Service<UserRelation, UserRelationInsertInputVM, BoolResult, UserRelationUpdateInputVM, BoolResult, object, BoolResult, object, UserRelationOuputDTO, UserRelationListFilterVM, UserRelationOuputDTO>, IUserRelationService
    {
        private readonly IUserRelationRepository _UserRelationRepository;
        private readonly IUserRelationsLogService _userRelationsLogService;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        public UserRelationService(IUserRelationRepository UserRelationRepository,
            IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IUserRelationsLogService userRelationsLogService) : base(UserRelationRepository, mapper)
        {
            _UserRelationRepository = UserRelationRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
            _userRelationsLogService = userRelationsLogService;
        }
        public async Task<BoolResult> CreateAsync(UserRelationInsertInputVM dto, CancellationToken cancellationToken)
        {
            var obj = dto.Adapt<UserRelation>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.RecordStatus = (byte)RecordStatus.On;
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _UserRelationRepository.AddEntityAsync(obj, cancellationToken);
                await _userRelationsLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserRelationRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserRelationRepository.UpdateAsync(getData, cancellationToken);
                await _userRelationsLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<UserRelationOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserRelationRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id });
            if (getData != null && getData.DeletedOnDate == null)
            {
                var res = getData.Adapt<UserRelationOuputDTO>();
                return res;
            }
            else
                return null;
        }

        public async Task<PagedResult<UserRelationOuputDTO>> ListAsync(UserRelationListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _UserRelationRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<UserRelationOuputDTO> PagedData = new PagedResult<UserRelationOuputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            return PagedData;

        }
        public async Task<List<UserRelationOuputDTO>> GetChildren(long UserId, CancellationToken cancellationToken)
        {
            return (await _UserRelationRepository.GetChildren(UserId, cancellationToken)).Select(o => o.Adapt<UserRelationOuputDTO>()).ToList();
        }

        public async Task<BoolResult> UpdateAsync(long id, UserRelationUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _UserRelationRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            //getData = dto.Adapt<UserRelation>();
            dto.Adapt(getData);
            getData.LastModifiedByUserId = _requestInfo.UserId;
            getData.LastModifiedOnDate = DateTime.Now;
            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _UserRelationRepository.UpdateAsync(getData, cancellationToken);
                await _userRelationsLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
    }
}

