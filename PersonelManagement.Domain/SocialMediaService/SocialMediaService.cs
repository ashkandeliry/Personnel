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
    public class SocialMediaService : Service<SocialMedium, SocialMediaInsertInputVM, BoolResult, SocialMediaUpdateInputVM, BoolResult, object, BoolResult, object, SocialMediaOuputDTO, SocialMediaListFilterVM, SocialMediaOuputDTO>, ISocialMediaService
    {
        private readonly ISocialMediaRepository _PositionRepository;
        private readonly CorePagingSettings _pagingSettings;
        private readonly IMapper _mapper;
        private readonly IRequestInfo _requestInfo;
        private readonly ISocialMediaLogService _socialMediaLogService;
        private readonly IRequestLanguage _requestLanguage;

        public SocialMediaService(ISocialMediaRepository SocialMediaRepository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, ISocialMediaLogService socialMediaLogService, IRequestInfo requestInfo, IRequestLanguage requestLanguage) : base(SocialMediaRepository, mapper)
        {
            _PositionRepository = SocialMediaRepository;
            _pagingSettings = pagingSettings.Value;
            _mapper = mapper;
            _socialMediaLogService = socialMediaLogService;
            _requestInfo = requestInfo;
            _requestLanguage = requestLanguage;
        }

        public async Task<BoolResult> CreateAsync(SocialMediaInsertInputVM dto, CancellationToken cancellationToken)
        {
            SocialMedium obj = dto.Adapt<SocialMedium>();
            obj.CreatedByUserId = _requestInfo.UserId;
            obj.CreatedOnDate = DateTime.Now;
            obj.IsDelete = false;
            obj.RecordStatus = (byte)RecordStatus.On;
            obj.Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, dto.Title);

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                var result = await _PositionRepository.AddEntityAsync(obj, cancellationToken);
                await _socialMediaLogService.CreateAsync(result, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

        public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _PositionRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;
            getData.DeletedOnDate = DateTime.Now;
            getData.DeletedByUserId = _requestInfo.UserId;
            getData.IsDelete = true;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _PositionRepository.UpdateAsync(getData, cancellationToken);
                await _socialMediaLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }

            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }


        public async Task<SocialMediaOuputDTO> GetAsync(long id, CancellationToken cancellationToken)
        {
            var getData = await _PositionRepository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id });
            if (getData != null && getData.DeletedOnDate == null)
            {
                var fiterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
                if (fiterData != null)
                {
                    var res = getData.Adapt<SocialMediaOuputDTO>();
                    res.Title = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language).data;

                    return res;
                }
                else
                    return null;
            }
            else
                return null;
        }

        public async Task<PagedResult<SocialMediaOuputDTO>> ListAsync(SocialMediaListFilterVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
        {
            int PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
            int PageSize = pageSize ?? _pagingSettings.PageSize;

            var getData = await _PositionRepository.List(PageIndex, PageSize, cancellationToken);
            if (getData.Results.Count <= 0)
                return null;

            PagedResult<SocialMediaOuputDTO> PagedData = new PagedResult<SocialMediaOuputDTO>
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
                    var data = item.Adapt<SocialMediaOuputDTO>();
                    data.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
                    PagedData.Results.Add(data);
                }
            }
            return PagedData;

        }

        public async Task<BoolResult> UpdateAsync(long id, SocialMediaUpdateInputVM dto, CancellationToken cancellationToken)
        {
            var getData = await _PositionRepository.GetByIdAsync(cancellationToken, id);
            if (getData == null || getData.DeletedOnDate != null)
                return null;


            //getData = dto.Adapt<SocialMedium>();

            var filterData = LanguageManager.FilterByLanguage(getData.Title, _requestLanguage.Language);
            if (filterData != null)
            {
                if (!string.IsNullOrWhiteSpace(dto.Title))
                    getData.Title = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, dto.Title, getData.Title);
            }
            dto.Adapt(getData);


            getData.LastModifiedByUserId = _requestInfo.UserId;

            getData.LastModifiedOnDate = DateTime.Now;

            using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                await _PositionRepository.UpdateAsync(getData, cancellationToken);
                await _socialMediaLogService.CreateAsync(getData, cancellationToken);
                transaction.Complete();
            }
            return new BoolResult { Data = true, Message = SystemGeneralMessage.Success };
        }

    }
}

