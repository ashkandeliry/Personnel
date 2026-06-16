using GetWay.Share.Model.GeneralModels;
using GetWay.Share.Model.GeneralModels.CommonModels;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Options;
using MultiLanguage.Helper;
using Personel.Core.Model;
using PersonelManagement.Core.DataSource;
using PersonelManagement.Core.Model.Context;
using PersonelManagement.Core.Service;
using Service.Domain;
using System.Threading;

namespace PersonelManagement.Domain;

public class UserAchivementsService :
    Service<UserAchivement, CreateUserAchivementsVM, BoolResult, UpdateUserAchivementsVM, BoolResult, object, BoolResult, object, UserAchivementsListVM, UserAchivementsListVM, UserAchivementsListVM>, IUserAchivementsService
{
    private readonly IUserAchivementsRepository _repository;
    private readonly IRequestInfo _requestInfo;
    private readonly IMapper _mapper;
    private readonly IRequestLanguage _requestLanguage;
    private readonly CorePagingSettings _pagingSettings;
    private readonly IDocumentService _DocumentService;

    public UserAchivementsService(IUserAchivementsRepository repository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo,
            IUserOrganizationService userOrganizationService, IDocumentService documentService, IRequestLanguage requestLanguage) : base(repository, mapper)
    {
        _mapper = mapper;
        _repository = repository;
        _pagingSettings = pagingSettings.Value;
        _requestInfo = requestInfo;
        _requestLanguage = requestLanguage;
        _DocumentService = documentService;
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
        var result = await _repository.AddEntityAsync(obj, cancellationToken);

        return new BoolResult() { Data = true, Message = "200" };
    }

    public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        var getData = await _repository.GetByIdAsync(cancellationToken, id);
        if (getData == null)
            return null;
        getData.DeletedOnDate = DateTime.Now;
        getData.IsDelete = true;
        getData.DeletedByUserId = _requestInfo.UserId;

        await _repository.UpdateAsync(getData, cancellationToken);

        return new BoolResult { Data = true, Message = "200" };
    }

    public async Task<BoolResult> UpdateAsync(long id, UpdateUserAchivementsVM model, CancellationToken cancellationToken)
    {
        var getData = await _repository.GetByIdAsync(cancellationToken, id);

        if (getData == null)
            return null;

        if (getData.UserId != _requestInfo.UserId)
        {
            throw new Exception("109");//شناسه کاربر معتبر نیست
        }
        getData.AttachmentId = model.AttachmentId;
        getData.Title = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.Title, getData.Title);
        getData.Description = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.Description, getData.Description);
        getData.Month = model.Month;
        getData.Year = model.Year;
        getData.IsActiveYet = model.IsActiveYet;

        await _repository.UpdateAsync(getData, cancellationToken);

        return new BoolResult { Data = true, Message = "200" };
    }

  
    public async Task<UserAchivementsDto> GetAsync(long id, CancellationToken cancellationToken)
    {
        var model = await _repository.GetByIdWithIncludesAsync(cancellationToken, new object[] { id }, x => x.User);
        if (model == null)
            return null;
        var res = model.Adapt<UserAchivementsDto>();
        res.Title = LanguageManager.FilterByLanguage(model.Title, _requestLanguage.Language)?.data;
        res.Description = LanguageManager.FilterByLanguage(model.Description, _requestLanguage.Language)?.data;
        AttachmentVM attachmentData = new AttachmentVM();
        if (res.AttachmentId != null)
        {
            attachmentData = await _DocumentService.GetFileAsync(res.AttachmentId.Value, cancellationToken);
        }
        res.Attachment = attachmentData;
        return res;
    }
    public async Task<ServiceResult<UserAchivementsDtoList>> GetByParams(UserAchivementsListVM model)
    {
        var mappingModel = model.Adapt<UserAchivementsListVM>();
        mappingModel.userId=_requestInfo.UserId;
        var result = await _repository.GetByParam(mappingModel);
        if (result == null)
            return new ServiceResult<UserAchivementsDtoList>() { isSuccessful = result.isSuccessful, errorMessage = result.errorMessage };
        foreach (var item in result.data.result)
        {
            item.Title = LanguageManager.FilterByLanguage(item.Title, _requestLanguage.Language).data;
            item.Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data;
            AttachmentVM attachmentData = new AttachmentVM();
            if (item.AttachmentId != null)
            {
                attachmentData = await _DocumentService.GetFileAsync(item.AttachmentId.Value, CancellationToken.None);
            }
            item.Attachment = attachmentData;
        }
        return new ServiceResult<UserAchivementsDtoList>()
        {
            data = new UserAchivementsDtoList()
            {
                result = result.data.result.Adapt<List<UserAchivementsDto>>(),

                totalCount = result.data.totalCount,
            },
            isSuccessful = result.isSuccessful,
            errorMessage = result.errorMessage,
        };
    }
}