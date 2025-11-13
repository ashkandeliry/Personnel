using GetWay.Share.Model.Enums;
using GetWay.Share.Model.Personel.Core.Model;
using GetWay.Share.Model.Personel.Core.Model.EducationVM;
using HRBoxLibrary.Helper;
using HRBoxLibrary.Helper.Enum;
using HRBoxLibrary.Helper.Extensions;
using HRBoxLibrary.Helper.Models;
using HRBoxLibrary.Helper.Settings;
using HRBoxLibrary.Helper.Utilities;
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

public class UserEducationService :
    Service<UserEducation, EducationVM, BoolResult, EducationVM, BoolResult, object, BoolResult, object, EducationDto, EducationListVM, EducationDto>, IUserEducationService
{
    private readonly IUserEducationRepository _repository;
    private readonly IRequestInfo _requestInfo;
    private readonly IMapper _mapper;
    private readonly IUserEducationLogService _userAchivementsLogService;
    private readonly IRequestLanguage _requestLanguage;
    private readonly CorePagingSettings _pagingSettings;
    public UserEducationService(IUserEducationRepository repository, IOptionsSnapshot<CorePagingSettings> pagingSettings,
            IMapper mapper, IRequestInfo requestInfo, IUserEducationLogService userAchivementsLogService,
            IUserOrganizationService userOrganizationService, IRequestLanguage requestLanguage) : base(repository, mapper)
    {
        _mapper = mapper;
        _repository = repository;
        _pagingSettings = pagingSettings.Value;
        _requestInfo = requestInfo;
        _requestLanguage = requestLanguage;
        _userAchivementsLogService = userAchivementsLogService;
    }


    public async Task<BoolResult> CreateAsync(EducationVM model, CancellationToken cancellationToken)
    {
        var education = new UserEducation
        {
            UserId = model.UserId,
            DegreeLevel = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.DegreeLevel),
            UniversityType = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.UniversityType),
            ThesisTitle = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.ThesisTitle),
            FromYear = model.FromYear,
            ToYear = model.ToYear,
            Province = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.Province),
            EducationalInstitution = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.EducationalInstitution),
            FieldOfStudy = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.FieldOfStudy),
            Gpa = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.GPA),
            Description = LanguageManager.DataModifier(ModifiersActions.Add, _requestLanguage.Language, model.Description),
            RecordStatus = (byte)RecordStatus.On,
            CreatedByUserId = _requestInfo.UserId,
            CreatedOnDate = DateTime.Now
        };
        using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            var result = await _repository.AddEntityAsync(education, cancellationToken);
            transaction.Complete();
        }
        return new BoolResult() { Data = true, Message = "100" };
    }

    public async Task<BoolResult> DeleteAsync(long id, CancellationToken cancellationToken)
    {
            var getData = await _repository.GetByIdAsync(cancellationToken, (int)id);
            if (getData == null)
                throw new Exception("103");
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

    public async Task<BoolResult> UpdateAsync(long id, EducationVM model, CancellationToken cancellationToken)
    {
        var getData = await _repository.GetByIdAsync(cancellationToken, (int)id);

        if (getData == null)
            throw new Exception("101");


        getData.DegreeLevel = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.DegreeLevel, getData.DegreeLevel);
        getData.UniversityType = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.UniversityType, getData.UniversityType);
        getData.ThesisTitle = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.ThesisTitle, getData.ThesisTitle);
        getData.FromYear = model.FromYear;
        getData.LastModifiedByUserId = _requestInfo.UserId;
        getData.LastModifiedOnDate = DateTime.Now;
        getData.ToYear = model.ToYear;
        getData.Province = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.Province, getData.Province);
        getData.EducationalInstitution = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.EducationalInstitution, getData.EducationalInstitution);
        getData.FieldOfStudy = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.FieldOfStudy, getData.FieldOfStudy);
        getData.Gpa = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.GPA, getData.Gpa);
        getData.Description = LanguageManager.DataModifier(ModifiersActions.Update, _requestLanguage.Language, model.Description, getData.Description);

        using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            await _repository.UpdateAsync(getData, cancellationToken);
            await _userAchivementsLogService.CreateAsync(getData, cancellationToken);
            transaction.Complete();
        }

        return new BoolResult { Data = true, Message = "100" };
    }

    public async Task<PagedResult<EducationDto>> ListAsync(EducationListVM dto, int? pageSize, int? pageIndex, CancellationToken cancellationToken)
    {
        var PageIndex = pageIndex ?? _pagingSettings.DefaultPage;
        var PageSize = pageSize ?? _pagingSettings.PageSize;
        var data = await _repository.ListAsync(PageIndex, PageSize, dto.UserId, cancellationToken);
        PagedResult<EducationDto> PagedData = new PagedResult<EducationDto>
        {
            CurrentPage = data.CurrentPage,
            PageCount = data.PageCount,
            PageSize = data.PageSize,
            RowCount = data.RowCount,
            TotalCount = data.TotalCount
        };

        foreach (var item in data.Results)
        {
            var filterData = LanguageManager.FilterByLanguage(item.DegreeLevel, _requestLanguage.Language);
            if (filterData != null)
            {
                PagedData.Results.Add(new EducationDto
                {
                    Id = item.Id,
                    UserId = item.UserId,
                    DegreeLevel = LanguageManager.FilterByLanguage(item.DegreeLevel, _requestLanguage.Language).data,
                    UniversityType = LanguageManager.FilterByLanguage(item.UniversityType, _requestLanguage.Language).data,
                    ThesisTitle = LanguageManager.FilterByLanguage(item.ThesisTitle, _requestLanguage.Language).data,
                    FromYear = item.FromYear,
                    ToYear = item.ToYear,
                    Province = LanguageManager.FilterByLanguage(item.Province, _requestLanguage.Language).data,
                    EducationalInstitution = LanguageManager.FilterByLanguage(item.EducationalInstitution, _requestLanguage.Language).data,
                    FieldOfStudy = LanguageManager.FilterByLanguage(item.FieldOfStudy, _requestLanguage.Language).data,
                    GPA = LanguageManager.FilterByLanguage(item.Gpa, _requestLanguage.Language).data,
                    Description = LanguageManager.FilterByLanguage(item.Description, _requestLanguage.Language).data,
                });
            }
        }
        return PagedData;
    }

    public async Task<EducationDto> GetAsync(long id, CancellationToken cancellationToken)
    {
        var model = await _repository.GetByIdAsync(cancellationToken, (int)id);

        var filterData = LanguageManager.FilterByLanguage(model.DegreeLevel, _requestLanguage.Language);
        if (filterData != null)
        {
            return new EducationDto()
            {
                Id = model.Id,
                UserId = model.UserId,
                DegreeLevel = LanguageManager.FilterByLanguage(model.DegreeLevel, _requestLanguage.Language).data,
                UniversityType = LanguageManager.FilterByLanguage(model.UniversityType, _requestLanguage.Language).data,
                ThesisTitle = LanguageManager.FilterByLanguage(model.ThesisTitle, _requestLanguage.Language).data,
                FromYear = model.FromYear,
                ToYear = model.ToYear,
                Province = LanguageManager.FilterByLanguage(model.Province, _requestLanguage.Language).data,
                EducationalInstitution = LanguageManager.FilterByLanguage(model.EducationalInstitution, _requestLanguage.Language).data,
                FieldOfStudy = LanguageManager.FilterByLanguage(model.FieldOfStudy, _requestLanguage.Language).data,
                GPA = LanguageManager.FilterByLanguage(model.Gpa, _requestLanguage.Language).data,
                Description = LanguageManager.FilterByLanguage(model.Description, _requestLanguage.Language).data,
            };
        }
        else
            return null;
    }
}