using GetWay.Share.Model.GeneralModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Options;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;

namespace PersonelManagement.Domain
{
    public class UserRelationService : Service<UserRelation, UserRelationInsertInputVM, BoolResult, UserRelationUpdateInputVM, BoolResult, object, BoolResult, object, UserRelationOuputDTO, UserRelationListFilterVM, UserRelationOuputDTO>, IUserRelationService
    {
        private readonly IUserRelationRepository _UserRelationRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        public UserRelationService(IUserRelationRepository UserRelationRepository,
            IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo) : base(UserRelationRepository, mapper)
        {
            _UserRelationRepository = UserRelationRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _requestInfo = requestInfo;
        }
        public async Task<BoolResult> CreateAsync(UserRelationInsertInputVM dto, CancellationToken cancellationToken)
        {
            var obj = dto.Adapt<UserRelation>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.RecordStatus = (byte)RecordStatus.On;
            var result = await _UserRelationRepository.AddEntityAsync(obj, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _UserRelationRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;

            await _UserRelationRepository.UpdateAsync(getData, cancellationToken);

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

        public async Task<PagedResult<UserRelationOuputDTO>> ListAsync(UserRelationListFilterVM dto, CancellationToken cancellationToken)
        {
            int PageIndex = dto.pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = dto.pageSize ?? _pagingSettings.PageSize;

            var getData = await _UserRelationRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;
             var data=getData.Results.Adapt<List<UserRelationOuputDTO>>();
            PagedResult<UserRelationOuputDTO> PagedData = new PagedResult<UserRelationOuputDTO>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount,
                Results = data,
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

            await _UserRelationRepository.UpdateAsync(getData, cancellationToken);

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }
    }
}

