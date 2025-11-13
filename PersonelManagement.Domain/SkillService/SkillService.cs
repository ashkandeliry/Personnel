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
namespace PersonelManagement.Domain
{
    public class SkillService : Service<Skill, CreateSkillRequestDto, BoolResult, UpdateSkillRequestDto, BoolResult, object, BoolResult, object, PagedListSkillResponseDto, PagedListSkillRequestDto, PagedListSkillResponseDto>,
        ISkillService
    {
        private readonly ISkillRepository _service;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly ISkillLogService _LogService;
        private readonly IRequestLanguage _requestLanguage;

        public SkillService(ISkillRepository service, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, ISkillLogService LogService, IRequestInfo requestInfo, IRequestLanguage requestLanguage) : base(service, mapper)
        {
            _service = service;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _LogService = LogService;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
        }

        public async Task<BoolResult> CreateAsync(CreateSkillRequestDto dto, CancellationToken cancellationToken)
        {
            Skill obj = dto.Adapt<Skill>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;
            obj.Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title);

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _service.AddEntityAsync(obj, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _service.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _service.UpdateAsync(getData, cancellationToken);
                await _LogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<PagedListSkillResponseDto> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _service.GetByIdWithIncludesAsync(cancellationToken, new object[] { id });
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<PagedListSkillResponseDto>();
                    res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;

                    return res;
                }
                else
                    return null;
            }
            else
                return null;
        }
        public async Task<PagedResult<PagedListSkillResponseDto>> RootListByType(int type, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _service.RootListByType(type, PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<PagedListSkillResponseDto> PagedData = new PagedResult<PagedListSkillResponseDto>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var fiterData = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language);
                if (fiterData != null && item.DeletedOnDate == null)
                {
                    var data = item.Adapt<PagedListSkillResponseDto>();
                    data.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                    PagedData.Results.Add(data);
                }
            }
            return PagedData;
        }
        public async Task<PagedResult<PagedListSkillResponseDto>> ListByParentIdAndType(long parentId, int type, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _service.ListByParentIdAndType(parentId, type, PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<PagedListSkillResponseDto> PagedData = new PagedResult<PagedListSkillResponseDto>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var fiterData = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language);
                if (fiterData != null && item.DeletedOnDate == null)
                {
                    var data = item.Adapt<PagedListSkillResponseDto>();
                    data.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                    PagedData.Results.Add(data);
                }
            }
            return PagedData;
        }
        public async Task<PagedResult<PagedListSkillResponseDto>> ListAsync(PagedListSkillRequestDto dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _service.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<PagedListSkillResponseDto> PagedData = new PagedResult<PagedListSkillResponseDto>
            {
                CurrentPage = getData.CurrentPage,
                PageCount = getData.PageCount,
                PageSize = getData.PageSize,
                RowCount = getData.RowCount,
                TotalCount = getData.TotalCount
            };
            foreach (var item in getData.Results)
            {
                var fiterData = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language);
                if (fiterData != null && item.DeletedOnDate == null)
                {
                    var data = item.Adapt<PagedListSkillResponseDto>();
                    data.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                    PagedData.Results.Add(data);
                }
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, UpdateSkillRequestDto dto, CancellationToken cancellationToken)
        {
            var getData = await _service.GetByIdAsync(cancellationToken, (int)id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;


            //getData = dto.Adapt<SocialMedium>();

            if (!string.IsNullOrWhiteSpace(dto.Title))
                getData.Title = LanguageManager.DataModifier(HRBoxLibrary.Helper.Enum.ModifiersActions.Update, _requestLanguage.Language, dto.Title, getData.Title);

            dto.Adapt(getData);

            getData.LastModifiedByUserId = _requestInfo.UserId;

            getData.LastModifiedOnDate = DateTime.Now;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _service.UpdateAsync(getData, cancellationToken);
                await _LogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

