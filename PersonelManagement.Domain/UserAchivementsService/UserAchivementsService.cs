using GetWay.Share.Model.Enums;
using GetWay.Share.Model.Personel.Core.Model;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;
using System.Transactions;

namespace PersonelManagement.Domain;

public class UserAchivementsService :
    Service<UserAchivement, CreateUserAchivementsVM, BoolResult, UpdateUserAchivementsVM, BoolResult, object, BoolResult, object, UserAchivementsListVM, UserAchivementsListVM, UserAchivementsListVM>, IUserAchivementsService
{
    private readonly IUserAchivementsRepository _repository;
    private readonly IRequestInfo _requestInfo;
    private readonly IMapper _mapper;
    private readonly IUserAchivementsLogService _userAchivementsLogService;
    private readonly IRequestLanguage _requestLanguage;
    private readonly CorePagingSettings _pagingSettings;
    public UserAchivementsService(IUserAchivementsRepository repository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IUserAchivementsLogService userAchivementsLogService,
            IUserOrganizationService userOrganizationService, IRequestLanguage requestLanguage) : base(repository, mapper)
    {
        _mapper = mapper;
        _repository = repository;
        _pagingSettings = pagingSettings.Value;
        _requestInfo = requestInfo;
        _requestLanguage = requestLanguage;
        _userAchivementsLogService = userAchivementsLogService;
    }


    public async Task<BoolResult> CreateAsync(CreateUserAchivementsVM model, CancellationToken cancellationToken)
    {
        var obj = model.Adapt<UserAchivement>();
        obj.Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.Description);
        obj.Title = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.Title);
        obj.CreatedByUserId = _requestInfo.UserId;
        obj.CreatedOnDate = DateTime.Now;
        obj.LastModifiedByUserId = _requestInfo.UserId;
        obj.LastModifiedOnDate = DateTime.Now;
        obj.RecordStatus = (byte)RecordStatus.On;
        using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            var result = await _repository.AddEntityAsync(obj, cancellationToken);
            transaction.Complete();
        }
        return new BoolResult() { Data = true, Message = "100" };
    }

    public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        var getData = await _repository.GetByIdAsync(cancellationToken, id);
        if (getData == null)
            return null;
        getData.DeletedOnDate = DateTime.Now;
        getData.IsDelete = true;
        getData.DeletedByUserId = _requestInfo.UserId;
        using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            await _repository.UpdateAsync(getData, cancellationToken);
            await _userAchivementsLogService.CreateAsync(getData, cancellationToken);
            transaction.Complete();
        }
        return new BoolResult { Data = true, Message = "100" };
    }

    public async Task<BoolResult> UpdateAsync(long id, UpdateUserAchivementsVM model, CancellationToken cancellationToken)
    {
        var getData = await _repository.GetByIdAsync(cancellationToken, id);

        if (getData == null)
            return null;

        if (getData.UserId != model.UserId)
        {
            throw new Exception("109");
        }
        getData.AttachmentId = model.AttachmentId;
        getData.Title = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.Title, getData.Title);
        getData.Description = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.Description, getData.Description);
        getData.Month = model.Month;
        getData.Year = model.Year;

        using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            await _repository.UpdateAsync(getData, cancellationToken);
            await _userAchivementsLogService.CreateAsync(getData, cancellationToken);
            transaction.Complete();
        }

        return new BoolResult { Data = true, Message = "100" };
    }

    public async Task<PagedResult<UserAchivementsDto>> ListAsync(UserAchivementsListVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
    {
        var PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
        var PageSize = pageSize ?? _pagingSettings.PageSize;
        var data = await _repository.ListAsync(PageIndex, PageSize, dto.userId, cancellationToken);
        PagedResult<UserAchivementsDto> PagedData = new PagedResult<UserAchivementsDto>
        {
            CurrentPage = data.CurrentPage,
            PageCount = data.PageCount,
            PageSize = data.PageSize,
            RowCount = data.RowCount,
            TotalCount = data.TotalCount
        };

        foreach (var item in data.Results)
        {
            var filterData = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language);
            if (filterData != null)
            {
                PagedData.Results.Add(new UserAchivementsDto
                {
                    Id = item.Id,
                    UserId = item.UserId,
                    Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data,
                    Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data,
                    Year = item.Year,
                    Month = item.Month,
                    AttachmentId = item.AttachmentId,
                });
            }
        }
        return PagedData;
    }

    public async Task<UserAchivementsDto> GetAsync(long id, CancellationToken cancellationToken)
    {
        var model = await _repository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
        if (model == null)
            return null;
        var res = model.Adapt<UserAchivementsDto>();
        res.Title = LanguageManager.FilterByLanguage(model.Title, _requestLanguage.Language)?.data;
        res.Description = LanguageManager.FilterByLanguage(model.Description, _requestLanguage.Language)?.data;
        return res;
    }
}